using System.Collections;
using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Rigidbody2D))]

public class EnemyProjectial : MonoBehaviour
{
    [SerializeField] private bool _isBossProjectiale;
    [SerializeField] private float _projectialeTime = 3f;
    [SerializeField] private float _friendProjectialeTime = 0.2f;

    private CircleCollider2D _circleCollider;
    private SpriteRenderer _sptireRenderer;
    private Rigidbody2D _rb;

    private float _projectialDamage;

    private bool _friendProjectiale = false;

    private void Awake()
    {
        _circleCollider = GetComponent<CircleCollider2D>();
        _sptireRenderer = GetComponent<SpriteRenderer>();
        _rb = GetComponent<Rigidbody2D>();
    }

    public void Setup(float projectialDamage, float projectialTime)
    {
        _projectialDamage = projectialDamage;

        StartCoroutine(TimeToDestroy());
    }

    public void BreakProjectiale()
    {
        _friendProjectiale = true;
        _rb.Sleep();
        _sptireRenderer.color = Color.red;

        _circleCollider.enabled = true;
        _circleCollider.radius = 1 * Mathf.Pow(1.4f, BossEvents.Instance.GetCountItem(TypeItem.BrakeProjectile) - 1);
        
        StopAllCoroutines();
        StartCoroutine(DestroyFriendProjectiale());
    }

    public bool IsBossProjectiale() => _isBossProjectiale;



    private IEnumerator TimeToDestroy()
    {
        yield return new WaitForSeconds(_projectialeTime);
        Destroy(gameObject);
    }

    private IEnumerator DestroyFriendProjectiale()
    {
        yield return new WaitForSeconds((float)(_friendProjectialeTime 
            + Mathf.Max(0, (float)(0.05 * (BossEvents.Instance.GetCountItem(TypeItem.BrakeProjectile) - 1)))));

        Destroy(gameObject);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.transform.TryGetComponent(out Player player) && !Player.Instance.IsDashing() 
            && !_friendProjectiale)
        {
            player.TakeDamage(transform, _projectialDamage);
            Destroy(gameObject);
        }

        if (collision.transform.TryGetComponent(out EnemyEntity enemy) && _friendProjectiale
            && !_isBossProjectiale)
        {
            enemy.TakeDamage(_projectialDamage / 2);
        }
    }

    private void OnDestroy()
    {
        if (UnityEngine.Random.Range(0.01f, 101f) <= 
            BossEvents.Instance.GetValueItem(TypeItem.BreakToProjectiale)
            * BossEvents.Instance.GetCountItem(TypeItem.BreakToProjectiale))
        {
            Sword.Instance.RestoreChargeProjectiale(1);
        }
    }
}
