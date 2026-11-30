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

    void Damage(DamageTakenEvent _) { OnTakenDamage?.Invoke(_); }
    void Death(DeathEvent _) { OnDeath?.Invoke(_); }
    void Heal(HealedEvent _) { OnHealed?.Invoke(_); }

    void Awake()
    {
        Health = new Health(maxHealth, invincibleTimePerDamage);
        Health.Damaged += _ => DamageEventBus?.Raise(new DamageTakenEvent(this, _));
        Health.Died += () => DeathEventBus?.Raise(new DeathEvent(this));
        Health.Healed += _ => HealEventBus?.Raise(new HealedEvent(this, _));
    }

    void OnEnable()
    {
        DamageEventBus?.Subscribe(Damage);
        DeathEventBus?.Subscribe(Death);
        HealEventBus?.Subscribe(Heal);
    }
    
    void OnDisable()
    {
        DamageEventBus?.Unsubscribe(Damage);
        DeathEventBus?.Unsubscribe(Death);
        HealEventBus?.Unsubscribe(Heal);
    }

    public void FixedUpdate()
    {
        Health.TickInvincibleTime(Time.fixedDeltaTime);
    }

    public void ResetInvincibleTimer() => Health.ResetInvincibleTimer();
    public void DealDamage(float dmg) => Health.Damage(dmg);
    public void Heal(float hl) => Health.Heal(hl);
}
