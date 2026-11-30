using UnityEngine;
using UnityEngine.UI;
using System.Collections;

[RequireComponent(typeof(Button))]
public class ExitButtonSwitcher : MonoBehaviour
{
    Button button;
    public LocationSwitchEventBus locationSwitchEventBus;

    void Awake()
    {
        button = GetComponent<Button>();
    }

    void OnEnable()
    {
        locationSwitchEventBus.Subscribe(SwitchButton);
    }

    void OnDisable()
    {
        locationSwitchEventBus.Unsubscribe(SwitchButton);
    }

    public void SwitchButton(LocationSwitchEvent switchEvent)
    {
        StartCoroutine(SwitchButtonCoroutine(switchEvent));
    }

    IEnumerator SwitchButtonCoroutine(LocationSwitchEvent switchEvent)
    {
        Color buttonColor;

        float t = 0;
        while (t < switchEvent.locationSwitchingData.UIFadeOutDuration)
        {
            buttonColor = button.image.color;
            buttonColor.a -= Time.deltaTime / switchEvent.locationSwitchingData.UIFadeOutDuration;

            button.image.color = buttonColor;

            t += Time.deltaTime;

            yield return new WaitForEndOfFrame();
        }

        buttonColor = button.image.color;
        buttonColor.a = 0;

        button.image.color = buttonColor;

        button.image.sprite = switchEvent.locationData.exitButtonSprite;

        yield return new WaitForSeconds(switchEvent.locationSwitchingData.locationSwitchDuration - switchEvent.locationSwitchingData.UIFadeOutDuration - switchEvent.locationSwitchingData.UIFadeInDuration);

        t = 0;
        while (t < switchEvent.locationSwitchingData.UIFadeInDuration)
        {
            buttonColor.a += Time.deltaTime / switchEvent.locationSwitchingData.UIFadeInDuration;

            button.image.color = buttonColor;

            t += Time.deltaTime;

            yield return new WaitForEndOfFrame();
        }

    }
}
