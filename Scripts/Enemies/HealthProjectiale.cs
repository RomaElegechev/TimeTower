using System;
using System.Collections;
using UnityEngine;

public class HealthProjectiale : MonoBehaviour
{
    public event EventHandler<float> OnHealBoss;

    [SerializeField] private float _timeToDestroy = 10f;

    [SerializeField] private float _percentHealHealthCrystal = 0.5f;
    [SerializeField] private float _percentHealEnemy = 0.2f;

    private float _health;

    private void Start()
    {
        StartCoroutine(DestroyProjectiale());
    }

    public void Setup(float health)
    {
        _health = health;
    }

    public void TakeDamage(float damage)
    {
        _health -= damage;

        if (_health <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.TryGetComponent(out EnemyEntity enemy) 
            && !(enemy.BossState() == 2))
        {
            print(enemy);
            enemy.Heal(_percentHealEnemy);
        }
        if (collision.transform.TryGetComponent(out HealthCrystal healthCrystal))
        {
            healthCrystal.Heal(_percentHealHealthCrystal);
            OnHealBoss?.Invoke(this, _percentHealHealthCrystal);
            Destroy(gameObject);
        }
    }

    private IEnumerator DestroyProjectiale()
    {
        yield return new WaitForSeconds(_timeToDestroy);

        Destroy(gameObject);
    }
}
