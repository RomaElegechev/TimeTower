using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(PolygonCollider2D))]
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(EnemyAI))]

[Serializable]
public class TypesDrop
{
    public TypesName name;
    public float weight;
    public float chance;
}

public enum TypesName
{
    LevelCrystal,
    BrakeKey,
    Key,
    ItemChest,
    SphereDamage,
    SphereHealth,
    SphereLucky
}

public class EnemyEntity : MonoBehaviour
{
    [SerializeField] private EnemySO _enemySO;
    [SerializeField] private GameObject _enemyShadow;
    [SerializeField] private EnemyVisual _enemyVisual;

    [SerializeField] private float _TimeToDestroy = 20f;

    [SerializeField] private float _damageRecoveryTime = 1f;

    [SerializeField] private float _chanceRecovery = 33f;

    [SerializeField] private Slider _healthBar;
    [SerializeField] private Slider _damageHealthBar;
    [SerializeField] private float _lerpSpeed = 0.05f;
    [SerializeField] private TMP_Text _nameBoss;

    [SerializeField] private SpriteRenderer _minimapIcon;

    public TypesDrop[] _typesDrop;

    private PolygonCollider2D _polygonCollider;
    private EnemyAI _enemyAI;

    public event EventHandler OnTakeHit;
    public event EventHandler OnDie;
    public event EventHandler OnEnemyRecovery;
    public event EventHandler OnBossEndFirstState;

    private float _enemyHealth;
    private float _enemyMaxHealth;
    private float _recoveryTime = 0.2f;

    private float _enemyDamage;

    private float _enemyXp;

    private float _enemyMoney;

    private float _enemySoul;

    private float _enemyProjectialDamage;

    private float _chanceMultiplier;

    private bool _canTakeDamage = true;
    private bool _canDamage = true;
    private bool _isAlive = true;
    private bool _isBoss;
    private bool _recoveryHealth = false;

    private int _state = 1;

    private TypesName _typeDrop;
    private float _chanceDrop;

    private void Awake()
    {
        _enemyAI = GetComponent<EnemyAI>();
        _polygonCollider = GetComponent<PolygonCollider2D>();
    }

    private void Start()
    {
        if (_enemyAI.BossType() == TypeBoss.Vedmus)
        {
            _enemyVisual.FirstState();
        }

        if (!FloorManager.Instance.IsLate())
        {
            SetupEnemy(1);
        }
        else if (FloorManager.Instance.IsToLate())
        {
            SetupEnemy(4);
        }
        else
        {
            SetupEnemy(2);
        }

        _isBoss = _enemyAI.IsBoss();

        if (_isBoss)
        {
            _nameBoss.text = _enemySO.enemyName;
        }

        SetDrop();

        _enemyAI.OnHealthCrystalTakeDamage += enemyAI_OnCrystalTakeDamage;
        BossEvents.Instance.OnBossHealing += Boss_OnBossHealing;
        BossEvents.Instance.OnBossRecovery += Boss_OnBossRecovery;
    }

    private void enemyAI_OnCrystalTakeDamage(object sender, float e)
    {
        TakeDamage(e, true);
    }

    private void Update()
    {
        if (_recoveryHealth && _enemyHealth < _enemyMaxHealth)
        {
            _enemyHealth = Mathf.Lerp(_enemyHealth, _enemyMaxHealth, 1.7f * Time.deltaTime);

            if (_enemyMaxHealth - _enemyHealth < 0.5)
            {
                _enemyHealth = _enemyMaxHealth;
                _recoveryHealth = false;
                StartSecondState();
            }
        }

        if (_isBoss && _healthBar != null)
        {
            if (_healthBar.value != _enemyHealth / _enemyMaxHealth)
            {
                _healthBar.value = _enemyHealth / _enemyMaxHealth;
            }
            if (_damageHealthBar.value != _healthBar.value)
            {
                _damageHealthBar.value = Mathf.Lerp(_damageHealthBar.value, _healthBar.value, _lerpSpeed);
            }
        }
    }

    public void TakeDamage(float damage, bool crystalHit = false)
    {
        if (_canTakeDamage && _isAlive)
        {
            SoundManager.Instance.PlaySFX("EnemyTakeHit", transform.position);

            _canTakeDamage = false;
            if (_state == 2 && !crystalHit)
            {
                _enemyHealth -= damage / 20;
            }
            else
            {
                _enemyHealth -= damage;
            }

            OnTakeHit?.Invoke(this, EventArgs.Empty);

            CheckDeath();

            StartCoroutine(RecoveryTimer());
        }
    }

