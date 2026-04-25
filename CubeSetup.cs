using UnityEngine;
public class CreateCubeOnScene : MonoBehaviour
{
    [ContextMenu("Create Cube")]
    public void Create()
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = "Cube";
        Rigidbody rb = cube.AddComponent<Rigidbody>();
        rb.mass = 1f;
        rb.drag = 0f;
        rb.angularDrag = 0f;
        
        EditorSceneManager.SaveScene(EditorApplication.currentScene);
    }
}