using UnityEngine;
using UnityEngine.UI;
using System.Collections;

[RequireComponent(typeof(Healthbar))]
[RequireComponent(typeof(Image))]
public class HealthbarSwitcher : MonoBehaviour
{
    Image image;
    Healthbar healthbar;
    public LocationSwitchEventBus locationSwitchEventBus;

    void Awake()
    {
        image = GetComponent<Image>();
        healthbar = GetComponent<Healthbar>();
    }

    void OnEnable()
    {
        locationSwitchEventBus.Subscribe(SwitchHealthbars);
    }

    void OnDisable()
    {
        locationSwitchEventBus.Unsubscribe(SwitchHealthbars);
    }

    public void SwitchHealthbars(LocationSwitchEvent switchEvent)
    {
        StartCoroutine(SwitchHealthbarsCoroutine(switchEvent));
    }

    IEnumerator SwitchHealthbarsCoroutine(LocationSwitchEvent switchEvent)
    {
        Color imageColor = image.color;

        float t = 0;
        while(t < switchEvent.locationSwitchingData.UIFadeOutDuration)
        {
            imageColor = image.color;
            imageColor.a -= Time.deltaTime / switchEvent.locationSwitchingData.UIFadeOutDuration;

            image.color = imageColor;

            t += Time.deltaTime;

            yield return new WaitForEndOfFrame();
        }

        imageColor = image.color;
        imageColor.a = 0;

        image.color = imageColor;

        healthbar.healthSprites = switchEvent.locationData.healthbarSprites;

        yield return new WaitForSeconds(switchEvent.locationSwitchingData.locationSwitchDuration - switchEvent.locationSwitchingData.UIFadeOutDuration - switchEvent.locationSwitchingData.UIFadeInDuration);

        t = 0;
        while (t < switchEvent.locationSwitchingData.UIFadeInDuration)
        {
            imageColor.a += Time.deltaTime / switchEvent.locationSwitchingData.UIFadeInDuration;

            image.color = imageColor;

            t += Time.deltaTime;

            yield return new WaitForEndOfFrame();
        }

    }
}
