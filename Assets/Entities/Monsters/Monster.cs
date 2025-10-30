using UnityEngine;

public class Monster : Entity
{
    protected override void Die()
    {
        base.Die();
        Debug.Log($"{entityName} was slain!");
    }
}