using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]

public class Player : MonoBehaviour
{
    public static Player Instance { get; private set; }

    public event EventHandler OnPlayerDie;
    public event EventHandler OnPlayetTakeHit;
    public event EventHandler OnPlayerLevelUp;

    [SerializeField] private TrailRenderer _trailRender;

    [SerializeField] private ItemSO[] _items;

    [SerializeField] private float _movingSpeed = 10f;

    [SerializeField] private int _baseXpForNextLevel = 20;

    [SerializeField] private float _maxHealth = 20f;
    [SerializeField] private float _regenHp = 0.1f;
    [SerializeField] private float _recoveryTime = 0.5f;
    [SerializeField] private int _dodgeChance = 1;

    [SerializeField] private float _dashMultiplier = 2f;
    [SerializeField] private float _dashTime = 0.2f;
    [SerializeField] private float _dashCooldown = 1.5f;
    [SerializeField] private float _dashDamage = 2;
    [SerializeField] private int _maxDashCharge = 1;

    [SerializeField] private bool _vampirizm = false;
    [SerializeField] private int _vampirizmCooldown = 5;
    [SerializeField] private float _vampirizmHeal = 0.005f;

    [SerializeField] private float _sphereDamageMultiplier = 1.5f;
    [SerializeField] private float _sphereHealthMultiplier = 2f;
    [SerializeField] private float _sphereLuckyMultiplier = 2f;
     
    [SerializeField] private float _money = 0;

    [SerializeField] private float _souls = 0;

    [SerializeField] private int _brakeKey = 0;
    [SerializeField] private int _key = 0;

    private Rigidbody2D _rb;
    private Vector2 _inputVector;

    private float _minSpeed = 0.1f;
    private float _usualSpeed;
    private float _multiplierSpeed = 1f;

    private float _playerXP = 0;
    private int _playerLevel = 1;
    private int _xpForLevelUp;

    private float _currentHealth;
    private float _HealthMultiplier = 1f;

    private float _currentVampirizmCooldown;

    private float _timeStopDamageSphere;
    private float _timeStopHealthSphere;
    private float _timeStopLuckySphere;
    private float _currentMultiplierDamageSphere = 1f;
    private float _currentMultiplierHealthSphere = 1f;
    private float _currentMultiplierLuckySphere = 1f;
    private bool _isStopDamageSphere = true;
    private bool _isStopHealthSphere = true;
    private bool _isStopLuckySphere = true;

    private int _currentDashCharge;
    private float _DashDamageMultiplier = 1f;

    private bool _isRunning = false;
    private bool _canTakeDamage = true;
    private bool _isPlayerlive = true;
    private bool _isPlayerDash = false;
    private bool _isPlayerAttack = false;
    private bool _isRecoveryChargeDash = false;

    private float _timeRestoreDashCharge;

    private void Awake()
    {
        Instance = this;

        _rb = GetComponent<Rigidbody2D>();

        _currentHealth = _maxHealth;
        _currentDashCharge = _maxDashCharge;
        _currentVampirizmCooldown = _vampirizmCooldown;
        _usualSpeed = _movingSpeed;
        _xpForLevelUp = _baseXpForNextLevel;
    }

    private void Start()
    {
        GameInput.Instance.OnPlayerAttack += GameInput_OnPlayerAttack;
        GameInput.Instance.OnPlayerDash += GameInput_OnPlayerDash;
        GameInput.Instance.OnPlayerAltAttack += GameInput_OnPlayerAltAttack;

        StartCoroutine(RegenHp());
    }

    private void Update()
    {
        _inputVector = GameInput.Instance.GetMovementVector();

        if (_currentDashCharge < _maxDashCharge && Time.time > _timeRestoreDashCharge)
        {
            _currentDashCharge++;
            _timeRestoreDashCharge = Time.time + _dashCooldown;
        }

        UpdateSpheres();
    }

    private void FixedUpdate()
    {
        PlayerMovement();
    }

