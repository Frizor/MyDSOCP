using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.IO;

public static class SceneToolsEditor
{
    [MenuItem("Tools/Create Space Scene")]
    public static void CreateSpaceScene()
    {
        // Create a new scene with default game objects
        var newScene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        // Add a bootstrap object that will initialize the actual scene objects at runtime
        var bootstrap = new GameObject("SceneBootstrap");
        bootstrap.AddComponent<SceneInitializer>();

        // Ensure the Scenes directory exists and save the scene there
        string dir = Path.Combine(Application.dataPath, "Scenes");
        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
        string assetPath = Path.Combine("Assets", "Scenes", "SpaceScene.unity");
        EditorSceneManager.SaveScene(newScene, assetPath);

        // Highlight the new asset in the Project view
        AssetDatabase.Refresh();
        Object sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(assetPath);
        if (sceneAsset != null)
        {
            EditorGUIUtility.PingObject(sceneAsset);
        }
        Debug.Log("Space scene created at /Assets/Scenes/SpaceScene.unity");
    }
}
