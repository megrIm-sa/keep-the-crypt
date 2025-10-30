using UnityEngine;

public class ToxicDebuff : Debuff
{
    private int damagePerTick;
    private float slowMultiplier;

    public ToxicDebuff(Entity target, float duration, int damagePerTick, float slowMultiplier)
        : base(target, "Toxic", duration, 1f)
    {
        this.damagePerTick = damagePerTick;
        this.slowMultiplier = slowMultiplier;
    }

    protected override void OnStart()
    {
        movement.ApplyPermanentSlow(slowMultiplier);
        Debug.Log($"{target.entityName} получил дебафф {Name}.");
    }

    protected override void OnTick()
    {
        target.TakeDamage(damagePerTick);
    }

    protected override void OnEnd()
    {
        movement.RemovePermanentSlow(slowMultiplier);
        Debug.Log($"{target.entityName} дебафф {Name} снят.");
    }
}
