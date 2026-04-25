using UnityEngine;
using UnityEditor;

public class CreateCubeOnScene : MonoBehaviour
{
    [MenuItem("GameObject/Cube")]
    public static void CreateCube()
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = "Cube";
        
        Rigidbody rb = cube.AddComponent<Rigidbody>();
        rb.mass = 1f;
        rb.drag = 0f;
        rb.angularDrag = 0f;
        
        // Переместить на сцену 1
        EditorSceneManager.SaveScene(EditorApplication.currentScene);
    }
}