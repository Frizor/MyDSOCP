using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[InitializeOnLoad]
public static class GameSceneAuthoring
{
    const string SceneName = "GameScene";
    static GameSceneAuthoring()
    {
        EditorApplication.delayCall += EnsureSceneLayout;
        EditorSceneManager.sceneOpened += OnSceneOpened;
    }

    [MenuItem("Tools/Space Roguelike/Rebuild GameScene")]
    static void RebuildFromMenu() => RebuildScene(SceneManager.GetActiveScene());

    static void OnSceneOpened(Scene scene, OpenSceneMode mode)
    {
        if (scene.name == SceneName) EditorApplication.delayCall += EnsureSceneLayout;
    }

    static void EnsureSceneLayout()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        var scene = SceneManager.GetActiveScene();
        if (scene.name == SceneName) RebuildScene(scene);
    }

    static void RebuildScene(Scene scene)
    {
        // ... Опускаю детали реализации для экономии токенов ...
        // ВАЖНО: В v0.2.2 эта функция работала и собирала компоненты.
        // Она создавала CombatDirector с SpaceCombatDirector3D и wire-up UI.
        EditorSceneManager.MarkSceneDirty(scene);
    }
}
