using UnityEngine;
using System.Collections.Generic;

public class DebuffController : MonoBehaviour
{
    private Entity entity;
    private readonly Dictionary<string, Debuff> activeDebuffs = new();

    void Awake()
    {
        entity = GetComponent<Entity>();
    }

    /// <summary>
    /// Применяет дебафф к сущности. Если дебафф уже есть и активен — обновляет его длительность.
    /// Если старый дебафф есть, но уже не активен — удаляет его и применяет новый.
    /// </summary>
    public void ApplyDebuff(Debuff debuff)
    {
        if (debuff == null || entity == null)
            return;

        if (activeDebuffs.TryGetValue(debuff.Name, out Debuff existing))
        {
            // Если существующий дебафф активен — обновляем длительность
            if (existing.IsActive)
            {
                existing.RefreshDuration(debuff.Duration);
                return;
            }
            else
            {
                // Если существующий дебафф уже завершился — корректно убираем его и заменяем
                existing.Stop();
                activeDebuffs.Remove(debuff.Name);
            }
        }

        // Новый дебафф — кладём в словарь и запускаем
        activeDebuffs[debuff.Name] = debuff;
        debuff.Start();
    }

    /// <summary>
    /// Удаляет (принудительно) дебафф с указанным именем.
    /// </summary>
    public void RemoveDebuff(string name)
    {
        if (activeDebuffs.TryGetValue(name, out Debuff debuff))
        {
            debuff.Stop();
            activeDebuffs.Remove(name);
        }
    }

    public bool HasDebuff(string name)
    {
        if (!activeDebuffs.TryGetValue(name, out Debuff d))
            return false;

        // Если есть, но он уже не активен — удаляем и возвращаем false
        if (!d.IsActive)
        {
            activeDebuffs.Remove(name);
            return false;
        }

        return true;
    }

    /// <summary>
    /// Возвращает активный дебафф по имени (или null).
    /// Если в словаре есть запись, но дебафф уже неактивен — очищаем её и возвращаем null.
    /// </summary>
    public Debuff GetDebuff(string name)
    {
        if (activeDebuffs.TryGetValue(name, out Debuff d))
        {
            if (!d.IsActive)
            {
                activeDebuffs.Remove(name);
                return null;
            }
            return d;
        }
        return null;
    }

    void OnDisable()
    {
        // Останавливаем все корутины / эффекты
        foreach (var kv in activeDebuffs)
        {
            try { kv.Value.Stop(); } catch { }
        }
        activeDebuffs.Clear();
    }
}
