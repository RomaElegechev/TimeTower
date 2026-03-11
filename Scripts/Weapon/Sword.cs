using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(PolygonCollider2D))]

public class Sword : MonoBehaviour
{
    public static Sword Instance { get; private set; }

    public event EventHandler OnSwordSwing;

    [SerializeField] private ItemSO[] _items;

    [SerializeField] private float _swordDamage = 2f;
    [SerializeField] private float _attackCooldown = 0.5f;

    [SerializeField] private GameObject _swordProjectile;
    [SerializeField] private float _swordProjectileSpeed = 12f;
    [SerializeField] private float _swordProjectileTime = 2f;
    [SerializeField] private float _swordProjectileDamage = 2f;
    [SerializeField] private float _swordProjectileCooldown = 2f;
    [SerializeField] private int _maxChargeProjectiale = 1;
    [SerializeField] private int _maxDoubleDamageCharge = 0;

    private float _multiplierDamage = 1f;

    private int _currentChargeProjectiale;
    private float _timeNextChargeProjectiale;

    private int _currentDoubleDamageCharge;

    private bool _isRecoveryChargeProjectiale;
    private bool _isRecoveryDoubleDamageCharge;

    private PolygonCollider2D _polygonCollider2D;
    private Camera _camera;

    private void Awake()
    {
        Instance = this;
        _polygonCollider2D = GetComponent<PolygonCollider2D>();
    }

    private void Start()
    {
        _currentChargeProjectiale = _maxChargeProjectiale;
        _camera = Camera.main;
        _polygonCollider2D.enabled = false;
    }

    private void Update()
    {
        if (_currentChargeProjectiale < _maxChargeProjectiale && Time.time > _timeNextChargeProjectiale)
        {
            _currentChargeProjectiale++;
            _timeNextChargeProjectiale = Time.time + _swordProjectileCooldown;
        }

        if (_currentDoubleDamageCharge < _maxDoubleDamageCharge && !_isRecoveryDoubleDamageCharge)
        {
            _isRecoveryDoubleDamageCharge = true;
            StartCoroutine(RecoveryDoubleDamageCharge());
        }

        _maxDoubleDamageCharge = BossEvents.Instance.GetCountItem(TypeItem.DoubleDamage);
    }

    public void DamageUp(float value) => _swordDamage += value * _multiplierDamage;

    public void AttackSpeedUpgrade(float value) => _attackCooldown -= value;

    public void SwordProjectileDamageUpgrade(float value) => _swordProjectileDamage += value * _multiplierDamage;

    public void SwordProjectialCooldownUpgrade(float value) => _swordProjectileCooldown -= value;

    public void ProjectialChargeUpgrade(int value) => _maxChargeProjectiale += value;



    public void DamageMultiplierItem(float value)
    {
        _swordDamage = (_swordDamage / _multiplierDamage) * (_multiplierDamage + value);
        _swordProjectileDamage = (_swordProjectileDamage / _multiplierDamage) * (_multiplierDamage + value);

        _multiplierDamage += value; 
    }
    


    public float AttackCooldown() => _attackCooldown;

    public float AttackDamage() => _swordDamage;

    public float ProjectialeDamage() => _swordProjectileDamage;

    public int ChargeProjectial() => _currentChargeProjectiale;

    public float TimeToChargeProjectiale()
    {
        if (_currentChargeProjectiale == _maxChargeProjectiale)
        {
            return 1;
        }
        else
        {
            return 1 - Mathf.Abs((_timeNextChargeProjectiale - Time.time) / _swordProjectileCooldown);
        }
    }



    public bool CanSwordShoot() => _currentChargeProjectiale > 0;

    public bool CanDoubleDamage() => _currentDoubleDamageCharge > 0;

    public int RestoreChargeProjectiale(int value) => _currentChargeProjectiale =
        Mathf.Min(_maxChargeProjectiale, _currentChargeProjectiale + value);

