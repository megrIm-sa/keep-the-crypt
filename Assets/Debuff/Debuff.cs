using UnityEngine;
using System.Collections;

public abstract class Debuff
{
    public string Name { get; private set; }           // Имя дебаффа (например, "Toxic", "Burning", "Freeze")
    public float Duration { get; private set; }        // Исходная длительность дебаффа
    public float TickInterval { get; private set; }    // Интервал между тиками

    protected Entity target;
    protected MovementController movement;

    private Coroutine routine;
    private float remainingTime;
    private bool isActive;
    public bool IsActive => isActive;
    protected Debuff(Entity target, string name, float duration, float tickInterval = 1f)
    {
        this.target = target;
        this.movement = target.GetComponent<MovementController>();
        this.Name = name;
        this.Duration = duration;
        this.TickInterval = tickInterval;
        this.remainingTime = duration;
    }

    public void Start()
    {
        if (target == null || isActive) return;

        isActive = true;
        routine = target.StartCoroutine(Execute());
    }

    public void Stop()
    {
        if (!isActive) return;

        isActive = false;

        if (target != null && routine != null)
            target.StopCoroutine(routine);

        OnEnd();
    }

    private IEnumerator Execute()
    {
        OnStart();

        while (remainingTime > 0f)
        {
            OnTick();
            yield return new WaitForSeconds(TickInterval);
            remainingTime -= TickInterval;
        }

        Stop();
    }

    /// <summary>
    /// Обновляет длительность дебаффа, если он уже активен.
    /// </summary>
    public virtual void RefreshDuration(float newDuration)
    {
        // Перезаписываем таймер, чтобы дебафф не спадал, пока цель находится в источнике
        remainingTime = Mathf.Max(remainingTime, newDuration);
    }

    protected virtual void OnStart() { }
    protected virtual void OnTick() { }
    protected virtual void OnEnd() { }
}
