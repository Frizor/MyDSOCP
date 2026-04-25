using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Minimal, robust SpaceGameManager: basic wave-based combat prototype with environment.
public class SpaceGameManager : MonoBehaviour
{
    // Visuals (optional)
    public GameObject playerVisualPrefab;
    private GameObject playerGO;
    private Vector3 playerPos = Vector3.zero;

    public GameObject enemyPrefab; public Material enemyMat; public Material playerMat; public Material bulletMat;

    // Simple gameplay models
    public class Module { public string name; public string key; public string type; public bool active; public Module(string n,string k,string t){ name=n; key=k; type=t; active=false;} public void Toggle(){ active = !active; } }
    public class Enemy { public string id; public string type; public Vector3 pos; public float hull=100f; public float shield=50f; public float armor=50f; public bool alive=true; public float maxShield; public float maxArmor; public float maxHull; public float orbitDistance; public float orbitAngle; public float orbitSpeed; public GameObject go; public Enemy(string id,string type, Vector3 pos){ this.id=id; this.type=type; this.pos=pos; orbitDistance = 180f; orbitAngle = Random.value * Mathf.PI * 2f; orbitSpeed = 0.8f + Random.value * 0.7f; maxShield = shield; maxArmor = armor; maxHull = hull; } public bool IsAlive(){ return alive && hull>0f; } public void TakeDamage(float d){ float rem=d; if (shield>0){ float s=Mathf.Min(shield, rem); shield-=s; rem-=s; } if (rem>0 && armor>0){ float a=Mathf.Min(armor, rem); armor-=a; rem-=a; } hull = Mathf.Max(0f, hull - rem); if (hull<=0f) alive=false; } }
    public class Bullet { public Vector3 pos; public Vector3 vel; public float damage; public float radius; public Enemy target; public GameObject go; public Bullet(Vector3 p, Vector3 v, float d, Enemy t){ pos=p; vel=v; damage=d; radius=0.2f; target=t; } public void Update(float dt){ pos += vel*dt; if (go) go.transform.position = pos; } }

    private List<Module> modules = new List<Module>();
    private List<Enemy> enemies = new List<Enemy>();
    private List<Bullet> bullets = new List<Bullet>();
    private Enemy currentTarget;
    // UI
    private Canvas uiCanvas;
    private Text hudWaveText, hudEnemiesText, hudGateText;
    private Text targetNameText, targetDistText;
    private Image targetShieldFill, targetArmorFill, targetHullFill;
    private Transform enemyListContent;
    private GameObject perkPanel;
    private Button[] perkButtons;

    // Simple perks (3 options)
    private string[] perkLabels = new string[] { "Урон +20%", "Конденсатор +20%", "Щиты +25%" };
    private int perkPanelActive = 0; // 0 = hidden, 1 = shown

    private int wave = 1; private bool gateActive=false; private bool gameOver=false;

    void Start()
    {
        // Init modules (simple placeholders)
        modules.Add(new Module("Hybrid Cannon","1","weapon"));
        modules.Add(new Module("Shield Booster","2","shield"));
        modules.Add(new Module("Armor Repairer","3","armor"));
        modules.Add(new Module("Afterburner","4","afterburner"));

        InitEnvironment();
        SpawnWave(1);
        CreateUI();
    }

    public void InitEnvironment()
    {
        // Player visual
        EnsurePlayerVisual();
        // Simple star field background
        CreateStarField(120);
        // Ensure a space skybox if none provided
        if (RenderSettings.skybox == null)
        {
            var sky = new Material(Shader.Find("Skybox/Procedural"));
            RenderSettings.skybox = sky;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Skybox;
        }
    }

    void EnsurePlayerVisual()
    {
        if (playerGO != null) return;
        if (playerVisualPrefab != null) { playerGO = Instantiate(playerVisualPrefab); playerGO.name = "Player"; }
        else {
            playerGO = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            playerGO.name = "Player"; playerGO.transform.localScale = Vector3.one * 0.8f;
        }
        // Ensure player has a space-friendly color (unlit to avoid orange shading)
        if (playerGO.GetComponent<Renderer>() != null)
        {
            var mat = new Material(Shader.Find("Unlit/Color"));
            mat.color = Color.cyan;
            playerGO.GetComponent<Renderer>().material = mat;
        }
        playerGO.transform.position = playerPos;
        // Attach camera follow if available
        SetupCameraFollow();
    }

