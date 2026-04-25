using UnityEngine;

public class SimpleMenuController : MonoBehaviour
{
    public GameObject menuRoot;

    bool menuOpen;
    public bool IsMenuOpen => menuOpen;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        if (menuRoot != null) menuRoot.SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            ToggleMenu();
    }

    public void ToggleMenu()
    {
        menuOpen = !menuOpen;
        if (menuRoot != null) menuRoot.SetActive(menuOpen);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void OpenMenu()
    {
        menuOpen = true;
        if (menuRoot != null) menuRoot.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void CloseMenu()
    {
        menuOpen = false;
        if (menuRoot != null) menuRoot.SetActive(false);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
