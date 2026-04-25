using UnityEngine;

public class CubeInitializer : MonoBehaviour
{
    void Start()
    {
        // 1. Create a new GameObject (the cube)
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = "PlayerCube"; // Rename for clarity
        
        // 2. Assign the Rigidbody component
        Rigidbody rb = cube.AddComponent<Rigidbody>();
        
        // Optional: Set initial position and scale
        cube.transform.position = transform.position + new Vector3(0, 1, 0);
    }
}