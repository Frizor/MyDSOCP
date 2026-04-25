using UnityEngine;

public class GameSceneSetup : MonoBehaviour
{
    void Start()
    {
        // === 1. Камера ===
        GameObject camera = new GameObject("MainCamera");
        Camera camComponent = camera.AddComponent<Camera>();
        camera.GetComponent<Camera>().nearClipPlane = 0.3f;
        camera.GetComponent<Camera>().farClipPlane = 1000f;

        // Позиционируем камеру как обычно в игре EVE Survivors
        camera.transform.position = new Vector3(0, 5f, -10f);
        camera.transform.rotation = Quaternion.Euler(45f, 0f, 0f);

        // === 2. Игрок (Синий куб) ===
        GameObject playerObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        playerObj.name = "PlayerShip";
        Rigidbody playerRb = playerObj.AddComponent<Rigidbody>();
        playerRb.mass = 1f;
        playerRb.useGravity = false; // Космический корабль
        playerObj.transform.position = new Vector3(0, 1f, 0);

        // === 3. Враги (Красные кубы) ===
        for (int i = 0; i < 3; i++)
        {
            GameObject enemyObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            enemyObj.name = $"Enemy{i + 1}";
            Rigidbody enemyRb = enemyObj.AddComponent<Rigidbody>();
            enemyRb.mass = 1f;
            enemyRb.useGravity = false;
            
            // Расставляем врагов по кругу вокруг игрока
            float angle = (i / 3.0f) * Mathf.PI * 2f;
            float orbitRadius = 5f;
            enemyObj.transform.position = new Vector3(
                Mathf.Sin(angle) * orbitRadius + playerObj.transform.position.x,
                1f,
                Mathf.Cos(angle) * orbitRadius + playerObj.transform.position.z
            );

            // Разноцветим врагов
            Color colors = new[] { Color.red, Color.magenta, Color.yellow }[i];
            enemyObj.GetComponent<Renderer>().material.color = colors;
        }

        // === 4. Свет ===
        GameObject directionalLight = new GameObject("DirectionalLight");
        Light dirLight = directionalLight.AddComponent<Light>();
        dirLight.type = LightType.Directional;
        dirLight.intensity = 1f;
        dirLight.transform.position = new Vector3(0, 10f, 5f);

        // === 5. Пол (для визуализации) ===
        GameObject floor = new GameObject("Floor");
        MeshRenderer renderer = floor.AddComponent<MeshRenderer>();
        MeshFilter filter = floor.AddComponent<MeshFilter>();
        
        // Простая плоскость пола
        Plane plane = new Plane();
        PlaneUtility.CreatePlane(filter, 0.1f);
        renderer.material.color = new Color(0.1f, 0.2f, 0.3f);
    }
}

// Вспомогательный класс для создания плоскости пола
public static class PlaneUtility
{
    public static void CreatePlane(MeshFilter meshFilter, float size)
    {
        Mesh mesh = new Mesh();
        Vector3[] vertices = new Vector3[4];
        int[] triangles = new int[6];

        vertices[0] = new Vector3(-size * 0.5f, 0, -size * 0.5f);
        vertices[1] = new Vector3(size * 0.5f, 0, -size * 0.5f);
        vertices[2] = new Vector3(size * 0.5f, 0, size * 0.5f);
        vertices[3] = new Vector3(-size * 0.5f, 0, size * 0.5f);

        mesh.vertices = vertices;
        triangles = new int[] { 0, 1, 2, 2, 1, 3 };
        mesh.triangles = triangles;
        
        mesh.RecalculateNormals();
        meshFilter.mesh = mesh;
    }
}