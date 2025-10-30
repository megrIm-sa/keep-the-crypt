using UnityEngine;

/// <summary>
/// Ловушка-шипы, которые активируются при соприкосновении с героем и наносят урон.
/// После активации автоматически возвращаются в исходное состояние.
/// </summary>
[RequireComponent(typeof(Collider2D), typeof(Animator))]
public class SpikeTrap : MonoBehaviour
{
    [Header("Activation Settings")]
    [Tooltip("Сколько времени шипы остаются активными после активации.")]
    public float activeTime = 1.0f;

    [Tooltip("Время перед тем, как ловушка снова сможет сработать.")]
    public float cooldownTime = 1.5f;

    [Header("Damage Settings")]
    public int damage = 10;
    public LayerMask targetLayers;

    [Header("Animation")]
    public string animTriggerActivate = "Activate";
    public string animTriggerDeactivate = "Deactivate";

    private Animator animator;
    private Collider2D damageCollider;
    private bool isActive = false;
    private bool onCooldown = false;

    void Awake()
    {
        animator = GetComponent<Animator>();
        damageCollider = GetComponent<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
                // Игнорируем если в кулдауне
        if (onCooldown || isActive) return;

        if (((1 << other.gameObject.layer) & targetLayers) == 0)
            return;

        // Активируем ловушку
        StartCoroutine(ActivateTrap(other));
    }

    private System.Collections.IEnumerator ActivateTrap(Collider2D target)
    {
        Debug.Log("Ловушка активирована");

        isActive = true;
        onCooldown = true;

        animator.SetTrigger(animTriggerActivate);

        // Подождем небольшую задержку перед уроном (если нужно — чтобы совпало с анимацией)
        yield return new WaitForSeconds(0.1f);

        // Наносим урон
        if (target != null && ((1 << target.gameObject.layer) & targetLayers) != 0)
        {
            Entity entity = target.GetComponent<Entity>();
            if (entity != null)
            {
                entity.TakeDamage(damage);
                entity.movementController.ApplySlowdown(0.1f, 0.2f);
            }
            Debug.Log($"SpikeTrap hit {target.name} for {damage} damage.");
        }

        // Ждем, пока шипы остаются активными
        yield return new WaitForSeconds(activeTime);

        animator.SetTrigger(animTriggerDeactivate);
        isActive = false;

        // Ждем кулдаун, прежде чем ловушка снова станет готова
        yield return new WaitForSeconds(cooldownTime);
        onCooldown = false;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = isActive ? Color.red : Color.gray;
        Gizmos.DrawWireCube(transform.position, GetComponent<Collider2D>().bounds.size);
    }
#endif
}
