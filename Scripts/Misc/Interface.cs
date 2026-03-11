using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;
using System.Collections;

public class Interface : MonoBehaviour
{
    public static Interface Instance { get; private set; }

    [SerializeField] private TMP_Text _goalText;

    [SerializeField] private TMP_Text _healthBar;
    [SerializeField] private Image _healthSlider;

    [SerializeField] private TMP_Text _coins;
    [SerializeField] private TMP_Text _souls;
    [SerializeField] private TMP_Text _brakeKey;
    [SerializeField] private TMP_Text _key;

    [SerializeField] private TMP_Text _swordDamage;
    [SerializeField] private TMP_Text _damageDash;
    [SerializeField] private TMP_Text _damageProjecriale;

    [SerializeField] private Slider _levelBar;
    [SerializeField] private TMP_Text _levelText;

    [SerializeField] private Text _timeGame;
    [SerializeField] private GameObject _pause;
    [SerializeField] private Button _restartButton;

    [SerializeField] private Image _panelDamageSphere;
    [SerializeField] private Image _panelHealthSphere;
    [SerializeField] private Image _panelLuckySphere;

    [SerializeField] private TMP_Text _chargeDash;
    [SerializeField] private Image _dashSlider;
    [SerializeField] private TMP_Text _chargeProjectiale;
    [SerializeField] private Image _projectialeSlider;

    [SerializeField] private GameObject _choisePanel;
    [SerializeField] private GameObject _mainGoalPanel;
    [SerializeField] private GameObject _keyAssignmentPanel;
    [SerializeField] private GameObject _enemiesPanel;
    [SerializeField] private GameObject _eliteEnemiesPanel;
    [SerializeField] private GameObject _chestsPanel;

    private float _beginTime;

    private LTSeq _animationGoalSequence;
    private bool _canAnimationGoal = true;

    private void Awake()
    {
        Instance = this;
        _beginTime = Time.time;

        LeanTween.reset();
        _animationGoalSequence = LeanTween.sequence();
    }

    private void Start()
    {
        Player.Instance.OnPlayerDie += Player_OnPlayerDie;

        GameInput.Instance.OnPlayerGoal += GameInput_OnPlayerGoal;
    }

    private void Update()
    {
        if (Player.Instance.IsAlive())
        {
            UpradeUI();
        }
    }

    public void AnimationGoal(string newGoal = null)
    {
        if (newGoal != null) _goalText.text = newGoal;

        _goalText.gameObject.LeanScale(Vector3.zero, 0f);
        _goalText.gameObject.SetActive(true);
        _canAnimationGoal = false;

        _animationGoalSequence
            .append(LeanTween.scale(_goalText.gameObject, Vector3.one * 1.2f, 0.15f)
                             .setEase(LeanTweenType.easeInSine))
            .append(LeanTween.scale(_goalText.gameObject, Vector3.one, 0.05f)
                             .setEase(LeanTweenType.easeOutSine))
            .append(5f)
            .append(LeanTween.scale(_goalText.gameObject, Vector3.one * 1.2f, 0.05f)
                             .setEase(LeanTweenType.easeInSine))
            .append(LeanTween.scale(_goalText.gameObject, Vector3.zero, 0.1f)
                             .setEase(LeanTweenType.easeInBack))
            .append(LeanTween.delayedCall(0f, () => _goalText.gameObject.SetActive(false)))
            .append(LeanTween.delayedCall(0f, () => _canAnimationGoal = true));
            
    }

    public bool IsPause() => _pause.gameObject.activeSelf;


    public void SetSphereDamage(bool state) =>
        _panelDamageSphere.gameObject.SetActive(state);

    public void SetSphereHealth(bool state) =>
        _panelHealthSphere.gameObject.SetActive(state);

    public void SetSphereLucky(bool state) =>
        _panelLuckySphere.gameObject.SetActive(state);


    public void SetPause()
    {
        if (Player.Instance.IsAlive())
        {
            if (_pause.gameObject.activeSelf)
            {
                _pause.gameObject.SetActive(false);

                if (!InventoryManager.Instance.IsInventoryActive() 
                    && !ItemSelectionUI.Instance.IsShowingItem())
                {
                    SoundManager.Instance.SetPauseState(false);
                    CloseHelper();
                    Time.timeScale = 1.0f;
                }
            }
            else
            {
                _pause.gameObject.SetActive(true);

                if (!InventoryManager.Instance.IsInventoryActive())
                {
                    SoundManager.Instance.SetPauseState(true);
                    Time.timeScale = 0f;
                }
            }
        }
    }

