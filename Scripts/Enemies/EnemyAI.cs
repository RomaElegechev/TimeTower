using System;
using System.Collections;
using System.Collections.Generic;
using TopDaun.Utils;
using UnityEngine;
using UnityEngine.AI;

public enum TypeBoss
{
    Skeletonus,
    Vedmus
}

[RequireComponent(typeof(NavMeshAgent))]

public class EnemyAI : MonoBehaviour
{
    public event EventHandler<float> OnHealthCrystalTakeDamage;
    public event EventHandler OnEnemyAttacking;
    public event EventHandler OnEnemyLightingAttacking;
    public event EventHandler OnEnemyRecoveryAttacking;
    public event EventHandler OnEnemyHealingAttacking;

    [SerializeField] private EnemyEntity _enemyEntity;
    [SerializeField] private State _startingState;

    [SerializeField] private float _roamingDistanceMax = 7f;
    [SerializeField] private float _roamingDistanceMin = 3f;
    [SerializeField] private float _roamingTimerMin = 3f;
    [SerializeField] private float _roamingTimerMax = 5f;

    [SerializeField] private bool _isChasingEnemy;
    [SerializeField] private float _chasingDistance = 4f;
    [SerializeField] private float _chasingMultiplier = 2f;

    [SerializeField] private bool _isAttackingEnemy;
    [SerializeField] private float _attakingDistance = 2f;
    [SerializeField] private float _attackingRate = 2f;

    [SerializeField] private bool _isShootingEnemy;
    [SerializeField] private GameObject _projectialPrefab;
    [SerializeField] private float _projectialSpeed = 10f;
    [SerializeField] private float _projectialTime = 2f;

    [SerializeField] private bool _isBoss;
    [SerializeField] private float _specialAttackRate = 10f;
    [SerializeField] private GameObject _healthCrystalPrefab;
    [SerializeField] private GameObject _healthProjectialePrefab;
    [SerializeField] private GameObject _secondProjectialePrefab;
    [SerializeField] private GameObject _lightingProjectialePrefab;
    [SerializeField] private float _lightingProjectialeSpeed = 20f;
    [SerializeField] private float _healthProjectialeSpeed = 3f;
    [SerializeField] private int _healthProjectialeHealth = 5;
    [SerializeField] private Vector2 _spawnAreaMin = new Vector2(-10, -10);
    [SerializeField] private Vector2 _spawnAreaMax = new Vector2(10, 10);
    [SerializeField] private float _minDistBetweeHealthCrystal = 5f;
    public TypeBoss _typeBoss;

    private List<GameObject> _healthCrystals = new List<GameObject>();

    private float _nextSpecialAttackTime = 0f;
    private float _nextAttackTime = 0f;

    private float _nextChecDirectionTime = 0f;
    private Vector3 _lastPosition;

    private NavMeshAgent _navMeshAgent;

    private State _currentState;

    private float _roamingTimer;

    private Vector3 _startingPosition;
    private Vector3 _roamPosition;

    private float _roamingSpeed;
    private float _chasingSpeed;

    private float _currentattackingDistance;

    private bool _isSpecialAttacking;

    private float _numberCrystal;

    private enum State
    {
        Idle,
        Roaming,
        Chasing,
        Attacking,
        Death,
        SpecialAttack
    }

    private void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();

        _numberCrystal = UnityEngine.Random.Range(1, 5);

        _currentState = _startingState;

        _navMeshAgent.updateRotation = false;
        _navMeshAgent.updateUpAxis = false;

        _roamingSpeed = _navMeshAgent.speed;
        _chasingSpeed = _roamingSpeed * _chasingMultiplier;