    // Expose player transform for camera orbiting
    public Transform PlayerTransform { get { return playerGO != null ? playerGO.transform : null; } }

    void CreateStarField(int count)
    {
        // create a simple set of small spheres as stars in the background
        for (int i=0; i<count; i++)
        {
            var s = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            s.name = "Star"+i; float sz = Random.Range(0.02f, 0.05f); s.transform.localScale = Vector3.one * sz;
            float range = 1500f; // spread far
            s.transform.position = new Vector3(Random.Range(-range, range), Random.Range(-range, range), Random.Range(0f, 300f));
            if (s.GetComponent<Renderer>())
            {
                var mat = new Material(Shader.Find("Unlit/Color")); mat.color = Color.white; s.GetComponent<Renderer>().material = mat; }
        }
    }

    void CreateUI()
    {
        // Create a simple Canvas
        var canvasGO = new GameObject("UI Canvas");
        uiCanvas = canvasGO.AddComponent<Canvas>(); uiCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<CanvasScaler>(); canvasGO.AddComponent<GraphicRaycaster>();

        // HUD Panel (top-left)
        var hudPanel = new GameObject("HUDPanel"); hudPanel.transform.SetParent(canvasGO.transform);
        var hudImg = hudPanel.AddComponent<Image>(); hudImg.color = new Color(0,0,0,0.6f);
        var hudRT = hudPanel.GetComponent<RectTransform>(); hudRT.anchorMin = new Vector2(0,1); hudRT.anchorMax = new Vector2(0,1); hudRT.pivot = new Vector2(0,1); hudRT.anchoredPosition = new Vector2(10,-10); hudRT.sizeDelta = new Vector2(260, 90);
        hudWaveText = CreateUIText(hudPanel.transform, "Wave: 0", new Vector2(10,-10));
        hudEnemiesText = CreateUIText(hudPanel.transform, "Enemies: 0", new Vector2(10,-30));
        hudGateText = CreateUIText(hudPanel.transform, "Gate: CLOSED", new Vector2(10,-50));

        // Target Panel (top-right)
        var targetPanel = new GameObject("TargetPanel"); targetPanel.transform.SetParent(canvasGO.transform);
        var tRect = targetPanel.AddComponent<RectTransform>(); tRect.anchorMin = new Vector2(1,1); tRect.anchorMax = new Vector2(1,1); tRect.pivot = new Vector2(1,1); tRect.anchoredPosition = new Vector2(-10,-10); tRect.sizeDelta = new Vector2(280, 120);
        var tImg = targetPanel.AddComponent<Image>(); tImg.color = new Color(0,0,0,0.5f);
        targetNameText = CreateUIText(targetPanel.transform, "-", new Vector2(-10,-10));
        targetDistText = CreateUIText(targetPanel.transform, "Dist: -", new Vector2(-10,-30));
        // HP bars
        targetShieldFill = CreateBar(targetPanel.transform, new Vector2(-10,-50), Color.cyan);
        targetArmorFill = CreateBar(targetPanel.transform, new Vector2(-10,-70), Color.gray);
        targetHullFill = CreateBar(targetPanel.transform, new Vector2(-10,-90), Color.red);

        // Enemy List (left side with scroll)
        var listPanel = new GameObject("EnemyListPanel"); listPanel.transform.SetParent(canvasGO.transform);
        var listRT = listPanel.AddComponent<RectTransform>(); listRT.anchorMin = new Vector2(0,0); listRT.anchorMax = new Vector2(0,1); listRT.pivot = new Vector2(0,0); listRT.anchoredPosition = new Vector2(10,10); listRT.sizeDelta = new Vector2(260, 420);
        var scroll = listPanel.AddComponent<ScrollRect>();
        var contentGO = new GameObject("Content"); contentGO.transform.SetParent(listPanel.transform); enemyListContent = contentGO.transform; var contentRT = contentGO.AddComponent<RectTransform>(); contentRT.sizeDelta = new Vector2(260, 1000);
        var vg = contentGO.AddComponent<VerticalLayoutGroup>(); vg.childForceExpandHeight = false; vg.padding = new RectOffset(4,4,4,4); vg.spacing = 4;
        scroll.content = contentRT as RectTransform;
        // Perk Panel (center)
        perkPanel = new GameObject("PerkPanel"); perkPanel.transform.SetParent(canvasGO.transform); var pRT = perkPanel.AddComponent<RectTransform>(); pRT.sizeDelta = new Vector2(420, 180); pRT.anchorMin = new Vector2(0.5f,0.5f); pRT.anchorMax = new Vector2(0.5f,0.5f); pRT.pivot = new Vector2(0.5f,0.5f); perkPanel.SetActive(false);
        var pImg = perkPanel.AddComponent<Image>(); pImg.color = new Color(0,0,0,0.8f);
        // Perk buttons
        perkButtons = new Button[3]; for (int i=0;i<3;i++) {
            var btnGO = new GameObject("PerkBtn"+i); btnGO.transform.SetParent(perkPanel.transform); var btn = btnGO.AddComponent<Button>(); var btnImg = btnGO.AddComponent<Image>(); btnImg.color = new Color(0.15f,0.35f,0.6f);
            var rt = btnGO.GetComponent<RectTransform>(); rt.sizeDelta = new Vector2(120, 40); rt.anchoredPosition = new Vector2(-120 + i*120, -40);
            var txGO = new GameObject("Text"); txGO.transform.SetParent(btnGO.transform); var txt = txGO.AddComponent<Text>(); txt.text = perkLabels[i]; txt.alignment = TextAnchor.MiddleCenter; txt.color = Color.white; txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); var trt = txGO.GetComponent<RectTransform>(); trt.sizeDelta = new Vector2(120,40); trt.localPosition = Vector3.zero; perkButtons[i] = btn; int idx = i; btn.onClick.AddListener(()=>ApplyPerk(idx)); }
        // Initial UI values
        UpdateUI();
    }

    Text CreateUIText(Transform parent, string text, Vector2 pos)
    {
        var go = new GameObject("Text"); go.transform.SetParent(parent); var t = go.AddComponent<Text>(); t.text = text; t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); t.color = Color.white; t.alignment = TextAnchor.UpperLeft; var rt = go.GetComponent<RectTransform>(); rt.sizeDelta = new Vector2(240, 24); rt.anchoredPosition = pos; return t;
    }

    Image CreateBar(Transform parent, Vector2 pos, Color color)
    {
        var barGO = new GameObject("Bar"); barGO.transform.SetParent(parent); var img = barGO.AddComponent<Image>(); img.color = color; var rt = barGO.GetComponent<RectTransform>(); rt.sizeDelta = new Vector2(200, 12); rt.anchoredPosition = pos; return img;
    }

    void UpdateUI()
    {
        // Safe update even if UI not yet created
        if (hudWaveText != null) hudWaveText.text = $"Wave: {wave}  Enemies: {enemies.Count}";
        if (hudGateText != null) hudGateText.text = $"Gate: {(gateActive?"OPEN":"CLOSED")}";
        if (targetNameText != null && currentTarget != null && currentTarget.IsAlive()) {
            float dist = Vector3.Distance(currentTarget.pos, playerPos);
            targetNameText.text = $"{currentTarget.id} ({currentTarget.type})";
            targetDistText.text = $"Дистан: {dist:0.0}";
            // HP bars
            targetShieldFill.fillAmount = Mathf.Clamp01(currentTarget.shield / currentTarget.maxShield);
            targetArmorFill.fillAmount = Mathf.Clamp01(currentTarget.armor / currentTarget.maxArmor);
            targetHullFill.fillAmount = Mathf.Clamp01(currentTarget.hull / currentTarget.maxHull);
        }
        // Enemy list: reflect first N enemies
        if (enemyListContent != null)
        {
            foreach (Transform t in enemyListContent)
                GameObject.Destroy(t.gameObject);
            foreach (var e in enemies)
            {
                var entry = new GameObject(e.id); entry.transform.SetParent(enemyListContent);
            var txt = entry.AddComponent<Text>(); txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); txt.fontSize = 12; txt.color = Color.white; txt.text = $"{e.id} {e.type}"; var rt = entry.GetComponent<RectTransform>(); rt.sizeDelta = new Vector2(240, 20);
                // Add click to target
                var button = entry.AddComponent<Button>(); var img = entry.AddComponent<Image>(); img.color = new Color(0,0,0,0.3f);
                button.onClick.AddListener(()=> SetTarget(e));
            }
        }
    }

    void SetTarget(Enemy e){ if (e != null && e.IsAlive()) { currentTarget = e; UpdateUI(); } }

    void ShowPerkPanel()
    {
        if (perkPanel == null) return; perkPanel.SetActive(true); // assign perk texts
        for (int i=0;i<3 && i<perkButtons.Length;i++)
        {
            int idx = i; var btn = perkButtons[i]; if (btn == null) continue; // update label
            var textGO = btn.GetComponentInChildren<Text>(); if (textGO) textGO.text = perkLabels[i];
        }
    }
    void HidePerkPanel() { if (perkPanel) perkPanel.SetActive(false); }

    void SetupCameraFollow()
    {
        if (Camera.main == null) return;
        var cam = Camera.main;
        var orbit = cam.GetComponent<CameraOrbit>();
        if (orbit == null) orbit = cam.gameObject.AddComponent<CameraOrbit>();
        orbit.target = playerGO != null ? playerGO.transform : null;
    }

    void SpawnWave(int w)
    {
        wave = w; enemies.Clear(); bullets.Clear();
        int count = 3 + Mathf.FloorToInt(w * 1.3f);
        for (int i=0; i<count; i++)
        {
            Vector3 pos = new Vector3(Mathf.Cos(i * 1f) * 300f, Mathf.Sin(i * 1.2f) * 300f, 0f);
            string type = (i % 3 == 0) ? "Frigate" : (i % 3 == 1) ? "Destroyer" : "Cruiser";
            var e = new Enemy($"E-{wave}-{i}", type, pos);
            e.orbitDistance = 180f + i * 12f;
            e.orbitAngle = Random.value * Mathf.PI * 2f;
            e.orbitSpeed = 0.8f + Random.value * 0.7f;
            enemies.Add(e); e.go = CreateEnemyVisual(e);
        }
        gateActive = false;
        // simple: do nothing else
    }

    GameObject CreateEnemyVisual(Enemy e)
    {
        GameObject go = enemyPrefab ? Instantiate(enemyPrefab) : GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = e.id; go.transform.position = e.pos; go.transform.localScale = Vector3.one * 0.6f;
        if (enemyMat) { var ren = go.GetComponent<Renderer>(); if (ren) ren.sharedMaterial = enemyMat; }
        return go;
    }

    void Update()
    {
        if (gameOver) return; float dt = Time.deltaTime;
        foreach (var e in enemies) { if (!e.IsAlive()) continue; e.orbitAngle += e.orbitSpeed * dt; e.pos.x = playerPos.x + Mathf.Cos(e.orbitAngle) * e.orbitDistance; e.pos.y = playerPos.y + Mathf.Sin(e.orbitAngle) * e.orbitDistance; if (e.go) e.go.transform.position = e.pos; }
        foreach (var b in bullets) { if (b == null) continue; b.Update(dt); }
        if (enemies.Count == 0 && !gateActive) gateActive = true;
    }

    public void WarpToNextLevel()
    {
        if (!gateActive) return; wave++; SpawnWave(wave); gateActive = false;
    }

    public void ApplyPerk(int idx)
    {
        Debug.Log("Perk applied (runtime) idx="+idx);
        // This is a minimal stub. Real perk effects should modify player stats here.
    }

    void OnGUI()
    {
        // Lightweight HUD
        GUI.Box(new Rect(10, 10, 220, 90), "HUD");
        GUI.Label(new Rect(20, 40, 200, 20), $"Wave: {wave}  Enemies: {enemies.Count}");
        GUI.Label(new Rect(20, 60, 200, 20), $"Gate: {(gateActive?"OPEN":"CLOSED")}" );
    }
}
