using UnityEngine;

public class SpaceSceneSetup : MonoBehaviour
{
    [Header("Player Settings")]
    public GameObject playerPrefab; // assign a cube prefab or primitive
    public Vector3 playerStart = new Vector3(0, 1f, 0);

    [Header("Star Settings")]
    public int starCount = 50;
    public float starRadiusMin = 0.2f;
    public float starRadiusMax = 0.5f;
    public float areaSize = 200f; // radius of the galaxy
    public Material starMaterial; // emissive material

    void Start()
    {
        CreatePlayer();
        GenerateStars();
    }

    void CreatePlayer()
    {
        GameObject player;
        if (playerPrefab != null)
            player = Instantiate(playerPrefab, playerStart, Quaternion.identity);
        else
        {
            player = GameObject.CreatePrimitive(PrimitiveType.Cube);
            player.transform.position = playerStart;
            player.name = "PlayerShip";
        }
        var rb = player.AddComponent<Rigidbody>();
        rb.useGravity = false;
    }

    void GenerateStars()
    {
        for (int i = 0; i < starCount; i++)
        {
            float radius = Random.Range(starRadiusMin, starRadiusMax);
            Vector3 pos = Random.insideUnitSphere * areaSize;
            GameObject star = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            star.transform.position = pos;
            star.transform.localScale = Vector3.one * radius * 2f; // diameter
            star.name = $"Star_{i}";
            var renderer = star.GetComponent<Renderer>();
            if (starMaterial != null)
                renderer.material = starMaterial;
            else
            {
                var mat = new Material(Shader.Find("Standard"));
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", Random.ColorHSV(0f,1f,0.7f,1f,0.8f,1f));
                renderer.material = mat;
            }
        }
    }
}
