using UnityEngine;
using UnityEngine.Events;

[DisallowMultipleComponent]
public class HealthComponent : MonoBehaviour
{
    [SerializeField] float maxHealth = 10f;
    [SerializeField] float invincibleTimePerDamage = .25f;

    public Health Health { get; private set; }

    public UnityEvent OnDamage;
    public UnityEvent OnDeath;
    public UnityEvent OnHeal;

    void Awake()
    {
        Health = new Health(maxHealth, invincibleTimePerDamage);
        Health.Damaged += _ => OnDamage?.Invoke();
        Health.Died += () => OnDeath?.Invoke();
        Health.Healed += _ => OnHeal?.Invoke();
    }

    public void FixedUpdate()
    {
        Health.TickInvincibleTime(Time.fixedDeltaTime);
    }

    public void ResetInvincibleTimer() => Health.ResetInvincibleTimer();
    public void DealDamage(float dmg) => Health.Damage(dmg);
    public void Heal(float dmg) => Health.Heal(dmg);
}
