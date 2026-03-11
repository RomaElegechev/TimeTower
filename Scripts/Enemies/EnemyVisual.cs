using System;
using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]

public class EnemyVisual : MonoBehaviour
{
    public event EventHandler OnBossHealing;
    public event EventHandler OnBossRecovery;
    
    [SerializeField] private EnemyAI _enemyAI;
    [SerializeField] private EnemyEntity _enemyEntity;

    private Animator _animator;
    private SpriteRenderer _spriteRender;

    private const string IS_RUNNING = "IsRunning";
    private const string CHASING_SPEED_MULTIPLIER = "ChasingSpeedMultiplier";
    private const string ATTACK = "Attack";
    private const string IS_DIE = "IsDie";
    private const string TAKE_HIT = "TakeHit";
    private const string LIGHTING_ATTACK = "AttackLighting";
    private const string HEALING_ATTACK = "AttackHealing";
    private const string RECOVERY_ATTACK = "AttackRecovery";
    private const string RECOVERY = "Recovery";
    private const string SPECIAL_ATTACK = "SpecialAttack";
    private const string SECOND_STAGE = "SecondStage";

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _spriteRender = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        _enemyAI.OnEnemyAttacking += OnSkeletonAttacking;
        _enemyAI.OnEnemyHealingAttacking += SkeletonBoss_OnEnemyHealingAttacking;
        _enemyAI.OnEnemyLightingAttacking += SkeletonBoss_OnEnemyLightingAttacking;
        _enemyAI.OnEnemyRecoveryAttacking += SkeletonBoss_OnEnemyRecoveryAttacking;

        _enemyEntity.OnDie += OnSkeletonDie;
        _enemyEntity.OnTakeHit += OnSkeletonTakeHit;
        _enemyEntity.OnEnemyRecovery += enemyEntity_OnEnemyRecovery;
        _enemyEntity.OnBossEndFirstState += enemyEntity_OnBossEndFirstState;
    }

    private void Update()
    {
        _animator.SetBool(IS_RUNNING, _enemyAI.IsRunning());
        _animator.SetFloat(CHASING_SPEED_MULTIPLIER, _enemyAI.GetAnimationSpeed());
    }

    private void enemyEntity_OnBossEndFirstState(object sender, EventArgs e)
    {
        _animator.SetTrigger(RECOVERY);
    }

    private void enemyEntity_OnEnemyRecovery(object sender, EventArgs e)
    {
        _animator.SetTrigger(RECOVERY);
        _animator.SetBool(IS_DIE, false);
        _spriteRender.sortingOrder = 0;
    }

    public void FirstState()
    {
        _animator.SetLayerWeight(0, 1);
        _animator.SetLayerWeight(1, 0);
    }

    public void Shoot() => _enemyAI.Shoot();

    public void ShootHealingProjectiale() => _enemyAI.HealthShoot();

    public void SecondShoot() => _enemyAI.SecondShoot();

    public void SpawnCrystals()
    {
        LeanTweenExt.LeanScale(gameObject, new Vector3(1.4f, 1.4f), 0.6f);
        _enemyAI.SpawnHealthCrystals();
    }

    public void StartSecondState()
    {
        _enemyEntity.recoveryHealth();

        _spriteRender.sortingOrder = 0;
        _animator.SetBool(SECOND_STAGE, true);
        _animator.SetLayerWeight(1, 1);
        _animator.SetLayerWeight(0, 0);
    }

    public void Recovery() => BossEvents.Instance.TriggerBossRecovery();

    public void Healing() => BossEvents.Instance.TriggerBossHealing();

    public void PolygonColliderTurnOff() => _enemyEntity.PolygonColliderTurnOff();

    public void PolygonColliderTurnOn() => _enemyEntity.PolygonColliderTurnOn();

    public void EndSpecialAttack() => _animator.SetBool(SPECIAL_ATTACK, false);

    private void SkeletonBoss_OnEnemyRecoveryAttacking(object sender, System.EventArgs e)
    {
        _animator.SetTrigger(RECOVERY_ATTACK);
        _animator.SetBool(SPECIAL_ATTACK, true);
        SoundManager.Instance.PlaySFX("SpecialAttack", transform.position);
    }

    private void SkeletonBoss_OnEnemyLightingAttacking(object sender, System.EventArgs e)
    {
        _animator.SetTrigger(LIGHTING_ATTACK);
        _animator.SetBool(SPECIAL_ATTACK, true);
        SoundManager.Instance.PlaySFX("SpecialAttack", transform.position);
    }

    private void SkeletonBoss_OnEnemyHealingAttacking(object sender, System.EventArgs e)
    {
        _animator.SetTrigger(HEALING_ATTACK);
        _animator.SetBool(SPECIAL_ATTACK, true);
        SoundManager.Instance.PlaySFX("SpecialAttack", transform.position);
    }

    private void OnSkeletonTakeHit(object sender, System.EventArgs e)
    {
        _animator.SetTrigger(TAKE_HIT);
    }

    private void OnSkeletonDie(object sender, System.EventArgs e)
    {
        _spriteRender.sortingOrder = -1;

        _animator.SetBool(IS_DIE, true);
    }

    private void OnSkeletonAttacking(object sender, System.EventArgs e)
    {
        _animator.SetTrigger(ATTACK);
    }

    private void OnDestroy()
    {
        _enemyAI.OnEnemyAttacking -= OnSkeletonAttacking;
    }
}
