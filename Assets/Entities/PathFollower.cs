using UnityEngine;
using System;
using System.Collections.Generic;

[RequireComponent(typeof(MovementController))]
public class PathFollower : MonoBehaviour
{
    [Header("Path settings")]
    public List<Point> pathPoints;
    public float reachThreshold = 0.1f;

    private int currentPointIndex = 0;
    private bool isRetreating = false;
    public bool IsRetreating => isRetreating;

    public MovementController mover;

    public event Action OnHeroRetreated;
    public event Action OnPathCompleted;

    void Awake()
    {
        mover = GetComponent<MovementController>();
    }

    void FixedUpdate()
    {
        if (pathPoints == null || pathPoints.Count == 0)
            return;

        MoveAlongPath();
    }

    private void MoveAlongPath()
    {
        if (currentPointIndex < 0 || currentPointIndex >= pathPoints.Count)
        {
            mover.StopMovement();
            return;
        }

        Point targetPoint = pathPoints[currentPointIndex];
        Vector2 target = targetPoint.transform.position;
        Vector2 direction = (target - (Vector2)transform.position).normalized;

        mover.DetectAndHandleObstacle(direction);
        mover.Move(direction);

        // Проверка достижения точки
        if (Vector2.Distance(transform.position, target) < reachThreshold)
        {
            // Сообщаем точке, что герой прибыл
            targetPoint.OnHeroArrived(GetComponent<Hero>(), this);

            // Переходим к следующей или предыдущей точке
            currentPointIndex += isRetreating ? -1 : 1;

            // Проверка конца пути
            if (currentPointIndex >= pathPoints.Count)
            {
                mover.StopMovement();
                Debug.Log("Hero reached the end of the dungeon!");
                OnPathCompleted?.Invoke();
            }
            else if (currentPointIndex < 0)
            {
                mover.StopMovement();
                Debug.Log("Hero successfully retreated!");
                OnHeroRetreated?.Invoke();
                isRetreating = false;
            }
        }
    }

    public void StartRetreat()
    {
        if (pathPoints == null || pathPoints.Count == 0)
            return;

        isRetreating = true;
        mover.ResumeMovement();

        // Начинаем отступление с предыдущей точки
        currentPointIndex = Mathf.Clamp(currentPointIndex - 1, 0, pathPoints.Count - 1);
    }

    public void SetCurrentPoint(Point point)
    {
        int index = pathPoints.IndexOf(point);
        if (index >= 0)
        {
            currentPointIndex = index;
        }
    }
}
