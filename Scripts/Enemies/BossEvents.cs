using System;
using UnityEngine;

public class BossEvents : MonoBehaviour
{
    public static BossEvents Instance { get; private set; }

    public event EventHandler OnBossHealing;
    public event EventHandler OnBossRecovery;
    public event EventHandler OnBossDie;

    [SerializeField] private ItemSO[] _items;

    private void Awake()
    {
        Instance = this;
    }

    public int GetCountItem(TypeItem type)
    {
        foreach (var rare in _items)
        {
            foreach (var item in rare.availableItems)
            {
                if (item.type == type)
                {
                    return item.count;
                }
            }
        }

        return 0;
    }

    public float GetValueItem(TypeItem type)
    {
        foreach (var rare in _items)
        {
            foreach (var item in rare.availableItems)
            {
                if (item.type == type)
                {
                    return item.value;
                }
            }
        }

        return 0;
    }

    public void TriggerBossHealing()
    {
        OnBossHealing?.Invoke(this, EventArgs.Empty);
    }

    public void TriggerBossRecovery()
    {
        OnBossRecovery?.Invoke(this, EventArgs.Empty);
    }

    public void TriggerBossDie()
    {
        OnBossDie?.Invoke(this, EventArgs.Empty);
    }
}
