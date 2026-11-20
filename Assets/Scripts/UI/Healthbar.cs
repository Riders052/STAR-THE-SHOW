using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
public class Healthbar : MonoBehaviour
{
    public HealthComponent trackedHealthComponent;
    public Vector2 offset;
    public float currentHealthFontSize;

    TextMeshProUGUI text;
    RectTransform rectTransform;

    float shakeAmount;
    float shakeStrength;
    void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();
        rectTransform = GetComponent<RectTransform>();
    }

    // Update is called once per frame
    void Update()
    {
        text.text = $"<size={currentHealthFontSize}>{trackedHealthComponent.Health.Current}</size>/{trackedHealthComponent.Health.Max}";

        rectTransform.position = Camera.main.WorldToScreenPoint(trackedHealthComponent.transform.position + (Vector3)offset) + Vector3.up * shakeAmount * shakeStrength;

        shakeAmount = Mathf.Max(0, shakeAmount - Time.deltaTime);
    }

    public void ShakeOnDamage(DamageTakenEvent damageTakenEvent)
    {
        if(damageTakenEvent.Health == trackedHealthComponent.Health)
        {
            shakeAmount = damageTakenEvent.Amount;
        }
    }
}
