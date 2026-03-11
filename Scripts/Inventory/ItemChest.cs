using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System;

[Serializable]
public class ItemRares
{
    public ItemRarity itemRarity;
    public float weight;
    public ItemSO items;
}

public class ItemChest : MonoBehaviour
{
    public event EventHandler<int> OnChestUsed;

    [SerializeField] private Canvas _canvas;

    [SerializeField] private Text _openCostText;
    [SerializeField] private Text _keyCostText;
    [SerializeField] private Text _costText;

    [SerializeField] private int _itemsToShow = 1;

    public ItemRares[] _itemRares;

    private int _openCost = 100;
    private int _keyCost = 1;

    private bool _isOpened = false;
    private bool _isClose = false;

    private void Start()
    {
        GameInput.Instance.OnPlayerSelect += GameInput_OnPlayerSelect;

        SetupWorldUI();
    }

    public void Setup(int cost, int keyCost)
    {
        _openCost = cost;
        _keyCost = keyCost;

        _openCostText.text = _openCost.ToString();
        _keyCostText.text = _keyCost.ToString();

        FloorManager.Instance.IncreaseItemChestCost += FloorManager_IncreaseItemChestCost;
    }

    private void FloorManager_IncreaseItemChestCost(object sender, float e)
    {
        _openCost = (int)(_openCost * e);

        _openCostText.text = _openCost.ToString();
        _keyCostText.text = _keyCost.ToString();
    }

    private void SetupWorldUI()
    {
        _canvas.renderMode = RenderMode.WorldSpace;
        _canvas.worldCamera = Camera.main;

        RectTransform canvasRect = _canvas.GetComponent<RectTransform>();
        canvasRect.position = new Vector3(0, 2f, 0) + transform.position;
        canvasRect.localScale = Vector3.one * 0.01f;
    }

    private void GameInput_OnPlayerSelect(object sender, System.EventArgs e)
    {
        if (_isClose && Player.Instance.PlayerMoney() >= _openCost && Player.Instance.PlayerKey() > 0 && !_isOpened)
        {
            if (UnityEngine.Random.Range(0.01f, 100f) <=
                Mathf.Max(5, BossEvents.Instance.GetValueItem(TypeItem.ChanceFreeUse)
                * BossEvents.Instance.GetCountItem(TypeItem.ChanceFreeUse)))
            {
                SoundManager.Instance.PlaySFX("FreeUse", transform.position);
                OnChestUsed?.Invoke(this, 0);
            }
            else
            {
                Player.Instance.DecreasePlayerMoney(_openCost);
                Player.Instance.DecreasePlayerKey(_keyCost);
                OnChestUsed?.Invoke(this, 1);
            }

            Player.Instance.DamageMultiplierItem(
                BossEvents.Instance.GetValueItem(TypeItem.UseToDamage)
                * BossEvents.Instance.GetCountItem(TypeItem.UseToDamage));

            Sword.Instance.DamageMultiplierItem(
                BossEvents.Instance.GetValueItem(TypeItem.UseToDamage)
                * BossEvents.Instance.GetCountItem(TypeItem.UseToDamage));

            Player.Instance.HealthMultiplierItem(
                BossEvents.Instance.GetValueItem(TypeItem.UseToHealth)
                * BossEvents.Instance.GetCountItem(TypeItem.UseToHealth));

            OpenChest();
        }
    }

    private void OpenChest()
    {
        _isOpened = true;

        _canvas.gameObject.SetActive(false);
        Item[] randomItems = GetRandomItems(_itemsToShow);

        ItemSelectionUI.Instance.ShowItemSelection(randomItems);

        Destroy(gameObject);
    }

    private Item[] GetRandomItems(int count)
    {
        List<Item> selectedItems = new List<Item>();

        for (int i = 0; i < count; i++)
        {
            ItemSO randomRare = GetRareItems();

            Item availableItem = GetItemFromAvailable(randomRare);

            selectedItems.Add(availableItem);
        }

        return selectedItems.ToArray();
    }

    private ItemSO GetRareItems()
    {
        float totalWeigth = 0;

        foreach (var rare in _itemRares)
        {
            totalWeigth += rare.weight;
        }

        float randomWeight = UnityEngine.Random.Range(0f, totalWeigth);
        float currentWeight = 0f;

        foreach (var rare in _itemRares)
        {
            currentWeight += rare.weight;
            if (randomWeight <= currentWeight)
            {
                return rare.items;
            }
        }

        return _itemRares[0].items;
    }

    private Item GetItemFromAvailable(ItemSO items)
    {
        List<Item> availableItems = new List<Item>();

        foreach (var item in items.availableItems)
        {
            if (item.count < item.maxCount || item.maxCount == 0)
            {
                availableItems.Add(item);
            }
        }

        return availableItems[UnityEngine.Random.Range(0, availableItems.Count)];
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.transform.TryGetComponent(out Player player) && !_isOpened)
        {
            _isClose = true;

            if (Player.Instance.PlayerKey() >= _keyCost && Player.Instance.PlayerMoney() >= _openCost)
            {
                _costText.text = "Open (Select E)";
            }
            else
            {
                _costText.text = "Not enough";
            }

            _canvas.gameObject.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.transform.TryGetComponent(out Player player))
        {
            _isClose = false;
            _canvas.gameObject.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        GameInput.Instance.OnPlayerSelect -= GameInput_OnPlayerSelect;
        FloorManager.Instance.IncreaseItemChestCost -= FloorManager_IncreaseItemChestCost;
    }
}
