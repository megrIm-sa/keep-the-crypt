using UnityEngine;

[RequireComponent(typeof(Combatant))]
public class CombatInteractor : MonoBehaviour
{
    [Header("Settings")]
    public float detectionRadius = 0.5f;
    public LayerMask enemyLayer;

    private MovementController mover;
    private Combatant combatant;
    private bool isInCombat = false;
    private Entity currentTarget;

    void Awake()
    {
        mover = GetComponent<MovementController>();
        combatant = GetComponent<Combatant>();
    }

    void Update()
    {
        if (isInCombat) return;

        // Проверяем всех монстров вокруг
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, detectionRadius, enemyLayer);
        foreach (var col in colliders)
        {
            if (col.TryGetComponent(out Entity enemy) && !enemy.died)
            {
                StartCombat(enemy);
                break;
            }
        }
    }

    private void StartCombat(Entity enemy)
    {
        if (enemy == null || enemy.died) return;

        isInCombat = true;
        currentTarget = enemy;
        mover.StopMovement();

        enemy.OnDeath += OnMonsterDeath;

        combatant.Engage(enemy);

        Debug.Log($"{name} + engaged in combat with {enemy.name}");
    }

    private void OnMonsterDeath(Entity deadEnemy)
    {
        // Если умер текущий враг — завершаем бой
        if (currentTarget != null && deadEnemy == currentTarget)
        {
            Debug.Log($"Monster {deadEnemy.entityName} died — hero checks for next target.");

            // Отписываемся, чтобы избежать утечек
            deadEnemy.OnDeath -= OnMonsterDeath;

            // Завершаем бой
            EndCombat();

            // Проверяем, есть ли ещё живые монстры поблизости
            TryFindNextEnemy();
        }
    }

    private void TryFindNextEnemy()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, detectionRadius, enemyLayer);
        foreach (var col in colliders)
        {
            if (col != null && col.TryGetComponent(out Entity enemy) && !enemy.died)
            {
                if (enemy != null)
                {
                    StartCombat(enemy);
                }
                return; // если нашли живого — начинаем бой
            }
        }

        // если врагов больше нет — продолжаем движение
        mover.ResumeMovement();
    }

    private void EndCombat()
    {
        isInCombat = false;
        currentTarget = null;
        combatant.StopCombat();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
