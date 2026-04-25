using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.IO;

public static class SpaceCombatSceneTemplate
{
    [MenuItem("Tools/Space Roguelike/Create Space Combat Scene Template")]
    static void CreateTemplate()
    {
        // Create new empty scene
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "SpaceCombatScene";

        // Root
        var root = new GameObject("SpaceSceneRoot");

        // Player
        var player = new GameObject("PlayerShip");
        player.tag = "Player";
        player.transform.SetParent(root.transform);
        player.AddComponent<CapsuleCollider>();
        var rb = player.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        player.AddComponent<SimpleShipController3D>();

        // Enemies root
        var enemyRoot = new GameObject("Enemies");
        enemyRoot.transform.SetParent(root.transform);

        // Enemy template (will be saved as prefab)
        var enemyTemplate = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        enemyTemplate.name = "EnemyTemplate";
        enemyTemplate.transform.SetParent(root.transform);
        enemyTemplate.transform.localScale = Vector3.one * 1.6f;
        enemyTemplate.AddComponent<EnemyShip3D>();
        enemyTemplate.tag = "Enemy";
        enemyTemplate.SetActive(false);

        // Save as prefab
        var prefDir = "Assets/Prefabs";
        if (!Directory.Exists(prefDir)) Directory.CreateDirectory(prefDir);
        string prefabPath = prefDir + "/EnemyTemplate.prefab";
        var prefab = UnityEditor.PrefabUtility.SaveAsPrefabAsset(enemyTemplate, prefabPath);
        var enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);

        // Camera
        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.01f, 0.02f, 0.05f, 1f);
        cam.fieldOfView = 58f;
        camGo.AddComponent<AudioListener>();
        var follow = camGo.AddComponent<SimpleCameraFollow3D>();
        follow.target = player.transform;
        follow.offset = new Vector3(0f, 5.5f, -13f);

        // Director
        var directorGo = new GameObject("CombatDirector");
        directorGo.transform.SetParent(root.transform);
        var director = directorGo.AddComponent<SpaceCombatDirector3D>();
        director.playerShip = player.transform;
        director.playerController = player.GetComponent<SimpleShipController3D>();
        director.mainCamera = cam;
        director.enemyRoot = enemyRoot.transform;
        director.enemyPrefab = enemyPrefab;

        // HUD (minimal)
        var canvasGo = new GameObject("HUDCanvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGo.AddComponent<CanvasScaler>();
        canvasGo.AddComponent<GraphicRaycaster>();
        var waveTextGo = new GameObject("WaveText");
        waveTextGo.transform.SetParent(canvasGo.transform);
        var waveText = waveTextGo.AddComponent<Text>();
        waveText.text = "Wave 1";
        // Use LegacyRuntime font instead of Arial for built-in font (Unity 2022+)
        waveText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        waveText.fontSize = 14;
        waveText.color = Color.white;
        var rt = waveText.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 0f);
        rt.anchorMax = new Vector2(0f, 0f);
        rt.anchoredPosition = new Vector2(20f, 20f);
        rt.sizeDelta = new Vector2(200f, 40f);

        // Save scene
        string scenePath = "Assets/Scenes/SpaceCombatScene.unity";
        if (!Directory.Exists("Assets/Scenes")) Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, scenePath);
        EditorUtility.DisplayDialog("Template Created", "Space Combat Scene template created at " + scenePath, "OK");
        // Cleanup kept objects in memory
        // Note: changes are saved in the created scene
    }
}
