using UnityEngine;

public class LiftPoint : Point
{
    [Header("Лифт переносит героя на этот этаж (точку)")]
    public Point destinationPoint;

    [Header("Настройки активации")]
    [Tooltip("Если true — лифт работает только при отступлении героя.")]
    public bool onlyOnRetreat = false;

    public override void OnHeroArrived(Hero hero, PathFollower follower)
    {
        // Если лифт должен срабатывать только при отступлении — проверяем состояние
        if (onlyOnRetreat && !follower.IsRetreating)
        {
            base.OnHeroArrived(hero, follower);
            return;
        }

        // Если лифт должен срабатывать только при движении вперёд — наоборот
        if (!onlyOnRetreat && follower.IsRetreating)
        {
            base.OnHeroArrived(hero, follower);
            return;
        }

        // Телепортируем героя на новую точку
        if (destinationPoint != null)
        {
            hero.transform.position = destinationPoint.transform.position;
            follower.SetCurrentPoint(destinationPoint);
            Debug.Log($"Лифт перенёс героя на следующий этаж: {destinationPoint.name}");
        }
        else
        {
            Debug.LogWarning("LiftPoint не имеет назначенной точки назначения!");
            base.OnHeroArrived(hero, follower);
        }
    }
}
