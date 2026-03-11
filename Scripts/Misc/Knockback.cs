using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]

public class Knockback : MonoBehaviour
{
    [SerializeField] private float _knockBackForce;
    [SerializeField] private float _knockBackTimerMax;

    private Rigidbody2D _rb;

    private float _knockBackTimer;

    public bool IsKnockBack { get; private set; }

    private void Awake()
    {
        IsKnockBack = false;
        _rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        _knockBackTimer -= Time.deltaTime;

        if (_knockBackTimer < 0)
        {
            StopKnockBack();
        }
    }

    public void GetKnockBack(Transform damageSource)
    {
        IsKnockBack = true;
        _knockBackTimer = _knockBackTimerMax;
        Vector2 difference = (transform.position - damageSource.position).normalized * _knockBackForce;
        _rb.AddForce(difference, ForceMode2D.Impulse);
    }

    public void StopKnockBack()
    {
        _rb.linearVelocity = Vector2.zero;
        IsKnockBack = false;
    }
}
