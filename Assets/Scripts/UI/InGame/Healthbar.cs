using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(Image))]
public class Healthbar : MonoBehaviour
{
    public HealthComponent trackedHealthComponent;
    public EventBus<DamageTakenEvent> DamageTakenEventBus;

    RectTransform rectTransform;
    Image image;
    public Sprite[] healthSprites;
    public Vector2 healthBarPosition;

    float shakeAmount;
    public Vector2 shakeStrength;
    public float shakeDecaySpeed;
    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        image = GetComponent<Image>();
    }

    void OnEnable()
    {
        DamageTakenEventBus?.Subscribe(ShakeOnDamage);
    }

    void OnDisable()
    {
        DamageTakenEventBus?.Unsubscribe(ShakeOnDamage);
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 shakeVector =
            new Vector2(
                Random.Range(-shakeStrength.x / 2f, shakeStrength.x / 2f),
                Random.Range(-shakeStrength.y / 2f, shakeStrength.y / 2f)
            );

        rectTransform.anchoredPosition = healthBarPosition + shakeVector * shakeAmount;
        
        if((int)trackedHealthComponent.Health.Current - 1 >= 0)
        {
            image.sprite = healthSprites[(int)trackedHealthComponent.Health.Current - 1];
        }
        else
        {
            image.color = new Color(image.color.r, image.color.g, image.color.b, Mathf.Max(0, image.color.a - Time.deltaTime));
        }

        shakeAmount = Mathf.Max(0, shakeAmount - Time.deltaTime * shakeDecaySpeed);
    }

    public void ShakeOnDamage(DamageTakenEvent damageTakenEvent)
    {
        if(damageTakenEvent.Health == trackedHealthComponent.Health)
        {
            shakeAmount = damageTakenEvent.Amount;
        }
    }
}
