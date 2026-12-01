using UnityEngine;

[RequireComponent(typeof(AttackSpriteSwitcher))]
public class HazardInit : Bullet
{
    AttackSpriteSwitcher attackSpriteSwitcher;

    void Awake()
    {
        attackSpriteSwitcher = GetComponent<AttackSpriteSwitcher>();
    }

    public override void Init(AttackContext context)
    {
        if(context.bulletLifetime != 0) attackSpriteSwitcher.cycleThroughSpritesheetInSeconds = context.bulletLifetime;
    }
}
