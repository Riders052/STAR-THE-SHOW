using UnityEngine;
using UnityEngine.Events;

public class Settings : MonoBehaviour
{
    [SerializeField] private SettingsConfig defaultSettings;

    [SerializeField] private GameObject openCloseManager;
    [SerializeField] private Canvas mainScreen;

    public SettingsConfigHolder settingsConfigHolder;

    public UnityEvent<SettingsConfig> OnSettingsUpdated;
    
    private Color mainScreenColor;
    
    void Start()
    {
        if (ColorUtility.TryParseHtmlString("#ec4624", out Color сolor))
        {
            mainScreenColor = сolor;
        }

        settingsConfigHolder.settingsConfig = defaultSettings;
        OnSettingsUpdated?.Invoke(settingsConfigHolder.settingsConfig);

        this.gameObject.SetActive(false);
    }

    public void Exit()
    {
        StartCoroutine(openCloseManager.GetComponent<OpenCloseManager>().OpenCloseSettings(this.gameObject, mainScreen.gameObject, mainScreenColor));
    }

}
