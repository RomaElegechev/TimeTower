using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryItemUI : MonoBehaviour
{
    [SerializeField] private Color _commonColor = Color.white;
    [SerializeField] private Color _rareColor = Color.blue;
    [SerializeField] private Color _epicColor = Color.red;
    [SerializeField] private Color _legendaryColor = Color.yellow;

    [SerializeField] private Color _commonText = Color.black;
    [SerializeField] private Color _rareText = Color.yellow;
    [SerializeField] private Color _epicText = Color.yellow;
    [SerializeField] private Color _legendaryText = Color.black;

    [SerializeField] private Image _itemIcon;
    [SerializeField] private TMP_Text _itemCountText;
    [SerializeField] private Image _rarityBackground;

    private InventoryItem _inventoryItem;

    public void Setup(InventoryItem inventoryItem)
    {
        _inventoryItem = inventoryItem;

        _itemIcon.sprite = inventoryItem.item.sprite;
        _itemCountText.text = $"x{inventoryItem.count}";

        SetupRarityColor(inventoryItem.item.rarity);
    }

    public void ShowItemInfo()
    {
        ItemSelectionUI.Instance.ShowItemInfo(_inventoryItem.item);
    }

    private void SetupRarityColor(ItemRarity itemRarity)
    {
        switch (itemRarity)
        {
            case ItemRarity.Common:
                _rarityBackground.color = _commonColor;
                break;
            case ItemRarity.Rare:
                _rarityBackground.color = _rareColor;
                break;
            case ItemRarity.Epic:
                _rarityBackground.color = _epicColor;
                break;
            case ItemRarity.Legendary:
                _rarityBackground.color = _legendaryColor;
                break;
        }
    }
}
