using UnityEngine;

[DisallowMultipleComponent]
public class HealthComponent : MonoBehaviour
{
    [SerializeField] float maxHealth = 10f;
    [SerializeField] float invincibleTimePerDamage = .25f;

    public Health Health { get; private set; }

    public EventBus<DamageTakenEvent> DamageEventBus;
    public EventBus<DeathEvent> DeathEventBus;
    public EventBus<HealedEvent> HealEventBus;

    void Awake()
    {
        Health = new Health(maxHealth, invincibleTimePerDamage);
        Health.Damaged += _ => DamageEventBus?.Raise(new DamageTakenEvent{Health = Health, Damage = _});
        Health.Died += () => DeathEventBus?.Raise(new DeathEvent{Health = Health});
        Health.Healed += _ => HealEventBus?.Raise(new HealedEvent { Health = Health, HealAmount = _ });
    }

    public void FixedUpdate()
    {
        Health.TickInvincibleTime(Time.fixedDeltaTime);
    }

    public void ResetInvincibleTimer() => Health.ResetInvincibleTimer();
    public void DealDamage(float dmg) => Health.Damage(dmg);
    public void Heal(float dmg) => Health.Heal(dmg);
}
