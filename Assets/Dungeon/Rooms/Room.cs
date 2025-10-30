using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Комната, содержащая точки пути и коннекторы для состыковки.
/// </summary>
public enum RoomType { Start, Normal, Lift, Keeper }

public class Room : MonoBehaviour
{
    public RoomType roomType;
    public Transform connectorIn;
    public Transform connectorOut;
    public List<Point> points = new List<Point>();

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        if (connectorIn != null)
            Gizmos.DrawSphere(connectorIn.position, 0.2f);
        if (connectorOut != null)
            Gizmos.DrawSphere(connectorOut.position, 0.2f);
    }
}
