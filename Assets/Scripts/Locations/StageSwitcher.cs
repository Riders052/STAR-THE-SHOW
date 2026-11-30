using System.Collections;
using UnityEngine;

public class StageSwitcher : MonoBehaviour
{
    public SpriteRenderer frontStage, backStage;
    public LocationSwitchEventBus locationSwitchEventBus;

    void OnEnable()
    {
        locationSwitchEventBus.Subscribe(SwitchStages);
    }

    void OnDisable()
    {
        locationSwitchEventBus.Unsubscribe(SwitchStages);
    }

    public void SwitchStages(LocationSwitchEvent switchEvent)
    {
        StartCoroutine(SwitchStagesCoroutine(switchEvent));
    }

    IEnumerator SwitchStagesCoroutine(LocationSwitchEvent switchEvent)
    {
        float t = 0;

        backStage.sprite = switchEvent.locationData.stageSprite;

        Color frontStageColor = frontStage.color;

        while (t < switchEvent.locationSwitchingData.locationSwitchDuration)
        {
            frontStageColor.a -= Time.deltaTime / switchEvent.locationSwitchingData.locationSwitchDuration;

            frontStage.color = frontStageColor;

            t += Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }

        frontStageColor.a = 1;
        frontStage.color = frontStageColor;
        frontStage.sprite = switchEvent.locationData.stageSprite;
    }
}
