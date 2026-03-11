using System.Collections;
using UnityEngine;

public class SwordProfectile : MonoBehaviour
{
    private SpriteRenderer _spriteRenderer;

    private float _damage;
    private float _cooldown;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Setup(float damage, float cooldown, Color color)
    {
        _damage = damage;
        _cooldown = cooldown;
        _spriteRenderer.color = color;

        StartCoroutine(TimeDestroy());
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.TryGetComponent(out EnemyEntity enemyEntity))
        {
            enemyEntity.TakeDamage(_damage * Player.Instance.SphereDamageMultiplier());
        }
        if (collision.transform.TryGetComponent(out HealthCrystal healthCrystal))
        {
            healthCrystal.TakeDamage(_damage * Player.Instance.SphereDamageMultiplier());
        }
        if (collision.transform.TryGetComponent(out HealthProjectiale enemyHealthProjectiale))
        {
            enemyHealthProjectiale.TakeDamage(1);
        }
        if (collision.transform.TryGetComponent(out EnemyProjectial enemyProjectial)
            && UnityEngine.Random.Range(0.01f, 101f) <= 
            BossEvents.Instance.GetValueItem(TypeItem.ProjectialeBreakProjectial) 
            * BossEvents.Instance.GetCountItem(TypeItem.ProjectialeBreakProjectial))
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
        }
    }

    private IEnumerator TimeDestroy()
    {
        yield return new WaitForSeconds(_cooldown);
        Destroy(gameObject);
    }
}
