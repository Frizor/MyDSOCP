using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SpaceCombatDirector3D : MonoBehaviour
{
    [Header("Refs")]
    public Transform playerShip;
    public SimpleShipController3D playerController;
    public Camera mainCamera;
    public Transform enemyRoot;
    public GameObject enemyPrefab;
    public SimpleMenuController menuController;

    [Header("UI")]
    public Text targetText;
    public Text distanceText;
    public Text shieldText;
    public Text armorText;
    public Text hullText;
    public Text capText;
    public Text levelText;
    public Text waveText;
    public Text combatLogText;
    public Text versionText;
    public string buildVersion = "v0.2.2-working";
    public GameObject levelUpPanel;
    public Button perkAButton;
    public Button perkBButton;
    public Button perkCButton;
    public Text perkAText;
    public Text perkBText;
    public Text perkCText;
    public Image shieldBar;
    public Image armorBar;
    public Image hullBar;
    public Image capBar;
    public Transform enemyListRoot;
    public GameObject enemyListButtonPrefab;
    public Image playerShieldBar;
    public Image playerArmorBar;
    public Image playerHullBar;
    public Text[] playerStatTexts;
    public Image xpBar;
    public Text xpBarText;
    public Button fireButton;
    public Button boostButton;
    public Button repairButton;
    public Button shieldButton;
    public Text fireButtonText;
    public Text boostButtonText;
    public Text repairButtonText;
    public Text shieldButtonText;
    public ScrollRect logScrollRect;

    [Header("Player Stats")]
    public float playerMaxShield = 280f;
    public float playerMaxArmor = 220f;
    public float playerMaxHull = 180f;
    public float playerMaxCap = 1000f;
    public float weaponDamage = 32f;
    public float fireInterval = 0.7f;

    readonly List<EnemyShip3D> enemies = new List<EnemyShip3D>();
    readonly List<string> logLines = new List<string>();
    readonly string[] enemyTypes = { "Frigate", "Destroyer", "Cruiser" };

    EnemyShip3D currentTarget;
    float playerShield;
    float playerArmor;
    float playerHull;
    float playerCap;
    float nextFire;
    int wave = 1;
    int level = 1;
    int xp;
    int xpToNext = 100;
    bool perkPending;

    bool boostActive;
    bool repairActive;
    bool shieldActive;

    GameObject moveMarker;
    LineRenderer moveLine;
    Image[] actionImages;

    public enum ProjectileTeam { Player, Enemy }

    class TravelingProjectile
    {
        public GameObject go;
        public ProjectileTeam team;
        public float damage;
        public string sourceName;
    }
    readonly List<TravelingProjectile> projectiles = new List<TravelingProjectile>();

    struct PerkOption { public string title; public System.Action apply; }
    PerkOption[] currentPerks = new PerkOption[3];

    const float PROJ_SPEED = 80f;
    const float PROJ_LIFETIME = 2.5f;
    const float HIT_RADIUS = 1.2f;

    void Start()
    {
        playerShield = playerMaxShield;
        playerArmor = playerMaxArmor;
        playerHull = playerMaxHull;
        playerCap = playerMaxCap;

        if (levelUpPanel != null) levelUpPanel.SetActive(false);
        actionImages = new Image[] {
            fireButton?.GetComponent<Image>(),
            boostButton?.GetComponent<Image>(),
            repairButton?.GetComponent<Image>(),
            shieldButton?.GetComponent<Image>(),
        };
        HookPerkButtons();
        HookActionButtons();
        SpawnWave();
        Log("Systems online");
        Log("Scanner active");
    }

    void Update()
    {
        HandleInput();
        HandleKeyboard();
        UpdateProjectiles();
        UpdateEnemyAttacks();
        RegenerateCap();
        CleanupDeadTargets();
        CheckWaveCompletion();
        UpdateMoveVisuals();
        RefreshUI();
    }

    void HandleInput()
    {
        if (!Input.GetMouseButtonDown(0) || mainCamera == null) return;

        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        EnemyShip3D clicked = null;
        if (Physics.Raycast(ray, out RaycastHit hit, 600f))
            clicked = hit.collider.GetComponentInParent<EnemyShip3D>();

        if (clicked != null)
        {
            currentTarget = clicked;
            Log("Locked " + clicked.enemyId);
            return;
        }

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

        if (playerController != null)
        {
            Ray groundRay = mainCamera.ScreenPointToRay(Input.mousePosition);
            Plane groundPlane = new Plane(Vector3.up, playerShip.position.y);
            if (groundPlane.Raycast(groundRay, out float enter))
            {
                Vector3 wp = groundRay.GetPoint(enter);
                playerController.SetMoveTarget(wp);
                SpawnMoveMarker(wp);
            }
        }
    }

    void HandleKeyboard()
    {
        bool space = Input.GetKey(KeyCode.Space);
        bool shift = Input.GetKey(KeyCode.LeftShift);
        bool r = Input.GetKey(KeyCode.R);
        bool t = Input.GetKey(KeyCode.T);

        if (shift && playerCap > 0f)
        {
            playerCap -= 30f * Time.deltaTime;
            playerController.boostMultiplier = 2.5f;
            boostActive = true;
        }
        else
        {
            playerController.boostMultiplier = 1.8f;
            boostActive = false;
        }

        if (r && playerCap > 5f && playerHull < playerMaxHull)
        {
            playerCap -= 12f * Time.deltaTime;
            playerHull = Mathf.Min(playerMaxHull, playerHull + 5f * Time.deltaTime);
            repairActive = true;
        }
        else repairActive = false;

        if (t && playerCap > 10f && playerShield < playerMaxShield)
        {
            playerCap -= 20f * Time.deltaTime;
            playerShield = Mathf.Min(playerMaxShield, playerShield + 8f * Time.deltaTime);
            shieldActive = true;
        }
        else shieldActive = false;

        if (currentTarget != null && space && playerCap >= 18f && Time.time >= nextFire)
            Fire();
    }

    void SpawnMoveMarker(Vector3 position)
    {
        if (moveMarker == null)
        {
            moveMarker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            moveMarker.name = "MoveMarker";
            moveMarker.transform.localScale = Vector3.one * 0.5f;
            var mr = moveMarker.GetComponent<Renderer>();
            Shader s = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard") ?? Shader.Find("Mobile/Diffuse");
            var mat = new Material(s);
            mat.color = new Color(0.2f, 0.8f, 0.2f);
            if (mat.HasProperty("_EmissionColor")) { mat.SetColor("_EmissionColor", new Color(0f, 0.5f, 0f)); mat.EnableKeyword("_EMISSION"); }
            mr.sharedMaterial = mat;
            moveMarker.GetComponent<Collider>().enabled = false;

            var lineGo = new GameObject("MoveLine");
            moveLine = lineGo.AddComponent<LineRenderer>();
            var lm = new Material(Shader.Find("Hidden/Internal-Colored") ?? s) { hideFlags = HideFlags.DontSave };
            moveLine.material = lm;
            moveLine.startWidth = moveLine.endWidth = 0.05f;
            moveLine.positionCount = 2;
            moveLine.startColor = moveLine.endColor = new Color(0.2f, 0.8f, 0.2f, 0.5f);
            moveLine.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            moveLine.receiveShadows = false;
        }
        moveMarker.transform.position = position;
        moveMarker.SetActive(true);
        moveLine.positionCount = 2;
        moveLine.SetPosition(0, playerShip.position);
        moveLine.SetPosition(1, position);
    }

    void UpdateMoveVisuals()
    {
        if (moveMarker != null && moveMarker.activeSelf)
        {
            if (moveLine != null && moveLine.positionCount >= 2)
            {
                moveLine.SetPosition(0, playerShip.position);
                moveLine.SetPosition(1, moveMarker.transform.position);
            }
            if (Vector3.Distance(playerShip.position, moveMarker.transform.position) < 3f)
            {
                moveMarker.SetActive(false);
                if (moveLine != null) moveLine.positionCount = 0;
            }
        }
    }

    void HookPerkButtons()
    {
        if (perkAButton != null) perkAButton.onClick.AddListener(() => ChoosePerk(0));
        if (perkBButton != null) perkBButton.onClick.AddListener(() => ChoosePerk(1));
        if (perkCButton != null) perkCButton.onClick.AddListener(() => ChoosePerk(2));
    }

    void HookActionButtons()
    {
        if (fireButton != null) fireButton.onClick.AddListener(ButtonFire);
        if (boostButton != null) boostButton.onClick.AddListener(ButtonBoost);
        if (repairButton != null) repairButton.onClick.AddListener(ButtonRepair);
        if (shieldButton != null) shieldButton.onClick.AddListener(ButtonShield);
    }

    void ButtonFire()
    {
        if (currentTarget == null || playerCap < 18f || Time.time < nextFire) return;
        Fire();
    }

    void ButtonBoost()
    {
        if (playerCap <= 0f) return;
        playerCap -= 9f;
        playerController.boostMultiplier = 2.5f;
        boostActive = true;
        Log("Boost engaged");
    }

    void ButtonRepair()
    {
        if (playerCap < 5f || playerHull >= playerMaxHull) return;
        playerCap -= 12f;
        playerHull = Mathf.Min(playerMaxHull, playerHull + 10f);
        repairActive = true;
        Log("Repair +10");
    }

    void ButtonShield()
    {
        if (playerCap < 10f || playerShield >= playerMaxShield) return;
        playerCap -= 20f;
        playerShield = Mathf.Min(playerMaxShield, playerShield + 16f);
        shieldActive = true;
        Log("Shield +16");
    }

    void Fire()
    {
        if (currentTarget == null) return;
        nextFire = Time.time + fireInterval;
        playerCap -= 18f;

        Vector3 pos = playerShip.position + playerShip.forward * 3f;
        var p = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        p.transform.position = pos;
        p.transform.localScale = Vector3.one * 0.3f;
        p.GetComponent<Collider>().isTrigger = true;
        p.GetComponent<Renderer>().sharedMaterial = MakeMat(new Color(1f, 0.95f, 0.1f), new Color(1f, 0.8f, 0f));
        var rb = p.AddComponent<Rigidbody>();
        rb.useGravity = false; rb.linearDamping = 0f;
        rb.linearVelocity = playerShip.forward * PROJ_SPEED;

        projectiles.Add(new TravelingProjectile { go = p, team = ProjectileTeam.Player, damage = weaponDamage });
        Object.Destroy(p, PROJ_LIFETIME);

        float dist = Vector3.Distance(playerShip.position, currentTarget.transform.position);
        float hitChance = dist <= 80f ? 0.95f : Mathf.Clamp01(1f - (dist - 80f) / 220f);
        if (Random.value > hitChance) { Log("Miss: " + currentTarget.enemyId); return; }
    }

    static Material MakeMat(Color color, Color emission)
    {
        Shader s = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard") ?? Shader.Find("Mobile/Diffuse");
        var m = new Material(s);
        m.color = color;
        if (m.HasProperty("_EmissionColor")) { m.SetColor("_EmissionColor", emission); m.EnableKeyword("_EMISSION"); }
        return m;
    }

    void UpdateEnemyAttacks()
    {
        if (playerShip == null) return;
        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            var e = enemies[i];
            if (e == null) { enemies.RemoveAt(i); continue; }
            if (!e.CanAttack(25f)) continue;
            float dmg = e.ConsumeAttack();
            Vector3 dir = (playerShip.position - e.transform.position).normalized;
            Vector3 pos = e.transform.position + dir * 2f;
            var p = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            p.transform.position = pos;
            p.transform.localScale = Vector3.one * 0.35f;
            p.GetComponent<Collider>().isTrigger = true;
            p.GetComponent<Renderer>().sharedMaterial = MakeMat(new Color(1f, 0.2f, 0.05f), new Color(1f, 0.5f, 0f));
            var rb = p.AddComponent<Rigidbody>();
            rb.useGravity = false; rb.linearDamping = 0f;
            rb.linearVelocity = dir * 55f;

            projectiles.Add(new TravelingProjectile { go = p, team = ProjectileTeam.Enemy, damage = dmg, sourceName = e.enemyId });
            Object.Destroy(p, PROJ_LIFETIME);
        }
    }

    void UpdateProjectiles()
    {
        for (int i = projectiles.Count - 1; i >= 0; i--)
        {
            var tp = projectiles[i];
            if (tp.go == null) { projectiles.RemoveAt(i); continue; }

            if (tp.team == ProjectileTeam.Player)
            {
                EnemyShip3D hit = null;
                float best = HIT_RADIUS;
                for (int j = 0; j < enemies.Count; j++)
                {
                    if (enemies[j] == null) continue;
                    float d = Vector3.Distance(tp.go.transform.position, enemies[j].transform.position);
                    if (d < best) { best = d; hit = enemies[j]; }
                }
                if (hit != null)
                {
                    bool killed = hit.TakeDamage(tp.damage);
                    Log("Hit " + hit.enemyId + " for " + tp.damage.ToString("0"));
                    if (killed) { if (currentTarget == hit) currentTarget = null; OnEnemyKilled(hit); }
                    Object.Destroy(tp.go);
                    projectiles.RemoveAt(i);
                }
            }
            else
            {
                if (Vector3.Distance(tp.go.transform.position, playerShip.position) < HIT_RADIUS)
                {
                    ApplyDamage(tp.damage);
                    Log(tp.sourceName + " hit you for " + tp.damage.ToString("0"));
                    Object.Destroy(tp.go);
                    projectiles.RemoveAt(i);
                }
            }
        }
    }

    void ApplyDamage(float amount)
    {
        float left = amount;
        if (playerShield > 0f) { float d = Mathf.Min(playerShield, left); playerShield -= d; left -= d; }
        if (left > 0f && playerArmor > 0f) { float d = Mathf.Min(playerArmor, left); playerArmor -= d; left -= d; }
        if (left > 0f) playerHull = Mathf.Max(0f, playerHull - left);
        if (playerHull <= 0f) { Log("Ship destroyed!"); if (menuController != null) menuController.OpenMenu(); enabled = false; }
    }

    void RegenerateCap()
    {
        float pct = playerCap / playerMaxCap;
        float regen = (playerMaxCap / 120f) * (2.5f * Mathf.Max(0.12f, pct * (1f - pct)));
        playerCap = Mathf.Min(playerMaxCap, playerCap + regen * Time.deltaTime);
    }

    void SpawnWave()
    {
        int count = 3 + Mathf.RoundToInt(wave * 1.4f);
        float scale = 1f + wave * 0.22f;
        for (int i = 0; i < count; i++)
        {
            float ang = i * Mathf.PI * 2f / count;
            float r = Random.Range(70f, 130f);
            Vector3 pos = playerShip.position + new Vector3(Mathf.Cos(ang), Random.Range(-4f, 4f), Mathf.Sin(ang)) * r;
            var go = Object.Instantiate(enemyPrefab, pos, Quaternion.identity, enemyRoot);
            go.SetActive(true);
            go.name = "Enemy_" + wave + "_" + i;
            var enemy = go.GetComponent<EnemyShip3D>();
            enemy.Init("E-" + (wave * 100 + i), enemyTypes[i % enemyTypes.Length], playerShip, scale);
            enemies.Add(enemy);
        }
        Log("Wave " + wave + " incoming");
    }

    void CheckWaveCompletion()
    {
        for (int i = enemies.Count - 1; i >= 0; i--) if (enemies[i] == null) enemies.RemoveAt(i);
        if (enemies.Count > 0) return;
        wave++; SpawnWave();
    }

    void OnEnemyKilled(EnemyShip3D enemy)
    {
        if (enemy != null) Object.Destroy(enemy.gameObject);
        enemies.Remove(enemy);
        xp += 35 + wave * 6;
        Log("Target destroyed");
        while (xp >= xpToNext) { xp -= xpToNext; level++; xpToNext = Mathf.RoundToInt(xpToNext * 1.45f); OpenPerkModal(); }
    }

    void OpenPerkModal()
    {
        perkPending = true;
        if (menuController != null) menuController.OpenMenu();
        currentPerks[0] = new PerkOption { title = "Weapon +15%", apply = () => weaponDamage *= 1.15f };
        currentPerks[1] = new PerkOption { title = "Shield +20%", apply = () => { playerMaxShield *= 1.2f; playerShield = playerMaxShield; } };
        currentPerks[2] = new PerkOption { title = "Capacitor +20%", apply = () => { playerMaxCap *= 1.2f; playerCap = playerMaxCap; } };
        if (perkAText != null) perkAText.text = currentPerks[0].title;
        if (perkBText != null) perkBText.text = currentPerks[1].title;
        if (perkCText != null) perkCText.text = currentPerks[2].title;
        if (levelUpPanel != null) levelUpPanel.SetActive(true);
        Log("Level up! Pick upgrade");
    }

    void ChoosePerk(int index)
    {
        if (index < 0 || index >= currentPerks.Length) return;
        currentPerks[index].apply?.Invoke();
        perkPending = false;
        if (levelUpPanel != null) levelUpPanel.SetActive(false);
        if (menuController != null) menuController.CloseMenu();
    }

    public void DeregisterEnemy(EnemyShip3D enemy)
    {
        if (enemies.Contains(enemy))
            enemies.Remove(enemy);
    }


    void CleanupDeadTargets()
    {
        if (currentTarget != null && currentTarget.hull <= 0f) currentTarget = null;
    }

    void Log(string line)
    {
        if (logLines.Count > 50) logLines.RemoveAt(0);
        logLines.Add(line);
    }

    void RefreshUI()
    {
        if (currentTarget != null)
        {
            if (targetText != null) targetText.text = "ID: " + currentTarget.enemyId + " (" + currentTarget.enemyType + ")";
            if (distanceText != null) distanceText.text = Vector3.Distance(playerShip.position, currentTarget.transform.position).ToString("0") + " km";
            if (shieldText != null) shieldText.text = Percent(currentTarget.shield, currentTarget.maxShield);
            if (armorText != null) armorText.text = Percent(currentTarget.armor, currentTarget.maxArmor);
            if (hullText != null) hullText.text = Percent(currentTarget.hull, currentTarget.maxHull);
            if (shieldBar != null) shieldBar.fillAmount = Mathf.Clamp01(currentTarget.shield / currentTarget.maxShield);
            if (armorBar != null) armorBar.fillAmount = Mathf.Clamp01(currentTarget.armor / currentTarget.maxArmor);
            if (hullBar != null) hullBar.fillAmount = Mathf.Clamp01(currentTarget.hull / currentTarget.maxHull);
        }
        else
        {
            if (targetText != null) targetText.text = "ID: none";
            if (distanceText != null) distanceText.text = "-- km";
            if (shieldText != null) shieldText.text = "0%";
            if (armorText != null) armorText.text = "0%";
            if (hullText != null) hullText.text = "0%";
            if (shieldBar != null) shieldBar.fillAmount = 0f;
            if (armorBar != null) armorBar.fillAmount = 0f;
            if (hullBar != null) hullBar.fillAmount = 0f;
        }

        if (capBar != null) capBar.fillAmount = Mathf.Clamp01(playerCap / playerMaxCap);
        if (playerShieldBar != null) playerShieldBar.fillAmount = Mathf.Clamp01(playerShield / playerMaxShield);
        if (playerArmorBar != null) playerArmorBar.fillAmount = Mathf.Clamp01(playerArmor / playerMaxArmor);
        if (playerHullBar != null) playerHullBar.fillAmount = Mathf.Clamp01(playerHull / playerMaxHull);
        if (capText != null) capText.text = Percent(playerCap, playerMaxCap);
        if (levelText != null) levelText.text = "Lv." + level + "  XP " + xp + "/" + xpToNext;
        if (waveText != null) waveText.text = "Wave " + wave;

        if (playerStatTexts != null)
            for (int i = 0; i < playerStatTexts.Length && i < 3; i++)
                if (playerStatTexts[i] != null)
                    playerStatTexts[i].text = Percent(i == 0 ? playerShield : i == 1 ? playerArmor : playerHull,
                        i == 0 ? playerMaxShield : i == 1 ? playerMaxArmor : playerMaxHull);

        if (xpBar != null) xpBar.fillAmount = Mathf.Clamp01((float)xp / xpToNext);
        if (xpBarText != null) xpBarText.text = xp + "/" + xpToNext;

        float blink = Mathf.PingPong(Time.time * 4f, 1f);
        if (fireButtonText != null) fireButtonText.text = "FIRE\n" + (playerCap >= 18f ? "RDY" : "--");
        if (boostButtonText != null) boostButtonText.text = boostActive ? "BOOST\nON" : "BOOST\n" + (playerCap > 0f ? "RDY" : "--");
        if (repairButtonText != null) repairButtonText.text = repairActive ? "REP\nON" : "REP\n" + (playerCap > 5f ? "RDY" : "--");
        if (shieldButtonText != null) shieldButtonText.text = shieldActive ? "SHLD\nON" : "SHLD\n" + (playerCap > 10f ? "RDY" : "--");

        if (actionImages != null)
        {
            Color ac = new Color(0.5f, 0.8f, 0.5f);
            if (actionImages.Length > 1 && actionImages[1] != null)
                actionImages[1].color = boostActive ? Color.Lerp(ac, Color.white, blink) : Color.white;
            if (actionImages.Length > 2 && actionImages[2] != null)
                actionImages[2].color = repairActive ? Color.Lerp(ac, Color.white, blink) : Color.white;
            if (actionImages.Length > 3 && actionImages[3] != null)
                actionImages[3].color = shieldActive ? Color.Lerp(ac, Color.white, blink) : Color.white;
        }

        if (enemyListRoot != null && enemyListButtonPrefab != null)
        {
            for (int i = enemyListRoot.childCount - 1; i >= 0; i--)
                Object.DestroyImmediate(enemyListRoot.GetChild(i).gameObject);
            for (int i = 0; i < enemies.Count; i++)
            {
                var e = enemies[i];
                if (e == null) continue;
                var btn = Object.Instantiate(enemyListButtonPrefab, enemyListRoot);
                btn.SetActive(true);
                var txt = btn.GetComponentInChildren<Text>();
                if (txt != null)
                    txt.text = e.enemyId + " " + e.enemyType + "  " + Vector3.Distance(playerShip.position, e.transform.position).ToString("0") + "km";
                var bc = btn.GetComponent<Button>();
                if (bc != null)
                {
                    bc.onClick.RemoveAllListeners();
                    EnemyShip3D cap = e;
                    bc.onClick.AddListener(() => { currentTarget = cap; Log("Locked " + cap.enemyId); });
                }
            }
        }

        if (versionText != null) versionText.text = buildVersion;

        if (combatLogText != null)
        {
            combatLogText.text = string.Join("\n", logLines.ToArray());
            if (logScrollRect != null) { Canvas.ForceUpdateCanvases(); logScrollRect.verticalNormalizedPosition = 0f; }
        }
    }

    static string Percent(float current, float max)
    {
        if (max <= 0f) return "0%";
        return Mathf.RoundToInt(current / max * 100f) + "%";
    }

}