    public void Restart()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void OnChoisePanel()
    {
        _choisePanel.gameObject.SetActive(!_choisePanel.gameObject.activeSelf);
    }
    public void OnMainGoalPanel()
    {
        _mainGoalPanel.gameObject.SetActive(!_mainGoalPanel.gameObject.activeSelf);
    }
    public void OnKeyAssignment()
    {
        _keyAssignmentPanel.gameObject.SetActive(!_keyAssignmentPanel.gameObject.activeSelf);
    }
    public void OnEnemiesPanel()
    {
        _enemiesPanel.gameObject.SetActive(!_enemiesPanel.gameObject.activeSelf);
    }
    public void OnEliteEnemiesPanel()
    {
        _eliteEnemiesPanel.gameObject.SetActive(!_eliteEnemiesPanel.gameObject.activeSelf);
    }
    public void OnChestsPanel()
    {
        _chestsPanel.gameObject.SetActive(!_chestsPanel.gameObject.activeSelf);
    }

    private void GameInput_OnPlayerGoal(object sender, System.EventArgs e)
    {
        if (_canAnimationGoal)
        {
            _animationGoalSequence.reset();
            _animationGoalSequence = LeanTween.sequence();
            LeanTween.cancel(_goalText.gameObject);

            if (FloorManager.Instance.NumberOffGenerator() > 0)
                _goalText.text = $"Найди и включи генераторы: осталось ({FloorManager.Instance.NumberOffGenerator()})";
            else if (FloorManager.Instance.NumberOffGenerator() == 0 && !FloorManager.Instance.FloorCompleted())
                _goalText.text = "Убей босса";
            else
                _goalText.text = "Используй лифт";

             AnimationGoal();
        }
    }

    private void CloseHelper()
    {
        _choisePanel.gameObject.SetActive(false);
        _mainGoalPanel.gameObject.SetActive(false);
        _keyAssignmentPanel.gameObject.SetActive(false);
        _enemiesPanel.gameObject.SetActive(false);
        _eliteEnemiesPanel.gameObject.SetActive(false);
        _chestsPanel.gameObject.SetActive(false);
    }

    private void UpradeUI()
    {
        if (Player.Instance.IsAlive())
        {
            _healthBar.text = Mathf.Min((Mathf.Round(Player.Instance.PlayerCurrentHealth() * 100f) / 100f), Player.Instance.PlayerMaxHealth()).ToString()
                + "/" + Player.Instance.PlayerMaxHealth().ToString();
            _healthSlider.fillAmount = Player.Instance.PlayerCurrentHealth() / Player.Instance.PlayerMaxHealth();
        }
        else
        {
            _healthBar.text = "0";
            _healthSlider.fillAmount = 0;
        }

        _coins.text = Player.Instance.PlayerMoney().ToString();
        _souls.text = Player.Instance.PlayerSouls().ToString();
        _brakeKey.text = Player.Instance.PlayerBrakeKey().ToString();
        _key.text = Player.Instance.PlayerKey().ToString();
        _levelText.text = "Level: " + Player.Instance.PlayerLevel().ToString();
        _levelBar.value = Player.Instance.PlayerXpForNextLevel();
        _swordDamage.text = (Mathf.Round(Sword.Instance.AttackDamage() * 100f) / 100f).ToString();
        _damageDash.text = (Mathf.Round(Player.Instance.PlayerDashDamage() * 100f) / 100f).ToString();
        _chargeDash.text = Player.Instance.PlayerDashCharge().ToString();
        _damageProjecriale.text = (Mathf.Round(Sword.Instance.ProjectialeDamage() * 100f) / 100f).ToString();
        _chargeProjectiale.text = Sword.Instance.ChargeProjectial().ToString();

        float currentGameTime = Time.time - _beginTime;
        int minutes = (int)(currentGameTime / 60);
        int seconds = (int)(currentGameTime % 60);
        _timeGame.text = minutes.ToString("00") + ":" + seconds.ToString("00");

        if (FloorManager.Instance.IsToLate())
        {
            _timeGame.color = Color.white;
        }
        else if (FloorManager.Instance.IsLate())
        {
            _timeGame.color = Color.red;
        }
        else if (FloorManager.Instance.IsCloseToLate())
        {
            _timeGame.color = Color.yellow;
        }
        else
        {
            _timeGame.color = Color.black;
        }

        _dashSlider.fillAmount = Player.Instance.TimeToChargeDash();
        if (Player.Instance.PlayerDashCharge() <= 0)
        {
            _chargeDash.color = Color.black;
        }
        else
        {
            _chargeDash.color = new Color(255, 255, 0);
        }

        _projectialeSlider.fillAmount = Sword.Instance.TimeToChargeProjectiale();
        if (Sword.Instance.ChargeProjectial() <= 0)
        {
            _chargeProjectiale.color = Color.black;
        }
        else
        {
            _chargeProjectiale.color = new Color(255, 0, 0);
        }
    }

    private void Player_OnPlayerDie(object sender, System.EventArgs e)
    {
        _healthBar.text = "0";
        _restartButton.gameObject.SetActive(true);
    }
}
