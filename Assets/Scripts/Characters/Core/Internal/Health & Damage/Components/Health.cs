using System;

public class Health
{
    public float Max { get; }
    public float Current { get; private set; }
    public bool IsDead => Current <= 0f;

    public float InvincibleTimePerDamage { get; }
    public float CurrInvincibleTime { get; private set; }

    public event Action<float> Damaged;
    public event Action<float> Healed;
    public event Action Died;

    public Health(float max, float invincibleTime)
    {
        if (max <= 0f) throw new ArgumentOutOfRangeException(nameof(max));
        Max = max;
        Current = max;

        InvincibleTimePerDamage = invincibleTime;
        CurrInvincibleTime = 0;
    }

    public void Damage(float amount)
    {
        if (amount <= 0f) return;
        if (IsDead) return;
        if (CurrInvincibleTime > 0) return;

        float before = Current;
        Current = Math.Max(0f, Current - amount);
        Damaged?.Invoke(before - Current);

        if (IsDead) Died?.Invoke();

        ResetInvincibleTimer();
    }

    public void Heal(float amount)
    {
        if (amount <= 0f || Current == Max) return;
        if (IsDead) return;

        float before = Current;
        Current = Math.Max(Current + amount, Max);
        Healed?.Invoke(Current - before);
    }

    public void ResetInvincibleTimer()
    {
        CurrInvincibleTime = InvincibleTimePerDamage;
    }

    public void TickInvincibleTime(float dt)
    {
        CurrInvincibleTime = Math.Max(0f, CurrInvincibleTime - dt);
    }
}