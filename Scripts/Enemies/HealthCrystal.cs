using System;
using System.Collections;
using UnityEngine;

public class HealthCrystal : MonoBehaviour
{
    public EventHandler<float> OnTakeDamage;
    public EventHandler<GameObject> OnDestroyCrystal;

    [SerializeField] private Animator _animator;
    [SerializeField] private BoxCollider2D _boxCollider;

    [SerializeField] private SpriteRenderer _minimapIcon;

    private const string DESTROY = "Destroy";

    private float _maxHealth = 10f;
    private float _currentHealth = 10f;

    public void Setup(float health)
    {
        _maxHealth = health;
        _currentHealth = health;

        BossEvents.Instance.OnBossDie += Boss_OnBossDie;
    }

    public void TakeDamage(float damage)
    {
        _currentHealth -= damage;
        OnTakeDamage?.Invoke(this, damage);

        if (_currentHealth <= 0)
        {
            _boxCollider.enabled = false;
            _animator.SetBool(DESTROY, true);
            StartCoroutine(TimeToDestroy());
        }
    }
    
    public void Heal(float percent)
    {
        _currentHealth = Mathf.Min(_maxHealth, _currentHealth + _maxHealth * percent);
    }

    private void Boss_OnBossDie(object sender, EventArgs e)
    {
        _animator.SetBool(DESTROY, true);
        StartCoroutine(TimeToDestroy());
    }

    private IEnumerator TimeToDestroy()
    {
        yield return new WaitForSeconds(2f);
        OnDestroyCrystal?.Invoke(this, gameObject);
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        _minimapIcon.enabled = false;
        BossEvents.Instance.OnBossDie -= Boss_OnBossDie;
    }
}
