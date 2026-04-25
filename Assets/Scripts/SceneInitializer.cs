using UnityEngine;

// Scene bootstrapper: creates a minimal space battle scene at runtime and
// attaches the SpaceGameManager to drive the gameplay.
public class SceneInitializer : MonoBehaviour
{
    void Awake()
    {
        EnsureMainCamera();
        EnsureDirLight();
        EnsureSpaceGameManager();
        // Environment (stars) handled by SpaceGameManager.InitEnvironment if available
    }

    void EnsureMainCamera()
    {
        if (Camera.main != null) return;
        var camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        var cam = camObj.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        camObj.transform.position = new Vector3(0, 0, -10);
    }

    void EnsureDirLight()
    {
        if (FindObjectOfType<Light>() != null) return;
        var lightObj = new GameObject("Directional Light");
        var light = lightObj.AddComponent<Light>();
        light.type = LightType.Directional; light.intensity = 1f;
        lightObj.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
    }

    void EnsureSpaceGameManager()
    {
        if (FindObjectOfType<SpaceGameManager>() != null) return;
        var root = new GameObject("SpaceGameRoot");
        var sm = root.AddComponent<SpaceGameManager>();
        sm.InitEnvironment();
        // Configure orbiting camera if possible
        Camera cam = Camera.main;
        if (cam != null)
        {
            var orbit = cam.gameObject.GetComponent<CameraOrbit>();
            if (orbit == null) orbit = cam.gameObject.AddComponent<CameraOrbit>();
            orbit.distance = 12f;
            orbit.yaw = 0f; orbit.pitch = 20f; // initial angles
            orbit.target = sm.PlayerTransform;
        }
    }
}
