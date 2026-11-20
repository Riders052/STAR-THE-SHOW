using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
public class Healthbar : MonoBehaviour
{
    public HealthComponent trackedHealthComponent;
    public EventBus<DamageTakenEvent> DamageTakenEventBus;
    public Vector2 offset;
    public float currentHealthFontSize;

    TextMeshProUGUI text;
    RectTransform rectTransform;

    float shakeAmount;
    public float shakeStrength;
    public float shakeDecaySpeed;
    void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();
        rectTransform = GetComponent<RectTransform>();
    }

    void OnEnable()
    {
        DamageTakenEventBus?.Subscribe((_) => {ShakeOnDamage(_);});
    }

    void OnDisable()
    {
        DamageTakenEventBus?.Unsubscribe((_) => { ShakeOnDamage(_); });
    }

    // Update is called once per frame
    void Update()
    {
        text.text = $"<size={currentHealthFontSize}>{trackedHealthComponent.Health.Current}</size>/{trackedHealthComponent.Health.Max}";

        rectTransform.position = Camera.main.WorldToScreenPoint(trackedHealthComponent.transform.position + (Vector3)offset) + Vector3.up * shakeAmount * Random.Range(-1, 1) * shakeStrength;

        shakeAmount = Mathf.Max(0, shakeAmount - Time.deltaTime * 2);
    }

    public void ShakeOnDamage(DamageTakenEvent damageTakenEvent)
    {
        if(damageTakenEvent.Health == trackedHealthComponent.Health)
        {
            shakeAmount = damageTakenEvent.Amount;
        }
    }
}
