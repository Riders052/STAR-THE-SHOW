using NUnit.Framework;
using TMPro;
using UnityEngine;

public class ScreenChanger : MonoBehaviour
{
    [SerializeField] private TMP_Text screenMode;

    private bool isFullScreen = false;
    public void ChangeScreen()
    {
        if(!isFullScreen)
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
        isFullScreen = true;
        
        screenMode.text = "П-Э";
    }

    private void Window()
    {
        Screen.fullScreenMode = FullScreenMode.Windowed;
        isFullScreen = false;

        screenMode.text = "В окне";
    }
}
