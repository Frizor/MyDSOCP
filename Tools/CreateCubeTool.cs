using UnityEngine;

namespace MyTools
{
    public class CreateCubeTool : MonoBehaviour
    {
        [ContextMenu(\"Create Cube with Rigidbody\")]
        public void CreateCube()
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = \"Cube\";
            
            Rigidbody rb = cube.AddComponent<Rigidbody>();
            rb.mass = 1f;
            rb.drag = 0f;
            rb.angularDrag = 0f;
            
            Debug.Log(\"Cube created with Rigidbody\");
        }
    }
}