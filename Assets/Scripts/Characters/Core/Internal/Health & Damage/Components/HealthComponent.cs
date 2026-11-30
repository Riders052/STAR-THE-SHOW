using System.Runtime.Serialization.Formatters;
using UnityEngine;
using UnityEngine.Events;

[DisallowMultipleComponent]
public class HealthComponent : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] float maxHealth = 10f;
    [SerializeField] float invincibleTimePerDamage = .25f;
    
    public Health Health { get; private set; }

    [Header("Events & Event Buses")]
    public EventBus<DamageTakenEvent> DamageEventBus;
    public EventBus<DeathEvent> DeathEventBus;
    public EventBus<HealedEvent> HealEventBus;

    public UnityEvent<DamageTakenEvent> OnTakenDamage;
    public UnityEvent<DeathEvent> OnDeath;
    public UnityEvent<HealedEvent> OnHealed;
    void Awake()
    {
        Health = new Health(maxHealth, invincibleTimePerDamage);
        Health.Damaged += _ => DamageEventBus?.Raise(new DamageTakenEvent(this, _));
        Health.Died += () => DeathEventBus?.Raise(new DeathEvent(this));
        Health.Healed += _ => HealEventBus?.Raise(new HealedEvent(this, _));
    }

    void OnEnable()
    {
        DamageEventBus?.Subscribe((_) => { OnTakenDamage?.Invoke(_); });
        DeathEventBus?.Subscribe((_) => { OnDeath?.Invoke(_); });
        HealEventBus?.Subscribe((_) => { OnHealed?.Invoke(_); });
    }
    
    void OnDisable()
    {
        DamageEventBus?.Unsubscribe((_) => { OnTakenDamage?.Invoke(_); });
        DeathEventBus?.Unsubscribe((_) => { OnDeath?.Invoke(_); });
        HealEventBus?.Unsubscribe((_) => { OnHealed?.Invoke(_); });
    }

    public void FixedUpdate()
    {
        Health.TickInvincibleTime(Time.fixedDeltaTime);
    }

    public void ResetInvincibleTimer() => Health.ResetInvincibleTimer();
    public void DealDamage(float dmg) => Health.Damage(dmg);
    public void Heal(float dmg) => Health.Heal(dmg);
}