    public void TakeDamage(Transform damageSource, float damage, EnemyEntity enemy = null)
    {
        if (_canTakeDamage && _isPlayerlive && !_isPlayerDash && UnityEngine.Random.Range(0, 100) > _dodgeChance && FloorManager.Instance.CanTakeDamage())
        {
            OnPlayetTakeHit?.Invoke(this, EventArgs.Empty);

            _canTakeDamage = false;

            if (UnityEngine.Random.Range(0.01f, 100f) <=
                BossEvents.Instance.GetValueItem(TypeItem.GreatArmor) * BossEvents.Instance.GetCountItem(TypeItem.GreatArmor))
            {
                _currentHealth = Mathf.Max(0, _currentHealth - damage / 2
                    / (BossEvents.Instance.GetValueItem(TypeItem.Armor)
                    * BossEvents.Instance.GetCountItem(TypeItem.Armor) + 1)
                    / _currentMultiplierHealthSphere);


                SoundManager.Instance.PlaySFX("GreatArmor", transform.position);
            }
            else
            {
                _currentHealth = Mathf.Max(0, _currentHealth - damage 
                    / (BossEvents.Instance.GetValueItem(TypeItem.Armor) 
                    * BossEvents.Instance.GetCountItem(TypeItem.Armor) + 1)
                    / _currentMultiplierHealthSphere);

                SoundManager.Instance.PlaySFX("TakeHit", transform.position);
            }

            if (UnityEngine.Random.Range(0.01f, 100f) <=
                BossEvents.Instance.GetValueItem(TypeItem.SpikeArmor) * BossEvents.Instance.GetCountItem(TypeItem.SpikeArmor)
                && enemy != null)
            {
                enemy.TakeDamage(damage / 2);
                SoundManager.Instance.PlaySFX("SpikeArmor", transform.position);
            }

            DetectDeath();
            StartCoroutine(DamageRecoveryTimer());
        }
    }

    public void XPfromEnemy(float EnemyXP)
    {
        if (_vampirizm)
        {
            Vampirizm();
        }
        _playerXP += EnemyXP;
        CheckLevelUp();
    }

    public void CheckLevelUp()
    {
        if (_playerXP >= _xpForLevelUp)
        {
            _playerXP -= _xpForLevelUp;
            _playerLevel++;
            _xpForLevelUp = _baseXpForNextLevel * 3 * (_playerLevel - 1);
            SoundManager.Instance.PlaySFX("LevelUp", transform.position);
            OnPlayerLevelUp?.Invoke(this, EventArgs.Empty);
        }
    }

    public void CrystalLevelUp()
    {
        _playerXP += _xpForLevelUp;
        CheckLevelUp();
    }

    public void ResetSpheres()
    {
        _timeStopDamageSphere = 0;
        _timeStopHealthSphere = 0;
        _timeStopLuckySphere = 0;
    }

    public void SphereDamage(float timeSphere)
    {
        if (_timeStopDamageSphere != 0)
        {
            _timeStopDamageSphere += timeSphere;
        }
        else
        {
            _timeStopDamageSphere = Time.time + timeSphere;
        }
    }

    public void SphereHealth(float timeSphere)
    {
        if (_timeStopHealthSphere != 0)
        {
            _timeStopHealthSphere += timeSphere;
        }
        else
        {
            _timeStopHealthSphere = Time.time + timeSphere;
        }
    }

    public void SphereLucky(float timeSphere)
    {
        if (_timeStopLuckySphere  != 0)
        {
            _timeStopLuckySphere += timeSphere;
        }
        else
        {
            _timeStopLuckySphere = Time.time + timeSphere;
        }
    }

    public void HealthUpUpgrade(float value)
    {
        _maxHealth += value * _HealthMultiplier;
        _currentHealth = Mathf.Max(_maxHealth, _currentHealth + value * 2);
    }

    public void HealthRegenUpUpgrade(float value) => _regenHp += value;

    public void MoveSpeedUpUpgrade(float value) => _movingSpeed += value * _multiplierSpeed;

    public void DamageUpUpgrade(float value) => Sword.Instance.DamageUp(value);

    public void DashTimeUpgarade(float value) => _dashTime += value;

    public void DashCooldownUpgrade(float value) => _dashCooldown -= value;

    public void DashDamageUpgrade(float value) => _dashDamage += value * _DashDamageMultiplier;

    public void DashSpeedUpgrade(float value) => _dashMultiplier += value;

    public void InvisibleTimeUpgrade(float value) => _recoveryTime += value;

    public void AttackSpeedUpgrade(float value) => Sword.Instance.AttackSpeedUpgrade(value);

