using UnityEngine;

[RequireComponent(typeof(Entity))]
public class Combatant : MonoBehaviour
{
    private Entity entity;
    private Entity currentTarget;
    private bool isAttacking = false;
    private float attackTimer = 0f;

    void Awake()
    {
        entity = GetComponent<Entity>();
    }

    void Update()
    {
        if (currentTarget == null) return;
        if (entity.currentHealth <= 0) return;

        attackTimer -= Time.deltaTime;
        float distance = Vector2.Distance(transform.position, currentTarget.transform.position);

        if (distance <= entity.attackRange)
        {
            if (!isAttacking && attackTimer <= 0)
                Attack();
        }
    }

    public void Engage(Entity target)
    {
        currentTarget = target;
        //Debug.Log($"{entity.entityName} engaged in fight with {target.entityName}");
    }

    public void StopCombat()
    {
        //Debug.Log("StopCombat");
        currentTarget = null;
        isAttacking = false;
    }

    private void Attack()
    {
        //Debug.Log($"{entity.entityName} attacked");
        isAttacking = true;
        attackTimer = entity.attackCooldown;

        if (entity.animator != null)
            entity.animator.SetTrigger("Attack");
    }

    // Этот метод вызывается через Animation Event во время анимации атаки
    public void DealDamage()
    {
        if (currentTarget == null) return;
        currentTarget.TakeDamage(entity.attackDamage);
        isAttacking = false;
    }
}
