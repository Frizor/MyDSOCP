using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System;

public static class GameSceneBuilder
{
    [MenuItem("Tools/Create GameScene Baseline")]
    public static void CreateGameSceneBaseline()
    {
        // Create new empty scene
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Camera
        var camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        var cam = camObj.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.black; camObj.transform.position = new Vector3(0,0,-10);

        // Light
        var lightObj = new GameObject("Directional Light");
        var light = lightObj.AddComponent<Light>(); light.type = LightType.Directional; light.intensity = 1f; lightObj.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

        // Scene root with SpaceGameManager
        var root = new GameObject("SpaceGameRoot");
        root.AddComponent<SpaceGameManager>();

        // Skybox and UI enhancements are now handled in SpaceScene (SpaceGameManager) to keep GameSceneBaseline lightweight.

        // Save scene
        string dir = Path.Combine(Application.dataPath, "Scenes");
        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
        string assetPath = Path.Combine("Assets", "Scenes", "GameScene.unity");
        EditorSceneManager.SaveScene(scene, assetPath);
        AssetDatabase.Refresh();
        Debug.Log("GameScene baseline created at " + assetPath);
    }

    static void SetupSkybox()
    {
        var sky = new Material(Shader.Find("Skybox/Procedural")); RenderSettings.skybox = sky; RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Skybox;
    }

    static void CreateCanvasUI_Impl()
    {
        // Create a simple UI Canvas with HUD, Target panel, Enemy list placeholder and Perk panel
        var canvasGO = new GameObject("UI Canvas"); var canvas = canvasGO.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvasGO.AddComponent<CanvasScaler>(); canvasGO.AddComponent<GraphicRaycaster>();

        // HUD Panel
        var hudPanel = new GameObject("HUDPanel"); hudPanel.transform.SetParent(canvasGO.transform); var hudRT = hudPanel.AddComponent<RectTransform>(); hudRT.anchorMin = new Vector2(0,1); hudRT.anchorMax = new Vector2(0,1); hudRT.pivot = new Vector2(0,1); hudRT.anchoredPosition = new Vector2(10,-10); hudRT.sizeDelta = new Vector2(260, 90); var hudImg = hudPanel.AddComponent<Image>(); hudImg.color = new Color(0,0,0,0.6f);
        CreateTextUI(hudPanel.transform, "Wave: 0", new Vector2(10,-10)); CreateTextUI(hudPanel.transform, "Enemies: 0", new Vector2(10,-30)); CreateTextUI(hudPanel.transform, "Gate: CLOSED", new Vector2(10,-50));

        // Target Panel
        var targetPanel = new GameObject("TargetPanel"); targetPanel.transform.SetParent(canvasGO.transform); var tRect = targetPanel.AddComponent<RectTransform>(); tRect.anchorMin = new Vector2(1,1); tRect.anchorMax = new Vector2(1,1); tRect.pivot = new Vector2(1,1); tRect.anchoredPosition = new Vector2(-10,-10); tRect.sizeDelta = new Vector2(280, 120); var tImg = targetPanel.AddComponent<Image>(); tImg.color = new Color(0,0,0,0.5f); 
        CreateTextUI(targetPanel.transform, "-", new Vector2(-10,-10)); CreateTextUI(targetPanel.transform, "Dist: -", new Vector2(-10,-30));
        // HP bars (visual placeholders)
        CreateBarUI(targetPanel.transform, new Vector2(-10,-50), Color.cyan); CreateBarUI(targetPanel.transform, new Vector2(-10,-70), Color.gray); CreateBarUI(targetPanel.transform, new Vector2(-10,-90), Color.red);

        // Enemy List Panel (left)
        var listPanel = new GameObject("EnemyListPanel"); listPanel.transform.SetParent(canvasGO.transform); var listRT = listPanel.AddComponent<RectTransform>(); listRT.anchorMin = new Vector2(0,0); listRT.anchorMax = new Vector2(0,1); listRT.pivot = new Vector2(0,0); listRT.anchoredPosition = new Vector2(10,10); listRT.sizeDelta = new Vector2(260, 420); var sc = listPanel.AddComponent<ScrollRect>(); var content = new GameObject("Content"); content.transform.SetParent(listPanel.transform); var cRT = content.AddComponent<RectTransform>(); cRT.sizeDelta = new Vector2(260, 1000); var vg = content.AddComponent<VerticalLayoutGroup>(); vg.childForceExpandHeight = false; vg.spacing = 4; sc.content = cRT;

        // Perk Panel (center)
        var perkPanel = new GameObject("PerkPanel"); perkPanel.transform.SetParent(canvasGO.transform); var pRT = perkPanel.AddComponent<RectTransform>(); pRT.sizeDelta = new Vector2(420, 180); pRT.anchorMin = new Vector2(0.5f,0.5f); pRT.anchorMax = new Vector2(0.5f,0.5f); pRT.pivot = new Vector2(0.5f,0.5f); perkPanel.SetActive(false); var pImg = perkPanel.AddComponent<Image>(); pImg.color = new Color(0,0,0,0.8f);
        // 3 perk buttons
        int btnCount = 3; for (int i=0; i<btnCount; i++) { var btnGO = new GameObject("PerkBtn"+i); btnGO.transform.SetParent(perkPanel.transform); var btn = btnGO.AddComponent<Button>(); var btnImg = btnGO.AddComponent<Image>(); btnImg.color = new Color(0.15f,0.35f,0.6f); var rt = btnGO.GetComponent<RectTransform>(); rt.sizeDelta = new Vector2(120, 40); rt.anchoredPosition = new Vector2(-120 + i*120, -40); var txGO = new GameObject("Text"); txGO.transform.SetParent(btnGO.transform); var txt = txGO.AddComponent<Text>(); txt.text = (new string[] {"Урон +20%","Конденсатор +20%","Щиты +25%"})[i]; txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); txt.alignment = TextAnchor.MiddleCenter; txt.color = Color.white; var trt = txGO.GetComponent<RectTransform>(); trt.sizeDelta = new Vector2(120,40); trt.localPosition = Vector3.zero; btn.onClick.AddListener(() => SpaceGameBridge.ApplyPerkStatic(i)); }
        // Initial UI text will be updated at runtime by SpaceGameManager
        // No need to assign text references here
    }

    static Text CreateTextUI(Transform parent, string text, Vector2 pos)
    {
        var go = new GameObject("Text"); go.transform.SetParent(parent); var t = go.AddComponent<Text>(); t.text = text; t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); t.color = Color.white; t.alignment = TextAnchor.UpperLeft; var rt = go.GetComponent<RectTransform>(); rt.sizeDelta = new Vector2(240, 24); rt.anchoredPosition = pos; return t;
    }
    // Removed legacy placeholder for CreateCanvasUI to avoid duplicate definitions
    static void CreateBarUI(Transform parent, Vector2 pos, Color color) { /* Placeholder */ }
}