    public void SwordProjectileDamageUpgrade(float value) => Sword.Instance.SwordProjectileDamageUpgrade(value);

    public void SwordProjectileCooldownUpgrade(float value) => Sword.Instance.SwordProjectialCooldownUpgrade(value);

    public void DashChargeUpgrade(int value) => _maxDashCharge += value;

    public void ProjectialeChargeUpgrade(int value) => Sword.Instance.ProjectialChargeUpgrade(value);

    public void DodgeChanceUpgrade(int value) => _dodgeChance += value;

    public void VampirizmUpgrade() => _vampirizm = true;

    public void VampirizmHealUpgrade(float value) => _vampirizmHeal += value;

    public void VampirizmCooldownUpgrade(int value) => _vampirizmCooldown -= value;

    
    public void HealthMultiplierItem(float value)
    {
        _maxHealth = (_maxHealth / _HealthMultiplier) * (_HealthMultiplier + value);

        _HealthMultiplier += value;
    }

    public void DamageMultiplierItem(float value)
    {
        _dashDamage = (_dashDamage / _DashDamageMultiplier) * (_DashDamageMultiplier + value);

        _DashDamageMultiplier += value; 
    }

    public void SpeedMultiplierItem(float value)
    { 
        _movingSpeed = _movingSpeed / _multiplierSpeed * (_multiplierSpeed + value);

        _multiplierSpeed += value;
    }

    public float PlayerMoney() => _money;

    public float PlayerSouls() => _souls;

    public int PlayerBrakeKey() => _brakeKey;

    public int PlayerKey() => _key;

    public float PlayerLevel() => _playerLevel;

    public float PlayerXpForNextLevel() => _playerXP / _xpForLevelUp;

    public float PlayerMaxHealth() => _maxHealth;

    public float PlayerCurrentHealth() => _currentHealth;

    public float PlayerDashDamage() => _dashDamage;

    public int PlayerDashCharge() => _currentDashCharge;

    public float TimeToChargeDash()
    {
        if (_currentDashCharge == _maxDashCharge)
        {
            return 1;
        }
        else
        {
            return 1 - Mathf.Abs((_timeRestoreDashCharge - Time.time) / _dashCooldown);
        }
    }



    public float SphereDamageMultiplier() => _currentMultiplierDamageSphere;

    public float SphereLuckyMultiplier() => _currentMultiplierLuckySphere;



    public bool IsRunning() => _isRunning;

    public bool IsAlive() => _isPlayerlive;

    public bool IsDashing() => _isPlayerDash;



    public void IncreasePlayerMoney(float value) => _money += value;

    public void DecreasePlayerMoney(float value) => _money -= value;

    public void IncreasePlayerSouls(float value) => _souls += value;

    public void DecreasePlayerSouls(float value) => _souls -= value;

    public void IncresePlayerBrakeKey(int value) => _brakeKey += value;

    public void DecreasePlayerBrakeKey(int value) => _brakeKey -= value;

    public void IncreasePlayerKey(int value) => _key += value;

    public int DecreasePlayerKey(int value) => _key -= value;

    public int RestorePlayerDash(int value) => _currentDashCharge =
        Mathf.Min(_maxDashCharge, _currentDashCharge + value);



    public Vector3 GetPlayerPosition()
    {
        Vector3 playerScreenPosition = Camera.main.WorldToScreenPoint(transform.position);
        return playerScreenPosition;
    }

