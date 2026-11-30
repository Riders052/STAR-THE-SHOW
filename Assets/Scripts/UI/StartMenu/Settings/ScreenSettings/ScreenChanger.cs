using TMPro;
using UnityEngine;

public class ScreenChanger : MonoBehaviour
{
    [SerializeField] private TMP_Text screenMode;

    public SettingsConfigHolder settingsConfigHolder;
    public void ChangeScreen()
    {
        if(!settingsConfigHolder.settingsConfig.isFullScreen)
        {
            FullScreen();
        }
        else
        {
            Window();
        }
    }

    private void FullScreen()
    {
        Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
        settingsConfigHolder.settingsConfig.isFullScreen = true;
        
        screenMode.text = "П-Э";
    }

    private void Window()
    {
        Screen.fullScreenMode = FullScreenMode.Windowed;
        settingsConfigHolder.settingsConfig.isFullScreen = false;

        screenMode.text = "В окне";
    }
}
