using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class MainScreen : MonoBehaviour
{
    [SerializeField] private Button newGame, settings, exit;

    [SerializeField] private Image dark;

    [SerializeField] private Canvas settingsMenu, startMenu;

    [SerializeField] private GameObject openCloseManager, scenesLoaderManager;
    [SerializeField] private Texture2D cursor;

    private Color settingsColor;

    void Start()
    {
        newGame.onClick.AddListener(NewGame);
        settings.onClick.AddListener(OpenSettings);

        Cursor.SetCursor(cursor, Vector2.zero, CursorMode.ForceSoftware);

        if (ColorUtility.TryParseHtmlString("#f39120", out Color color))
        {
            settingsColor = color;
        }
    }

    public void OpenSettings()
    {
        Debug.Log("Settings");
        StartCoroutine(openCloseManager.GetComponent<OpenCloseManager>().Dark(this.gameObject, settingsMenu.gameObject, settingsColor));
    }

    public void NewGame()
    {
        scenesLoaderManager.GetComponent<ScenesLoaderManager>().LoadScene("Lobby");
        startMenu.gameObject.SetActive(false);
    }
}
