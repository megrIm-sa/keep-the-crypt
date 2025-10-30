using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class AcidPool : MonoBehaviour
{
    [Header("Toxic Effect Settings")]
    public int damagePerTick = 2;
    public float slowMultiplier = 0.7f;
    public float duration = 3f;
    public LayerMask targetLayers;

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryApplyToxic(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        // Пока герой находится в луже — обновляем длительность дебаффа
        TryApplyToxic(other);
    }

    private void TryApplyToxic(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & targetLayers) == 0)
            return;

        Entity entity = other.GetComponent<Entity>();
        if (entity == null) return;

        DebuffController controller = entity.GetComponent<DebuffController>();
        if (controller == null) return;

        // Проверяем, есть ли уже токсичный дебафф
        if (controller.HasDebuff("Toxic"))
        {
            // Просто обновляем длительность существующего дебаффа
            controller.ApplyDebuff(new ToxicDebuff(entity, duration, damagePerTick, slowMultiplier));
        }
        else
        {
            // Накладываем новый дебафф
            var toxic = new ToxicDebuff(entity, duration, damagePerTick, slowMultiplier);
            controller.ApplyDebuff(toxic);
        }
    }
}
