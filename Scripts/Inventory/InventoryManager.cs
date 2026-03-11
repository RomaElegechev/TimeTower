using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable]
public class InventoryItem
{
    public Item item;
    public int count;

    public InventoryItem(Item item, int count)
    {
        this.item = item;
        this.count = count;
    }
}

public class InventoryManager: MonoBehaviour
{
    public static InventoryManager Instance {  get; private set; }

    [SerializeField] private Transform _inventoryPanel;
    [SerializeField] private GameObject _inventoryItemPrefab;
    [SerializeField] private GameObject _inventoryUI;

    private List<InventoryItem> _items = new List<InventoryItem>();

    private Dictionary<TypeItem, InventoryItem> _itemDictionary = new Dictionary<TypeItem, InventoryItem>();

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        GameInput.Instance.OnPlayerInventory += GameInput_OnPlayerInventory;
    }

    public bool IsInventoryActive() => _inventoryUI.activeSelf;

    public void AddItem(Item item)
    {
        if (_itemDictionary.TryGetValue(item.type, out InventoryItem existingItem))
        {
            existingItem.count++;
        }
        else
        {
            InventoryItem newInventoryItem = new InventoryItem(item, 1);
            _items.Add(newInventoryItem);
            _itemDictionary.Add(item.type, newInventoryItem);
        }
        UpdateInventoryUI();
    }

    public void RemoveItem(TypeItem typeItem)
    {
        if (_itemDictionary.TryGetValue(typeItem, out InventoryItem item))
        {
            item.count--;

            if (item.count <= 0)
            {
                _items.Remove(item);
                _itemDictionary.Remove(typeItem);
            }

            UpdateInventoryUI();
        }
    }

    public int GetItemCount(TypeItem typeItem)
    {
        if (_itemDictionary.TryGetValue(typeItem, out InventoryItem item))
        {
            return item.count;
        }

        return 0;
    }

    private void UpdateInventoryUI()
    {
        foreach (Transform chind in _inventoryPanel)
        {
            Destroy(chind.gameObject);
        }

        foreach (InventoryItem inventoryItem in _items)
        {
            GameObject itemUI = Instantiate(_inventoryItemPrefab, _inventoryPanel);
            InventoryItemUI inventoryItemUI = itemUI.GetComponent<InventoryItemUI>();

            inventoryItemUI.Setup(inventoryItem);
        }
    }

    private void ToggleInventory()
    {
        _inventoryUI.SetActive(!_inventoryUI.activeSelf);
        ItemSelectionUI.Instance.OnShowedItemInfo();

        if (_inventoryUI.activeSelf)
        {
            UpdateInventoryUI();

            if (!Interface.Instance.IsPause())
            {
                Time.timeScale = 0f;
                SoundManager.Instance.SetPauseState(true);
            }
        }
        else
        {
            if (!Interface.Instance.IsPause())
            {
                Time.timeScale = 1f;
                SoundManager.Instance.SetPauseState(false);
            }
        }
    }

    private void GameInput_OnPlayerInventory(object sender, EventArgs e)
    {
        ToggleInventory();
    }
}
