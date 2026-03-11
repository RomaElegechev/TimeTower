using UnityEngine;

public class Sphere : MonoBehaviour
{
    [SerializeField] private int _typeSphere;
    [SerializeField] private float _sphereTime;

    private bool _isClose = false;

    private void Start()
    {
        GameInput.Instance.OnPlayerSelect += GameInput_OnPlayerSelect;
    }

    private void SphereUse()
    {
        if (_typeSphere == 1)
        {
            Player.Instance.SphereDamage(_sphereTime);
        }
        else if (_typeSphere == 2)
        {
            Player.Instance.SphereHealth(_sphereTime);
        }
        else
        {
            Player.Instance.SphereLucky(_sphereTime);
        }

        SoundManager.Instance.PlaySFX("UseSphere", transform.position);

        Destroy(gameObject);
    }

    private void GameInput_OnPlayerSelect(object sender, System.EventArgs e)
    {
        if (_isClose)
        {
            SphereUse();
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Player player))
        {
            _isClose = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Player player))
        {
            _isClose = false;
        }
    }
}
