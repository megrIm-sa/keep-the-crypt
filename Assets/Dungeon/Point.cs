using UnityEngine;

/// <summary>
/// Базовая точка пути. 
/// Может быть расширена для создания особых точек (например, лифтов или триггеров событий).
/// </summary>
public class Point : MonoBehaviour
{
    /// <summary>
    /// Вызывается, когда герой достигает этой точки.
    /// </summary>
    public virtual void OnHeroArrived(Hero hero, PathFollower follower)
    {
        // По умолчанию — ничего не делаем.
        // PathFollower сам переключает индексы и управляет движением.
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(transform.position, 0.1f);
    }
#endif
}