    public void recoveryHealth() => _recoveryHealth = true;

    public void Heal(float percent)
    {
        _enemyHealth = Mathf.Min(_enemyMaxHealth, _enemyHealth + _enemyMaxHealth * percent);
    }

    public float EnemyMaxHealth() => _enemyMaxHealth;

    public bool IsAlive() => _isAlive;

    public int BossState() => _state;

    public float ProjectialDamage() => _enemyProjectialDamage;

    public void PolygonColliderTurnOff() => _polygonCollider.enabled = false;

    public void PolygonColliderTurnOn() => _polygonCollider.enabled = true;

    private void Boss_OnBossRecovery(object sender, EventArgs e)
    {
        if (this == null) return;

        if (_enemySO.name == "Skeleton" && UnityEngine.Random.Range(0, 100) <= _chanceRecovery && !_isAlive)
        {
            Recovery();
            OnEnemyRecovery?.Invoke(this, EventArgs.Empty);
        }
    }

    private void Boss_OnBossHealing(object sender, EventArgs e)
    {
        if (_isAlive)
        {
            _enemyHealth = Mathf.Min(_enemyMaxHealth, _enemyHealth + Mathf.Max(2, _enemySO.enemyHealth * 0.05f));
        }
    }

    private void StartSecondState()
    {
        _enemyDamage *= 5;
        _state = 2;

        _isAlive = true;
        _enemyAI.SetRecovery();
    }

    private void SetupEnemy(float multiplier)
    {
        _enemyMaxHealth = (_enemySO.enemyHealth + (float)(_enemySO.enemyHealth / 3f) * (FloorManager.Instance.NumberFloor() - 1)) * multiplier;
        _enemyHealth = _enemyMaxHealth;
        _enemyDamage = (_enemySO.enemyDamage + (float)(_enemySO.enemyDamage / 3f) * (FloorManager.Instance.NumberFloor() - 1)) * multiplier;
        _enemyProjectialDamage = (_enemySO.enemyProjectialDamage + (float)(_enemySO.enemyProjectialDamage / 3f) * (FloorManager.Instance.NumberFloor() - 1)) * multiplier;
        _enemyMoney = (_enemySO.enemyMoney + (float)(_enemySO.enemyMoney / 4f) * (FloorManager.Instance.NumberFloor() - 1)) / multiplier;
        _enemySoul = (_enemySO.enemySoul + (float)(_enemySO.enemySoul / 4f) * (FloorManager.Instance.NumberFloor() - 1)) / multiplier;
        _enemyXp = (_enemySO.enemyXP + (float)(_enemySO.enemyXP / 3f) * (FloorManager.Instance.NumberFloor() - 1)) / multiplier;
        _chanceMultiplier = Mathf.Pow((1f / multiplier), 2);
    }

    private void CheckDeath()
    {
        if (_enemyHealth <= 0)
        {
            if (_enemyAI.BossType() != TypeBoss.Vedmus
            || (_enemyAI.BossType() == TypeBoss.Vedmus && _state == 2))
            {
                _isAlive = false;
                _enemyAI.SetDeathState();

                ChanceOnLevelCrystal();
                ChanceOnBrakeKey();
                ChanceOnKey();
                ChanceOnItemChest();
                ChanceOnDamageSphere();
                ChanceOnHealthSphere();
                ChanceOnLuckySphere();

                gameObject.layer = 8;

                if (_isBoss)
                {
                    BossEvents.Instance.TriggerBossDie();
                    _healthBar.gameObject.SetActive(false);
                    _damageHealthBar.gameObject.SetActive(false);
                    _nameBoss.gameObject.SetActive(false);
                }

                if (_enemyShadow != null)
                {
                    _enemyShadow.SetActive(false);
                }

                Player.Instance.XPfromEnemy(_enemyXp);
                Player.Instance.IncreasePlayerMoney(_enemyMoney);
                Player.Instance.IncreasePlayerSouls(_enemySoul);

                if (UnityEngine.Random.Range(0.01f, 100f) <=
                    BossEvents.Instance.GetValueItem(TypeItem.KillToDash)
                    * BossEvents.Instance.GetCountItem(TypeItem.KillToDash))
                {
                    Player.Instance.RestorePlayerDash(1);
                }

                _minimapIcon.enabled = false;

                StartCoroutine(DestroyEnemy());
                OnDie?.Invoke(this, EventArgs.Empty);
            }
            else if (_enemyAI.BossType() == TypeBoss.Vedmus)
            {
                _isAlive = false;
                _enemyAI.SetDeathState();
                _enemyMaxHealth *= 5;

                OnBossEndFirstState?.Invoke(this, EventArgs.Empty);
            }
        }
    }
    
