using UnityEngine;

[RequireComponent(typeof(Animator))]

public class SwordAnimation : MonoBehaviour
{
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;

    private const string ATTACK = "Attack";

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        Sword.Instance.OnSwordSwing += Sword_OnSwordSwing;
    }

    private void Update()
    {
        if (Sword.Instance.CanDoubleDamage())
        {
            _spriteRenderer.color = Color.red;
        }
        else
        {
            _spriteRenderer.color = Color.white;
        }
    }

    public void AttackEnd() => Sword.Instance.ColliderTurnOff();

    private void Sword_OnSwordSwing(object sender, System.EventArgs e)
    {
        _animator.SetTrigger(ATTACK);
    }
}
