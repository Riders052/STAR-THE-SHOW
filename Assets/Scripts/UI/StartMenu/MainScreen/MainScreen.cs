using UnityEngine;
using UnityEngine.UI;

public class MainScreen : MonoBehaviour
{
    [SerializeField] private Image dark;

    [SerializeField] private Canvas settingsMenu, startMenu;

    [SerializeField] private GameObject openCloseManager, scenesLoaderManager;

    private Color settingsColor;

    void Start()
    {
        Screen.SetResolution(1920, 1080, FullScreenMode.Windowed);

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
