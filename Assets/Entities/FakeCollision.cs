using UnityEngine;

/// <summary>
/// FakeCollision — создаёт эффект лёгкого отталкивания между существами.
/// Работает только по оси X, чтобы предотвратить наложение.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class FakeCollision : MonoBehaviour
{
    [Header("Push Settings")]
    [Tooltip("Сила горизонтального отталкивания.")]
    public float pushForce = 2f;

    [Tooltip("Слои, с которыми будет происходить отталкивание.")]
    public LayerMask pushLayerMask;

    [Tooltip("Минимальное расстояние, на котором будет применяться сила.")]
    public float minDistance = 0.1f;

    private Rigidbody2D parentRb;

    private void Awake()
    {
        parentRb = GetComponentInParent<Rigidbody2D>();
        if (parentRb == null)
            Debug.LogWarning($"{name}: Родитель не имеет Rigidbody2D — отталкивание работать не будет.");
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (parentRb == null)
            return;

        if (((1 << other.gameObject.layer) & pushLayerMask) == 0)
        {
            return;
        }

        // Направление отталкивания — только по X
        float dx = transform.position.x - other.transform.position.x;
        float distance = Mathf.Abs(dx);

        //if (distance < 0.001f)
        //    return;

        // Только если они достаточно близко
        if (distance >= minDistance)
            return;

        float direction = Mathf.Sign(dx);
        float strength = pushForce / distance;

        // Добавляем горизонтальную силу
        Vector2 push = new Vector2(direction * pushForce, 0f);
        
        parentRb.AddForce(push, ForceMode2D.Force);
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.5f, 0f, 0.3f);
        Gizmos.DrawWireSphere(transform.position, minDistance);
    }
#endif
}