    private void SetDrop()
    {
        float totalWeight = 0;

        foreach (var drop in _typesDrop)
        {
            totalWeight += drop.weight;
        }

        float randomWeight = UnityEngine.Random.Range(0f, totalWeight);
        float currentWeight = 0f;

        foreach (var drop in _typesDrop)
        {
            currentWeight += drop.weight;

            if (randomWeight <= currentWeight)
            {
                _typeDrop = drop.name;
                _chanceDrop = drop.chance;

                return;
            }
        }

        _typeDrop = _typesDrop[0].name;
        _chanceDrop = _typesDrop[0].chance;
    }

    private void ChanceOnLevelCrystal()
    {
        if (_typeDrop == TypesName.LevelCrystal 
            && UnityEngine.Random.Range(0.01f, 100f) <= 
            _chanceDrop * _chanceMultiplier * Player.Instance.SphereLuckyMultiplier())
        {
            FloorManager.Instance.SpawnCrystal(transform.position);
        }
    }

    private void ChanceOnBrakeKey()
    {
        if (_typeDrop == TypesName.BrakeKey 
            && UnityEngine.Random.Range(0.01f, 100f) <= 
            _chanceDrop * _chanceMultiplier * Player.Instance.SphereLuckyMultiplier())
        {
            FloorManager.Instance.SpawnBrakeKey(transform.position);
        }
    }

    private void ChanceOnKey()
    {
        if (_typeDrop == TypesName.Key 
            && UnityEngine.Random.Range(0.01f, 100f) <= 
            _chanceDrop * _chanceMultiplier * Player.Instance.SphereLuckyMultiplier())
        {
            FloorManager.Instance.SpawnKey(transform.position);
        }
    }

    private void ChanceOnItemChest()
    {
        if (_typeDrop == TypesName.ItemChest 
            && UnityEngine.Random.Range(0.01f, 100f) <= 
            _chanceDrop * _chanceMultiplier * Player.Instance.SphereLuckyMultiplier())
        {
            FloorManager.Instance.SpawnItemChest(transform.position);
        }
    }

    private void ChanceOnDamageSphere()
    {
        if (_typeDrop == TypesName.SphereDamage
            && UnityEngine.Random.Range(0.01f, 100f) <= _chanceDrop * _chanceMultiplier)
        {
            FloorManager.Instance.SpawnDamageSphere(transform.position);
        }
    }

    private void ChanceOnHealthSphere()
    {
        if (_typeDrop == TypesName.SphereHealth
            && UnityEngine.Random.Range(0.01f, 100f) <= _chanceDrop * _chanceMultiplier)
        {
            FloorManager.Instance.SpawnHealthSphere(transform.position);
        }
    }

    private void ChanceOnLuckySphere()
    {
        if (_typeDrop == TypesName.SphereLucky
            && UnityEngine.Random.Range(0.01f, 100f) <= _chanceDrop * _chanceMultiplier)
        {
            FloorManager.Instance.SpawnLuckySphere(transform.position);
        }
    }

    private void Recovery()
    {
        _enemyHealth = _enemySO.enemyHealth / 2;
        _chanceMultiplier = 0f;
        _isAlive = true;
        gameObject.layer = 0;

        if (_enemyShadow != null)
        {
            _enemyShadow.SetActive(true);
        }

        _minimapIcon.enabled = true;

        _enemyAI.SetRecovery();
        StopCoroutine(DestroyEnemy());
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.transform.TryGetComponent(out Player player) && _canDamage)
        {
            _canDamage = false;
            player.TakeDamage(transform, _enemyDamage, this);
            StartCoroutine(RecoveryCanDamage());
        }
    }

    private IEnumerator RecoveryTimer()
    {
        yield return new WaitForSeconds(_recoveryTime);
        _canTakeDamage = true;
    }

    private IEnumerator RecoveryCanDamage()
    {
        yield return new WaitForSeconds(_damageRecoveryTime);
        _canDamage = true;
    }

    private IEnumerator DestroyEnemy()
    {
        yield return new WaitForSeconds(_TimeToDestroy);
        Destroy(gameObject);
    }
}
