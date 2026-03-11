using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class KeyGenerator : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [SerializeField] private Canvas _canvas;

    [SerializeField] private GameObject _keyGeneratorCostText;
    [SerializeField] private Text _keyGeneratorText;

    [SerializeField] private Text _costText;

    [SerializeField] private Text _keyCostText;
    [SerializeField] private GameObject _keyCost;

    [SerializeField] private float _increaseChanceToBrake = 2f;
    [SerializeField] private float _increseCostMultiplier = 1.5f;
    [SerializeField] private float _timeChargeGenerator = 8f;

    private const string ON = "On";
    private const string BRAKE = "Brake";
    private const string MULTI = "Multi";

    private int _costGenerator = 100;
    private int _keyCostGenerator = 1;

    private float _chanceToBrake;

    private bool _isClose = false;
    private bool _isBrake = false;
    private bool _isCharge = false;

    private void Start()
    {
        SetupWorldUI();

        _chanceToBrake = _increaseChanceToBrake;

        GameInput.Instance.OnPlayerSelect += GameInput_OnPlayerSelect;
    }

    public void Setup(int cost, int keyCost)
    {
        _costGenerator = cost;
        _keyCostGenerator = keyCost;

        _costText.text = _costGenerator.ToString();
        _keyCostText.text = _keyCostGenerator.ToString();
    }

    private void GameInput_OnPlayerSelect(object sender, System.EventArgs e)
    {
        if (_isClose && Player.Instance.PlayerMoney() >= _costGenerator
            && Player.Instance.PlayerBrakeKey() >= _keyCostGenerator && !_isBrake && !_isCharge)
        {
            if (UnityEngine.Random.Range(0.01f, 100f) <=
                Mathf.Max(5, BossEvents.Instance.GetValueItem(TypeItem.ChanceFreeUse)
                * BossEvents.Instance.GetCountItem(TypeItem.ChanceFreeUse)))
            {
                SoundManager.Instance.PlaySFX("FreeUse", transform.position);
            }
            else
            {
                Player.Instance.DecreasePlayerMoney(_costGenerator);
                Player.Instance.DecreasePlayerBrakeKey(_keyCostGenerator);

                _costGenerator = (int)(_costGenerator * _increseCostMultiplier);
                _costText.text = _costGenerator.ToString();
                _keyCostText.text = _keyCostGenerator.ToString();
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

            SoundManager.Instance.PlaySFX("GeneratorButton", transform.position);
            StartCoroutine(GeneratorCharging());
        }
    }

    private IEnumerator GeneratorCharging()
    {
        _isCharge = true;

        _keyGeneratorText.text = "Charging";
        _keyGeneratorCostText.gameObject.SetActive(false);

        _animator.SetTrigger(ON);
        _animator.SetFloat(MULTI, 8f / _timeChargeGenerator);

        yield return new WaitForSeconds(_timeChargeGenerator);
        FloorManager.Instance.SpawnKey(new Vector3(transform.position.x, transform.position.y - 0.5f, 0));

        if (UnityEngine.Random.Range(0.01f, 100f) <= _chanceToBrake)
        {
            _animator.SetBool(BRAKE, true);
            _isBrake = true;

            _keyGeneratorText.text = "Brake";

            SoundManager.Instance.PlaySFX("GeneratorBrake", transform.position);
        }
        else
        {
            _chanceToBrake += _increaseChanceToBrake;
        }
        _isCharge = false;
    }

    private void SetupWorldUI()
    {
        _canvas.renderMode = RenderMode.WorldSpace;
        _canvas.worldCamera = Camera.main;

        RectTransform canvasRect = _canvas.GetComponent<RectTransform>();
        canvasRect.position = new Vector3(0.1f, 4f, 0) + transform.position;
        canvasRect.localScale = Vector3.one * 0.01f;
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.transform.TryGetComponent(out Player player))
        {
            _isClose = true;
            _keyGeneratorText.gameObject.SetActive(true);

            if (!_isCharge && !_isBrake)
            {
                if (Player.Instance.PlayerMoney() >= _costGenerator
                    && Player.Instance.PlayerBrakeKey() >= _keyCostGenerator)
                {
                    _keyGeneratorText.text = "On (Select E)";
                }
                else
                {
                    _keyGeneratorText.text = "Not enough";
                }

                _keyGeneratorCostText.gameObject.SetActive(true);
                _keyCost.gameObject.SetActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.transform.TryGetComponent(out Player player))
        {
            _isClose = false;
            _keyGeneratorText.gameObject.SetActive(false);
            _keyGeneratorCostText.gameObject.SetActive(false);
            _keyCost.gameObject.SetActive(false);
        }
    }
}
