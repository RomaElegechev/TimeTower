using System;
using UnityEngine;
using UnityEngine.UI;

public class ItemSelectionUI : MonoBehaviour
{
    public static ItemSelectionUI Instance { get; private set; }

    [SerializeField] private GameObject _selectionPanel;
    [SerializeField] private Image _panelImage;
    [SerializeField] private Transform _itemsContainer;
    [SerializeField] private GameObject _itemButtonPrefab;
    [SerializeField] private ItemSO[] _items;

    private Action<Item> OnItemSelectedCallback;

    private Coroutine _currentAnimationCoroutine;

    private bool _isShowingItem = false;

    private void Awake()
    {
        LeanTween.reset();

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        ClearContainer();

        ClearItemsCount();
    }

    public void ShowItemSelection(Item[] items, Action<Item> OnItemSelected = null)
    {
        _isShowingItem = true;

        OnItemSelectedCallback = OnItemSelected;

        foreach (Transform child in _itemsContainer)
        {
            Destroy(child.gameObject);
        }

        foreach (Item item in items)
        {
            GameObject itemButton = Instantiate(_itemButtonPrefab, _itemsContainer);

            ItemButton itemButtonScript = itemButton.GetComponent<ItemButton>();
            itemButtonScript.Setup(item, OnButtonItemSelected);
            _panelImage.color = itemButtonScript.GetRarityColorBackground(item);
        }

        foreach (Item item in items)
        {
            ApplyItemEffect(item);
            InventoryManager.Instance.AddItem(item);
        }

        PlayRaritySound(items[0]);
        SoundManager.Instance.SetPauseState(true);
        _selectionPanel.SetActive(true);
        Time.timeScale = 0f;

        AnimateButtonAppearance();
    }

    public void ShowItemInfo(Item item)
    {
        _isShowingItem = true;

        foreach (Transform child in _itemsContainer)
        {
            Destroy(child.gameObject);
        }

        GameObject itemButton = Instantiate(_itemButtonPrefab, _itemsContainer);

        ItemButton itemButtonScript = itemButton.GetComponent<ItemButton>();
        itemButtonScript.Setup(item, OnShowedItemInfo);

        SoundManager.Instance.SetPauseState(true);
        _panelImage.color = itemButtonScript.GetRarityColorBackground(item);
        _selectionPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void OnShowedItemInfo(Item selectedItem = null)
    {
        _selectionPanel.SetActive(false);
        _isShowingItem = false;
    }

    public bool IsShowingItem() => _isShowingItem;

    private void ClearItemsCount()
    {
        foreach (var rarityItem in _items)
        {
            foreach (var item in rarityItem.availableItems)
            {
                item.count = 0;
            }
        }
    }

    private void ClearContainer()
    {
        if (_itemsContainer == null) return;

        int childCount = _itemsContainer.childCount;
        if (childCount > 0)
        {
            for (int i = childCount - 1; i >= 0; i--)
            {
                Transform child = _itemsContainer.GetChild(i);
                if (child != null)
                {
                    Destroy(child.gameObject);
                }
            }
        }
    }

    private void AnimateButtonAppearance()
    {
        for (int i = 0; i < _itemsContainer.childCount; i++)
        {
            Transform child = _itemsContainer.GetChild(i);
            child.localScale = Vector3.zero;

            LeanTween.cancel(child.gameObject);

            LeanTween.scale(child.gameObject, Vector3.one, 0.3f)
                .setDelay(i * 0.1f)
                .setEaseOutBack()
                .setIgnoreTimeScale(true);
        }
    }

    private void OnButtonItemSelected(Item selectedItem)
    {
        SoundManager.Instance.PlaySFX("ItemSelect", transform.position);
        SoundManager.Instance.SetPauseState(false);

        _selectionPanel.SetActive(false);
        Time.timeScale = 1f;

        OnItemSelectedCallback?.Invoke(selectedItem);
    }

    private void PlayRaritySound(Item selectedItem)
    {
        if (selectedItem.rarity == ItemRarity.Common)
        {
            SoundManager.Instance.PlaySFX("CommonItem", transform.position);
        }
        else if (selectedItem.rarity == ItemRarity.Rare)
        {
            SoundManager.Instance.PlaySFX("RareItem", transform.position);
        }
        else if (selectedItem.rarity == ItemRarity.Epic)
        {
            SoundManager.Instance.PlaySFX("EpicItem", transform.position);
        }
        else
        {
            SoundManager.Instance.PlaySFX("LegendaryItem", transform.position);
        }
    }

    public void StopAllAnimations()
    {
        if (_currentAnimationCoroutine != null)
        {
            StopCoroutine(_currentAnimationCoroutine);
            _currentAnimationCoroutine = null;
        }

        StopAllCoroutines();
    }

    private void ApplyItemEffect(Item item)
    {
        item.count++;

        switch (item.type)
        {
            case TypeItem.SpikeArmor:
                break;
            case TypeItem.BrakeProjectile:
                break;
            case TypeItem.DoubleDamage:
                break;
            case TypeItem.GreatArmor:
                break;
            case TypeItem.ProjectialeBreakProjectial:
                break;
            case TypeItem.KillToDash:
                break;
            case TypeItem.BreakToProjectiale:
                break;
            case TypeItem.ChanceFreeUse:
                break;
            case TypeItem.Damage:
                Player.Instance.DashDamageUpgrade(BossEvents.Instance.GetValueItem(item.type));
                Sword.Instance.DamageUp(BossEvents.Instance.GetValueItem(item.type));
                Sword.Instance.SwordProjectileDamageUpgrade(BossEvents.Instance.GetValueItem(item.type));
                break;
            case TypeItem.RegenHP:
                Player.Instance.HealthRegenUpUpgrade(BossEvents.Instance.GetValueItem(item.type));
                break;
            case TypeItem.Health:
                Player.Instance.HealthMultiplierItem(BossEvents.Instance.GetValueItem(item.type));
                break;
            case TypeItem.Speed:
                Player.Instance.SpeedMultiplierItem(BossEvents.Instance.GetValueItem(item.type));
                break;
            case TypeItem.Armor:
                break;
            case TypeItem.UseToDamage:
                break;
            case TypeItem.UseToHealth:
                break;
        }
    }

    private void OnDisable()
    {
        StopAllAnimations();
    }

    private void OnDestroy()
    {
        StopAllAnimations();
    }
}