    public void ColliderTurnOff() => _polygonCollider2D.enabled = false;

    public void ColliderTurnOn() => _polygonCollider2D.enabled = true;

    public void Attack()
    {
        ColliderTurnOff();
        ColliderTurnOn();

        OnSwordSwing?.Invoke(this, EventArgs.Empty);
    }

    public void AltAttack()
    {
        Shoot();

        OnSwordSwing?.Invoke(this, EventArgs.Empty);
    }

    private void Shoot()
    {
        if (_currentChargeProjectiale == _maxChargeProjectiale)
        {
            _timeNextChargeProjectiale = Time.time + _swordProjectileCooldown;
        }

        _currentChargeProjectiale--;
        Vector3 mousePosition = GetMouseWorldPosition();

        Vector2 direction = (mousePosition - transform.position).normalized;

        GameObject projectile = Instantiate(_swordProjectile, transform.position, Quaternion.identity);
        SwordProfectile projectileScript = projectile.GetComponent<SwordProfectile>();
        Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();

        if (_currentDoubleDamageCharge > 0)
        {
            projectileScript.Setup(_swordProjectileDamage * 2, _swordProjectileTime, Color.red);
            _currentDoubleDamageCharge--;
        }
        else
        {
            projectileScript.Setup(_swordProjectileDamage, _swordProjectileTime, Color.white);
        }
        
        rb.linearVelocity = direction * _swordProjectileSpeed;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        projectile.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    private Vector3 GetMouseWorldPosition()
    {
        Vector3 mouseScreenPosition = GameInput.Instance.GetMousePosition();

        mouseScreenPosition.z = Mathf.Abs(_camera.transform.position.z);
        Vector3 worldPosition = _camera.ScreenToWorldPoint(mouseScreenPosition);

        worldPosition.z = 0;

        return worldPosition;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.TryGetComponent(out EnemyEntity enemyEntity))
        {
            if (_currentDoubleDamageCharge > 0)
            {
                enemyEntity.TakeDamage(_swordDamage * 2
                    * Player.Instance.SphereDamageMultiplier());
                _currentDoubleDamageCharge--;
            }
            else
            {
                enemyEntity.TakeDamage(_swordDamage
                    * Player.Instance.SphereDamageMultiplier());
            }
        }
        if (collision.transform.TryGetComponent(out HealthCrystal healthCrystal))
        {
            if (_currentDoubleDamageCharge > 0)
            {
                healthCrystal.TakeDamage(_swordDamage * 2
                    * Player.Instance.SphereDamageMultiplier());
                _currentDoubleDamageCharge--;
            }
            else
            {
                healthCrystal.TakeDamage(_swordDamage
                    * Player.Instance.SphereDamageMultiplier());
            }
        }
        if (collision.transform.TryGetComponent(out HealthProjectiale enemyHealthProjectiale))
        {
            enemyHealthProjectiale.TakeDamage(1);
        }
        if (collision.transform.TryGetComponent(out EnemyProjectial enemyProjectial))
        {
            if (BossEvents.Instance.GetCountItem(TypeItem.BrakeProjectile) > 0
                && !enemyProjectial.IsBossProjectiale())
            {
                enemyProjectial.BreakProjectiale();
            }
            else
            {
                Destroy(enemyProjectial.gameObject);
            }
            SoundManager.Instance.PlaySFX("EnemyDead", transform.position);
        }
    }

    private IEnumerator RecoveryDoubleDamageCharge()
    {
        if (_currentDoubleDamageCharge < _maxDoubleDamageCharge)
        {
            yield return new WaitForSeconds(Mathf.Max(1, 20 - (float)(0.5 * BossEvents.Instance.GetCountItem(TypeItem.DoubleDamage))));
            _currentDoubleDamageCharge++;
            StartCoroutine(RecoveryDoubleDamageCharge());
        }
        else
        {
            _isRecoveryDoubleDamageCharge = false;
        }
    }
}
