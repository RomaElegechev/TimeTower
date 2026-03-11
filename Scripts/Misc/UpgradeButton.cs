using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UpgradeButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, 
    IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private Text _titleText;
    [SerializeField] private Text _levelText;
    [SerializeField] private Text _descriptionText;
    [SerializeField] private Image _iconImage;
    [SerializeField] private Button _button;
    [SerializeField] private Slider _slider;

    [SerializeField] private float _hoverScale = 1.1f;
    [SerializeField] private float _holdTime = 0.1f;
    [SerializeField] private float _hoverSpeed = 0.05f;

    private RectTransform _rectTransform;
    private Vector3 _scale;
    private Vector3 _targetScale;

    private UpgradeSO _currentUpgrade;
    private Action<UpgradeSO> _onUpgaradeSelected;

    private bool _isHovering = false;
    private bool _isPressing = false;
    private float _holdTimer = 0f;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _scale = _rectTransform.localScale;
        _targetScale = _scale;
    }

    private void Update()
    {
        if (_rectTransform.localScale != _targetScale)
        {
            _rectTransform.localScale = Vector3.Lerp(_rectTransform.localScale, _targetScale, _hoverSpeed);
        }

        if (_isHovering && _isPressing)
        {
            _holdTimer += Time.unscaledDeltaTime;

            if (_holdTimer >= _holdTime)
            {
                CompleteHold();
            }
        }
        else 
        {
            _holdTimer = 0f;
        }

        _slider.value = _holdTimer / _holdTime;
    }

    public void Setup(UpgradeSO upgrade, Action<UpgradeSO> onSelectedCallback)
    {
        _currentUpgrade = upgrade;
        _onUpgaradeSelected = onSelectedCallback;
        _titleText.text = upgrade.upgradeName;
        _iconImage.sprite = upgrade.icon;
        _levelText.text = "Level: " + upgrade.level.ToString();
        _descriptionText.text = upgrade.description.ToString();

        gameObject.SetActive(true);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        _isPressing = true;
        _targetScale = _scale * 0.95f;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _isPressing = false;
        _rectTransform.localScale = _scale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _isHovering = true;

        if (!_isPressing)
        {
            _targetScale = _scale * _hoverScale;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _isHovering = false;

        if (!_isPressing)
        {
            _targetScale = _scale;
        }
    }

    private void CompleteHold()
    {
        _isPressing = false;

        LeanTween.scale(gameObject, _scale * 1.2f, 0.1f)
            .setOnComplete(() => { 
                LeanTween.scale(gameObject, _scale * _hoverScale, 0.1f); 
            });

        _onUpgaradeSelected(_currentUpgrade);
    }
}
