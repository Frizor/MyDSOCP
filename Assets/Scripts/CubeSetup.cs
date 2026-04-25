using UnityEngine;

public class CubeSetup : MonoBehaviour
{
    void Start()
    {
        // Создаем объект Куб
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = "MyCube";

        // Прикрепляем Rigidbody к кубу
        Rigidbody rb = cube.AddComponent<Rigidbody>();
    }
}