using UnityEngine;

[RequireComponent(typeof(Animator))]

public class SwordSlashAnimation : MonoBehaviour
{
    private Animator _animator;

    private const string ATTACK = "Attack";

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    private void Start()
    {
        Sword.Instance.OnSwordSwing += Sword_OnSwordSwing;
    }

    private void Sword_OnSwordSwing(object sender, System.EventArgs e)
    {
        _animator.SetTrigger(ATTACK);
    }
}
