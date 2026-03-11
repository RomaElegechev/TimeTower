using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(BoxCollider2D))]

public class LevelCrystal : MonoBehaviour
{
    public event EventHandler<int> OnCrystalUsed;

    [SerializeField] private Canvas _canvas;
    [SerializeField] private Text _soulText;

    private int _costLevelCrystal = 100;

    private bool _isClose = false;
    private bool _isAvailable = false;

    private void Start()
    {
        SetupWorldUI();
        _soulText.text = _costLevelCrystal.ToString();

        GameInput.Instance.OnPlayerSelect += GameInput_OnPlayerSelect;
        FloorManager.Instance.IncreaseCrystalCost += FloorManager_IncreaseCrystalCost;
    }

    public void Setup(float cost)
    {
        _costLevelCrystal = (int)cost;
        _soulText.text = _costLevelCrystal.ToString();
    }

    private void FloorManager_IncreaseCrystalCost(object sender, float e)
    {
        _costLevelCrystal = (int)(_costLevelCrystal * e);

        _soulText.text = _costLevelCrystal.ToString();
    }

    private void GameInput_OnPlayerSelect(object sender, System.EventArgs e)
    {
        if (_isClose && !_isAvailable && Player.Instance.PlayerSouls() >= _costLevelCrystal)
        {
            if (UnityEngine.Random.Range(0.01f, 100f) <=
                Mathf.Max(5, BossEvents.Instance.GetValueItem(TypeItem.ChanceFreeUse)
                * BossEvents.Instance.GetCountItem(TypeItem.ChanceFreeUse)))
            {
                SoundManager.Instance.PlaySFX("FreeUse", transform.position);
                OnCrystalUsed?.Invoke(this, 0);
            }
            else
            {
                Player.Instance.DecreasePlayerSouls(_costLevelCrystal);
                OnCrystalUsed?.Invoke(this, 1);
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

            _isAvailable = true;
            Player.Instance.CrystalLevelUp();
            GameInput.Instance.OnPlayerSelect -= GameInput_OnPlayerSelect;
            FloorManager.Instance.IncreaseCrystalCost -= FloorManager_IncreaseCrystalCost;
            Destroy(gameObject);
        }
    }

    private void SetupWorldUI()
    {
        _canvas.renderMode = RenderMode.WorldSpace;
        _canvas.worldCamera = Camera.main;

        RectTransform canvasRect = _canvas.GetComponent<RectTransform>();
        canvasRect.position = new Vector3(-0.2f, 1f, 0) + transform.position;
        canvasRect.localScale = Vector3.one * 0.01f;
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.transform.TryGetComponent(out Player player))
        {
            _isClose = true;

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
}