        _lastPosition = transform.position;
        _nextSpecialAttackTime += Time.time + _specialAttackRate;
        _currentattackingDistance = _attakingDistance;
    }

    private void Update()
    {
        StateHandler();

        MovementDirectionHandler();
    }

    public void SpawnHealthCrystals()
    {
        for (int i = 1; i <= _numberCrystal; i++)
        {
            Vector3 healthCrystalPosition = FindValidHealthCrystalPos();

            GameObject healthCrystal = Instantiate
                (_healthCrystalPrefab, healthCrystalPosition, Quaternion.identity);

            HealthCrystal healthCrystalScript = healthCrystal.GetComponent<HealthCrystal>();
            healthCrystalScript.Setup(_enemyEntity.EnemyMaxHealth() / 10f);
            healthCrystalScript.OnTakeDamage += OnTakeDamage;
            healthCrystalScript.OnDestroyCrystal += OnDestroyCrystal;

            _healthCrystals.Add(healthCrystal);
        }

        SoundManager.Instance.PlaySFX("SpawnHealthCrystal", transform.position);
    }

    public void HealthShoot()
    {
        Vector3 randomHealthCrystalPos = _healthCrystals
            [UnityEngine.Random.Range(0, _healthCrystals.Count)].transform.position;

        Vector3 direction = (randomHealthCrystalPos - transform.position).normalized;

        GameObject healthProjectiale =
            Instantiate(_healthProjectialePrefab, transform.position, Quaternion.identity);

        HealthProjectiale healthProjectialeScript = healthProjectiale.GetComponent<HealthProjectiale>();
        healthProjectialeScript.OnHealBoss += HealthProjectiale_OnHealBoss;
        healthProjectialeScript.Setup(_healthProjectialeHealth);

        Rigidbody2D healthProjectialeRB = healthProjectiale.GetComponent<Rigidbody2D>();
        healthProjectialeRB.linearVelocity = direction * _healthProjectialeSpeed;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        healthProjectiale.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    public void Shoot()
    {
        Vector3 direction = (Player.Instance.transform.position - transform.position).normalized;
        GameObject projectialeType;

        if (_enemyEntity.BossState() == 1)
        {
            projectialeType = _projectialPrefab;
        }
        else
        {
            projectialeType = _secondProjectialePrefab;
        }
        GameObject projectial = Instantiate(projectialeType, transform.position, Quaternion.identity);
        Rigidbody2D projectialRB = projectial.GetComponent<Rigidbody2D>();
        EnemyProjectial projectialScript = projectial.GetComponent<EnemyProjectial>();
        projectialScript.Setup(_enemyEntity.ProjectialDamage(), _projectialTime);
        projectialRB.linearVelocity = direction * _projectialSpeed;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        projectial.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    public void SecondShoot()
    {
        Vector3 direction = (Player.Instance.transform.position - transform.position).normalized;

        GameObject projectial = Instantiate(_lightingProjectialePrefab, transform.position, Quaternion.identity);
        Rigidbody2D projectialRB = projectial.GetComponent<Rigidbody2D>();
        EnemyProjectial projectialScript = projectial.GetComponent<EnemyProjectial>();
        projectialScript.Setup(_enemyEntity.ProjectialDamage(), _projectialTime);
        projectialRB.linearVelocity = direction * _lightingProjectialeSpeed;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        projectial.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    public void SetDeathState()
    {
        _currentState = State.Death;
        _navMeshAgent.enabled = false;
    }

    public void SetRecovery()
    {
        _currentState = State.Roaming;
        _navMeshAgent.enabled = true;
    }

    public bool IsRunning() => !(_navMeshAgent.velocity == Vector3.zero);

    public bool IsBoss() => _isBoss;

    public TypeBoss BossType() => _typeBoss;

    public float GetAnimationSpeed() => _navMeshAgent.speed / _chasingSpeed;

    private void StateHandler()
    {
        switch (_currentState)
        {
            case State.Roaming:
                _roamingTimer -= Time.deltaTime;
                if (_roamingTimer < 0)
                {
                    _roamingTimer = UnityEngine.Random.Range(_roamingTimerMin, _roamingTimerMax);
                    Roaming();
                }
                CheckCurrentState();
                break;
            case State.Chasing:
                ChasingTarget();
                CheckCurrentState();
                break;
            case State.SpecialAttack:
                if (!_isSpecialAttacking)
                {
                    BossAttack();
                    StartCoroutine(RoamingState());
                }
                break;
            case State.Attacking:
                AttackingTarget();
                CheckCurrentState();
                break;
            case State.Death:
                break;
            default:
            case State.Idle:
                break;
        }
    }

    private void LightingAttack() => OnEnemyLightingAttacking?.Invoke(this, EventArgs.Empty);

    private void RecoveryAttack() => OnEnemyRecoveryAttacking?.Invoke(this, EventArgs.Empty);

    private void HealingAttack() => OnEnemyHealingAttacking?.Invoke(this, EventArgs.Empty);

    private void ChasingTarget() => _navMeshAgent.SetDestination(Player.Instance.transform.position);

    private Vector3 GetRoamingPosition() => _startingPosition + Utils.GetRandomDir() * UnityEngine.Random.Range(_roamingDistanceMin, _roamingDistanceMax);

    private void CheckCurrentState()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, Player.Instance.transform.position);
        State newState = State.Roaming;

        if (_isChasingEnemy)
        {
            if (distanceToPlayer <= _chasingDistance)
            {
                if (Player.Instance.IsAlive())
                {
                    newState = State.Chasing;
                }
                else
                {
                    newState = State.Roaming;
                }
            }
        }

        if (_isAttackingEnemy)
        {
            if (distanceToPlayer <= _currentattackingDistance)
            {
                if (Player.Instance.IsAlive())
                {
                    newState = State.Attacking;
                }
                else
                {
                    newState = State.Roaming;
                }
            }
        }

        if (_isBoss && Time.time > _nextSpecialAttackTime)
        {
            if (Player.Instance.IsAlive())
            {
                newState = State.SpecialAttack;
            }
            else
            {
                newState = State.Roaming;
            }
        }

        if (newState != _currentState)
        {
            if (newState == State.Chasing)
            {
                _navMeshAgent.ResetPath();
                _navMeshAgent.speed = _chasingSpeed;
            }
            else if (newState == State.Roaming)
            {
                _navMeshAgent.speed = _roamingSpeed;
                _roamingTimer = 0f;
            }
            else if (newState == State.Attacking)
            {
                _navMeshAgent.ResetPath();
            }

            _currentState = newState;
        }
    }

    private void HealthProjectiale_OnHealBoss(object sender, float e)
    {
        _enemyEntity.Heal(e / 10);
    }

    private void OnTakeDamage(object sender, float e)
    {
        OnHealthCrystalTakeDamage?.Invoke(this, e);
    }

    private void OnDestroyCrystal(object sender, GameObject e)
    {
        _healthCrystals.Remove(e);

        if (_healthCrystals.Count == 0 && _enemyEntity.IsAlive())
        {
            _numberCrystal = UnityEngine.Random.Range(1, 5);
            SpawnHealthCrystals();
        }
    }

    private Vector3 FindValidHealthCrystalPos()
    {
        int maxAttemps = 150;
        int attemps = 0;
        bool valid = true;

        while (attemps < maxAttemps)
        {
            Vector3 healthCrystalPos = 
                new Vector3(UnityEngine.Random.Range(_spawnAreaMin.x, _spawnAreaMax.x),
                UnityEngine.Random.Range(_spawnAreaMin.y, _spawnAreaMax.y), 0);

            foreach (var healthCrystal in _healthCrystals)
            {
                if (Vector3.Distance(healthCrystalPos, healthCrystal.transform.position) < 
                    _minDistBetweeHealthCrystal)
                {
                    valid = false;
                    break;
                }
            }

            if (valid)
            {
                return healthCrystalPos;
            }

            attemps++;
        }

        return new Vector3(UnityEngine.Random.Range(_spawnAreaMin.x, _spawnAreaMax.x),
                UnityEngine.Random.Range(_spawnAreaMin.y, _spawnAreaMax.y), 0);
    }

    private void BossAttack()
    {
        switch (_typeBoss)
        {
            case TypeBoss.Skeletonus:
                int typeSpecialAttackSkeletonus = UnityEngine.Random.Range(0, 3);
                _isSpecialAttacking = true;
                if (typeSpecialAttackSkeletonus == 0)
                {
                    LightingAttack();
                }
                else if (typeSpecialAttackSkeletonus == 1)
                {
                    RecoveryAttack();
                }
                else
                {
                    HealingAttack();
                }
                _nextSpecialAttackTime = Time.time + _specialAttackRate;
                break;
            case TypeBoss.Vedmus:
                if (_enemyEntity.BossState() == 2)
                {
                    int typeSpecialAttackVedmus = UnityEngine.Random.Range(0, 2);
                    _isSpecialAttacking = true;
                    if (typeSpecialAttackVedmus == 0)
                    {
                        LightingAttack();
                    }
                    else
                    {
                        HealingAttack();
                    }
                    _nextSpecialAttackTime = Time.time + _specialAttackRate;
                }
                break;
        }
    }

    private void AttackingTarget()
    {
        if (Time.time > _nextAttackTime)
        {
            _nextAttackTime = Time.time + _attackingRate;

            OnEnemyAttacking?.Invoke(this, EventArgs.Empty);
        }
    }

    private void Roaming()
    {
        _startingPosition = transform.position;
        _roamPosition = GetRoamingPosition();
        _navMeshAgent.SetDestination(_roamPosition);
    }

    private void MovementDirectionHandler()
    {
        if (Time.time > _nextChecDirectionTime)
        {
            if (IsRunning())
            {
                ChangeFacingDirection(_lastPosition, transform.position);
            }
            else if (_currentState == State.Attacking)
            {
                ChangeFacingDirection(transform.position, Player.Instance.transform.position);
            }

            _lastPosition = transform.position;
            _nextChecDirectionTime = Time.time + 0.1f;
        }
    }

    private void ChangeFacingDirection(Vector3 startPoint,  Vector3 endPoint)
    {
        if (startPoint.x > endPoint.x)
        {
            transform.rotation = Quaternion.Euler(0, -180, 0);
        }
        else
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }

    private IEnumerator RoamingState()
    {
        yield return new WaitForSeconds(1);
        _isSpecialAttacking = false;
        _currentState = State.Roaming;
    }
}
