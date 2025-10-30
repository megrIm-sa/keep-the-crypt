using UnityEngine;
using System;

[RequireComponent(typeof(MovementController))]
public abstract class Entity : MonoBehaviour
{
    [Header("Entity Stats")]
    public string entityName = "Entity";
    public int maxHealth = 100;
    public int currentHealth;
    public float attackRange = 0.5f;
    public float attackCooldown = 1.5f;
    public int attackDamage = 10;

    [HideInInspector] public Animator animator;

    // События
    public event Action<Entity> OnDeath;
    public event Action<int, int> OnDamage; // (currentHealth, maxHealth)

    public bool died = false;
    private SpriteRenderer spriteRenderer;
    public MovementController movementController;

    protected virtual void Awake()
    {
        died = false;
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sortingOrder = UnityEngine.Random.Range(0, 100);
        movementController = GetComponent<MovementController>();
    }

    public virtual void TakeDamage(int damage)
    {
        if (currentHealth <= 0) return; // Уже мёртв

        Debug.Log($"{entityName} takes {damage} damage");
        currentHealth -= damage;
        animator.SetTrigger("Hurt");

        // Вызываем событие урона
        OnDamage?.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0)
            Die();
    }

    protected virtual void Die()
    {
        Debug.Log($"{entityName} has died");

        if (animator != null)
            animator.SetTrigger("Die");

        died = true;

        // Вызов события смерти
        OnDeath?.Invoke(this);

        // Уничтожаем после небольшой задержки
        Destroy(gameObject, 1f);
    }
}
