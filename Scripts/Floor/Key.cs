using UnityEngine;

public class Key : MonoBehaviour
{
    [SerializeField] private int _typeKey;
    [SerializeField] private int _increaseKey = 1;

    private bool _isCollected = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.TryGetComponent(out Player player) && !_isCollected)
        {
            if (_typeKey == 1)
            {
                Player.Instance.IncresePlayerBrakeKey(_increaseKey);
            }
            else
            {
                Player.Instance.IncreasePlayerKey(_increaseKey);
            }

            SoundManager.Instance.PlaySFX("GetKey", transform.position);

            _isCollected = true;
            Destroy(gameObject);
        }
    }
}
