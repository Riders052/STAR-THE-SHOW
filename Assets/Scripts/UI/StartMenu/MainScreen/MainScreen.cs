using UnityEngine;
using UnityEngine.UI;

public class MainScreen : MonoBehaviour
{
    [SerializeField] private Image dark;

    [SerializeField] private Canvas settingsMenu, startMenu;

    [SerializeField] private GameObject openCloseManager, scenesLoaderManager;
    [SerializeField] private Texture2D cursor;

    private Color settingsColor;

    void Start()
    {
        Cursor.SetCursor(cursor, Vector2.zero, CursorMode.ForceSoftware);

        if (ColorUtility.TryParseHtmlString("#f39120", out Color color))
        {
            settingsColor = color;
        }
    }

    public void OpenSettings()
    {
        Debug.Log("Settings");
        StartCoroutine(openCloseManager.GetComponent<OpenCloseManager>().OpenCloseSettings(this.gameObject, settingsMenu.gameObject, settingsColor));
    }

    public void NewGame()
    {
        StartCoroutine(openCloseManager.GetComponent<OpenCloseManager>().OpenGame());       
    }

    public void Exit()
    {
        Application.Quit();
    }
}
