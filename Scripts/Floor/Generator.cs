using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Generator : MonoBehaviour
{
    public System.Action OnChargeCallback;
    public event EventHandler<int> OnStartCharged;

    [SerializeField] private Canvas _canvas;
    [SerializeField] private Animator _animator;

    [SerializeField] private Text _costText;

    [SerializeField] private Text _moneyText;
    [SerializeField] private GameObject _moneyGenerator;

    [SerializeField] private Text _soulText;
    [SerializeField] private GameObject _soulGenerator;

    [SerializeField] private SpriteRenderer _minimapGoalIcon;

    [SerializeField] private int _typeGenerator; 

    private bool _isCharging = false;
    private bool _isCharge = false;
    private bool _isCloseToGenerator = false;

    private const string IS_CHARGING = "IsCharging";
    private const string IS_ON = "IsOn";

    private float _chargeTime = 30f;
    private int _chargeCostMoney = 0;
    private int _chargeCostSoul = 0;

    public void Setup(System.Action ChargeCallback, float ChargeTime, int cost)
    {
        _chargeTime = ChargeTime;
        OnChargeCallback = ChargeCallback;

        if (_typeGenerator == 1)
        {
            _chargeCostMoney = (int)(cost / 3f * 2);
            _chargeCostSoul = (int)(cost / 3f * 2);

            _moneyText.text = _chargeCostMoney.ToString();
            _soulText.text = _chargeCostSoul.ToString();
        }
        else if (_typeGenerator == 2)
        {
            _chargeCostMoney = cost;

            _moneyText.text = _chargeCostMoney.ToString();
        }
        else
        {
            _chargeCostSoul = cost;

            _soulText.text = _chargeCostSoul.ToString();
        }

        SetupWorldUI();

        _costText.enabled = false;

        GameInput.Instance.OnPlayerSelect += GameInput_OnPlayerSelect;
    }

    public void IcreaseCost(int cost)
    {
        if (_typeGenerator == 1)
        {
            _chargeCostMoney += cost / 4;
            _chargeCostSoul += cost / 4;

            _moneyText.text = _chargeCostMoney.ToString();
            _soulText.text = _chargeCostSoul.ToString();
        }
        else if (_typeGenerator == 2)
        {
            _chargeCostMoney += cost / 2;

            _moneyText.text = _chargeCostMoney.ToString();
        }
        else
        {
            _chargeCostSoul += cost / 2;

            _soulText.text = _chargeCostSoul.ToString();
        }
    }

    public void DecreaseCost(float value)
    {
        if (_typeGenerator == 1)
        {
            _chargeCostMoney = (int)(_chargeCostMoney * value);
            _chargeCostSoul = (int)(_chargeCostSoul * value);

            _moneyText.text = _chargeCostMoney.ToString();
            _soulText.text = _chargeCostSoul.ToString();
        }
        else if (_typeGenerator == 2)
        {
            _chargeCostMoney = (int)(_chargeCostMoney * value);

            _moneyText.text = _chargeCostMoney.ToString();
        }
        else
        {
            _chargeCostSoul = (int)(_chargeCostSoul * value);

            _soulText.text = _chargeCostSoul.ToString();
        }
    }

    public void IncreaseTime(float time) => _chargeTime += time;

    public void DecreaseTime(float time) => _chargeTime -= time;

    public bool IsCharge() => _isCharge;

    private void SetupWorldUI()
    {
        _canvas.renderMode = RenderMode.WorldSpace;
        _canvas.worldCamera = Camera.main;

        RectTransform canvasRect = _canvas.GetComponent<RectTransform>();
        canvasRect.position = new Vector3(0, 2f, 0) + transform.position;
        canvasRect.localScale = Vector3.one * 0.01f;
    }

    private void GameInput_OnPlayerSelect(object sender, EventArgs e)
    {
        if (_isCloseToGenerator && Player.Instance.PlayerMoney() >= _chargeCostMoney && Player.Instance.PlayerSouls() > _chargeCostSoul && !_isCharging)
        {
            SoundManager.Instance.PlaySFX("GeneratorButton", transform.position);

            StartCharge();

            if (UnityEngine.Random.Range(0.01f, 100f) <= 
                Mathf.Max(5, BossEvents.Instance.GetValueItem(TypeItem.ChanceFreeUse)
                * BossEvents.Instance.GetCountItem(TypeItem.ChanceFreeUse)))
            {
                SoundManager.Instance.PlaySFX("FreeUse", transform.position);
                OnStartCharged?.Invoke(this, 0);
            }
            else
            {
                Player.Instance.DecreasePlayerMoney(_chargeCostMoney);
                Player.Instance.DecreasePlayerSouls(_chargeCostSoul);
                OnStartCharged?.Invoke(this, 1);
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
            
        }
    }

    private void StartCharge()
    {
        if (_soulGenerator != null)
        {
            _soulGenerator.SetActive(false);
        }
        if (_moneyGenerator != null)
        {
            _moneyGenerator.SetActive(false);
        }

        _isCharging = true;
        _animator.SetBool(IS_CHARGING, true);

        _costText.text = "Charging";

        StartCoroutine(ChargedGenerator());
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.transform.TryGetComponent(out Player player))
        {
            _isCloseToGenerator = true;

            if (!_isCharging && !_isCharge)
            {
                if (Player.Instance.PlayerMoney() >= _chargeCostMoney && Player.Instance.PlayerSouls() > _chargeCostSoul)
                {
                    _costText.text = "On (Select E)";
                }
                else
                {
                    _costText.text = "Not enough";
                }

                if (_soulGenerator != null)
                {
                    _soulGenerator.gameObject.SetActive(true);
                }
                if (_moneyGenerator != null)
                {
                    _moneyGenerator.gameObject.SetActive(true);
                }
            }

            _costText.enabled = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.transform.TryGetComponent(out Player player))
        {
            _isCloseToGenerator = false;
            _costText.enabled = false;

            if (_soulGenerator != null)
            {
                _soulGenerator.gameObject.SetActive(false);
            }
            if (_moneyGenerator != null)
            {
                _moneyGenerator.gameObject.SetActive(false);
            }
        }
    }

    private IEnumerator ChargedGenerator()
    {
        yield return new WaitForSeconds(_chargeTime);

        _isCharging = false;
        _isCharge = true;
        _animator.SetBool(IS_ON, true);

        _costText.text = "Charge";
        _minimapGoalIcon.enabled = false;

        OnChargeCallback?.Invoke();
    }
} 

