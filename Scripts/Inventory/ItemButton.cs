using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class RareColors
{
    public ItemRarity rarity;
    public Color colorBackground;
    public Color colorText;
}

public class ItemButton : MonoBehaviour
{
    [SerializeField] private Image _itemIcon;
    [SerializeField] private Button _button;
    [SerializeField] private TMP_Text _itemNameText;
    [SerializeField] private TMP_Text _itemDescriptionText;
    [SerializeField] private Image _rarityBackground;    

    public RareColors[] _rareColors;

    private Item _currentItem;
    private Action<Item> onItemSelected;

    public void Setup(Item item, Action<Item> OnSelect = null)
    {
        _currentItem = item;
        onItemSelected = OnSelect;

        _itemIcon.sprite = item.sprite;
        
        _itemNameText.text = item.name;
        _itemNameText.color = GetRarityColorText(item);
        
        _itemDescriptionText.text = item.description;
        _itemDescriptionText.color = GetRarityColorText(item);

        _button.onClick.RemoveAllListeners();
        _button.onClick.AddListener(OnButtonClick);
    }

    public Color GetRarityColorBackground(Item item)
    {
        foreach (var rare in _rareColors)
        {
            if (rare.rarity == item.rarity)
            {
                return rare.colorBackground;
            }
        }

        return Color.white;
    }

    public Color GetRarityColorText(Item item)
    {
        foreach (var rare in _rareColors)
        {
            if (rare.rarity == item.rarity)
            {
                return rare.colorText;
            }
        }

        return Color.white;
    }

    private void OnButtonClick()
    {
        onItemSelected?.Invoke(_currentItem);
    }
}
