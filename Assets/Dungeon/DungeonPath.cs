using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class DungeonPath : MonoBehaviour
{
    [Tooltip("Если true — автоматически соберёт дочерние трансформы как waypoints в порядке иерархии")]
    public bool collectChildrenAsWaypoints = true;

    [Tooltip("Список точек пути. Можно заполнить вручную или программно (см. пример PathBuilder).")]
    public List<Point> waypoints = new List<Point>();

    public int Count => waypoints.Count;

    /// <summary>Получить waypoint по индексу. Возвращает null, если индекс некорректен.</summary>
    public Point GetWaypoint(int index)
    {
        if (index < 0 || index >= waypoints.Count) return null;
        return waypoints[index];
    }

    /// <summary>Добавить точку в конец пути (полезно при процедурке).</summary>
    public void AddWaypoint(Point t)
    {
        if (t == null) return;
        waypoints.Add(t);
    }

    /// <summary>Очистить список</summary>
    public void ClearWaypoints()
    {
        waypoints.Clear();
    }

#if UNITY_EDITOR
    // Небольшая помощ-подсветка в редакторе (нужно только в редакторе)
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        for (int i = 0; i < waypoints.Count; i++)
        {
            if (waypoints[i] == null) continue;
            Gizmos.DrawSphere(waypoints[i].transform.position, 0.08f);
            if (i + 1 < waypoints.Count && waypoints[i + 1] != null)
                Gizmos.DrawLine(waypoints[i].transform.position, waypoints[i + 1].transform.position);
        }
    }
#endif
}