    private void UpdateSpheres()
    {
        if (_timeStopDamageSphere != 0 && _timeStopDamageSphere > Time.time)
        {
            _isStopDamageSphere = false;
            _currentMultiplierDamageSphere = _sphereDamageMultiplier;
            Interface.Instance.SetSphereDamage(true);
        }
        else if (!_isStopDamageSphere)
        {
            _isStopDamageSphere = true;
            _currentMultiplierDamageSphere = 1f;
            _timeStopDamageSphere = 0;
            Interface.Instance.SetSphereDamage(false);

            SoundManager.Instance.PlaySFX("StopSphere", transform.position);
        }

        if (_timeStopHealthSphere != 0 && _timeStopHealthSphere > Time.time)
        {
            _isStopHealthSphere = false;
            _currentMultiplierHealthSphere = _sphereHealthMultiplier;
            Interface.Instance.SetSphereHealth(true);
        }
        else if (!_isStopHealthSphere)
        {
            _isStopHealthSphere = true;
            _currentMultiplierHealthSphere = 1f;
            _timeStopHealthSphere = 0;
            Interface.Instance.SetSphereHealth(false);

            SoundManager.Instance.PlaySFX("StopSphere", transform.position);
        }

        if (_timeStopLuckySphere != 0 && _timeStopLuckySphere > Time.time)
        {
            _isStopLuckySphere = false;
            _currentMultiplierLuckySphere = _sphereLuckyMultiplier;
            Interface.Instance.SetSphereLucky(true);
        }
        else if (!_isStopLuckySphere)
        {
            _isStopLuckySphere = true;
            _currentMultiplierLuckySphere = 1f;
            _timeStopLuckySphere = 0;
            Interface.Instance.SetSphereLucky(false);

            SoundManager.Instance.PlaySFX("StopSphere", transform.position);
        }
    }

    private void Vampirizm()
    {
        _currentVampirizmCooldown--;

        if (_currentVampirizmCooldown <= 0)
        {
            _currentHealth += _maxHealth * _vampirizmHeal;
            _currentVampirizmCooldown = _vampirizmCooldown;
        }
    }

    private void DetectDeath()
    {
        if (_currentHealth <= 0 && _isPlayerlive)
        {
            _isPlayerlive = false;
            GameInput.Instance.DisableMovement();
            OnPlayerDie?.Invoke(this, EventArgs.Empty);
            SoundManager.Instance.PlayMusic("Dead", transform.position);
        }
    }

    private void PlayerMovement()
    {
        _rb.MovePosition(_rb.position + (_inputVector * _movingSpeed * Time.fixedDeltaTime));

        if (Mathf.Abs(_inputVector.x) > _minSpeed || Mathf.Abs(_inputVector.y) > _minSpeed)
        {
            _isRunning = true;
        }
        else
        {
            _isRunning = false;
        }
    }

    private void GameInput_OnPlayerAltAttack(object sender, EventArgs e)
    {
        if (Sword.Instance.CanSwordShoot())
        {
            SoundManager.Instance.PlaySFX("Attack2", transform.position);
            ActiveWeapon.Instance.GetActiveWeapon().AltAttack();
        }
    }

    private void GameInput_OnPlayerDash(object sender, EventArgs e)
    {
        if (_currentDashCharge > 0 && !_isPlayerDash)
        {
            StartCoroutine(Dash());
        }
    }

    private void GameInput_OnPlayerAttack(object sender, System.EventArgs e)
    {
        if (!_isPlayerAttack)
        {
            SoundManager.Instance.PlaySFX("Attack1", transform.position);
            _isPlayerAttack = true;
            ActiveWeapon.Instance.GetActiveWeapon().Attack();
            StartCoroutine(AttackCooldown());
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.TryGetComponent(out EnemyEntity enemyEntity) && _isPlayerDash)
        {
            enemyEntity.TakeDamage(_dashDamage * _currentMultiplierDamageSphere);
        }
    }

    private IEnumerator RegenHp()
    {
        while (_isPlayerlive)
        {
            yield return new WaitForSeconds(1);
            _currentHealth = Mathf.Min(_maxHealth, _currentHealth + 
                (_regenHp * _currentMultiplierHealthSphere));
        }
    }

    private IEnumerator AttackCooldown()
    {
        yield return new WaitForSeconds(Sword.Instance.AttackCooldown());
        _isPlayerAttack = false;
    }

    private IEnumerator Dash()
    {
        SoundManager.Instance.PlaySFX("Dash", transform.position);

        if (_currentDashCharge == _maxDashCharge)
        {
            _timeRestoreDashCharge = Time.time + _dashCooldown; 
        }

        _currentDashCharge--;
        _isPlayerDash = true;
        _trailRender.emitting = true;
        _movingSpeed *= _dashMultiplier;

        yield return new WaitForSeconds(_dashTime);

        _isPlayerDash = false;
        _movingSpeed = _usualSpeed;
        _trailRender.emitting = false;
    }

    private IEnumerator DamageRecoveryTimer()
    {
        yield return new WaitForSeconds(_recoveryTime);
        _canTakeDamage = true;
    }
}
