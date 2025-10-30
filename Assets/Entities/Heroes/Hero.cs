using UnityEngine;
using System;

[RequireComponent(typeof(PathFollower))]
public class Hero : Entity
{
    private PathFollower pathFollower;
    private bool isRetreating = false;

    // Новый ивент для побега
    public event Action<Hero> OnEscaped;

    // Базовые значения характеристик
    [Header("Hero Stats")]
    [SerializeField] private int baseHP = 100;
    [SerializeField] private int baseDamage = 10;

    // Текущий уровень героя
    private int currentLevel = 1;

    protected override void Awake()
    {
        base.Awake();
        pathFollower = GetComponent<PathFollower>();

        // Подписка на побег из PathFollower
        pathFollower.OnHeroRetreated += HandleHeroEscaped;
    }

    protected void OnDestroy()
    {
        if (pathFollower != null)
            pathFollower.OnHeroRetreated -= HandleHeroEscaped;
    }

    /// <summary>
    /// Применяет параметры уровня к герою.
    /// </summary>
    public void ApplyLevelScaling(int level)
    {
        currentLevel = Mathf.Max(1, level);

        // Применяем формулы роста
        maxHealth = Mathf.RoundToInt(baseHP * Mathf.Pow(1.15f, currentLevel - 1));
        attackDamage = Mathf.RoundToInt(baseDamage * Mathf.Pow(1.10f, currentLevel - 1));
        currentHealth = maxHealth;

        Debug.Log($"Hero scaled to Level {currentLevel}: HP={maxHealth}, Damage={attackDamage}");
    }

    protected override void Die()
    {
        if (died) return;
        died = true;

        Debug.Log($"{entityName} has died! Retreating...");

        if (animator != null)
            animator.SetTrigger("Die");

        Invoke(nameof(StartRetreat), 1f);
    }

    private void StartRetreat()
    {
        if (isRetreating) return;
        isRetreating = true;

        pathFollower.StartRetreat();
    }

    private void HandleHeroEscaped()
    {
        Debug.Log($"{entityName} successfully escaped!");
        OnEscaped?.Invoke(this);
    }
}
