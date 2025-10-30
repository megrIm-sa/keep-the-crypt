using UnityEngine;

public class GroundTrigger : MonoBehaviour
{
    private MovementController heroMover;

    void Awake()
    {
        heroMover = GetComponentInParent<MovementController>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        heroMover?.OnGroundEnter(other);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        heroMover?.OnGroundExit(other);
    }
}
