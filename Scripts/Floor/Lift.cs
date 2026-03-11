using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(SpriteRenderer))]

public class Lift : MonoBehaviour
{
    [SerializeField] private Sprite _liftOffImage;
    [SerializeField] private Sprite _liftOnImage;

    [SerializeField] private Text _liftText;
    [SerializeField] private Canvas _liftTextCanvas;

    [SerializeField] private TMP_Text _liftNumberText;

    private SpriteRenderer _spriteRender;

    public Action OnElevatorUsed;

    private bool _isClose;

    private void Awake()
    {
        _spriteRender = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        GameInput.Instance.OnPlayerSelect += GameInput_OnPlayerSelect;

        FloorManager.Instance.OnFloorStarted += FloorManager_OnFloorStarted;
        FloorManager.Instance.OnFloorCompleted += FloorManager_OnFloorCompleted;

        SetupWorldUI();
    }

    private void FloorManager_OnFloorCompleted(object sender, int e)
    {
        _liftText.text = "Use lift (Select E)";
        _spriteRender.sprite = _liftOnImage;
    }

    private void FloorManager_OnFloorStarted(object sender, int e)
    {
        _spriteRender.sprite = _liftOffImage;

        _liftText.text = "Lift Off";
        _liftNumberText.text = e.ToString();
    }

    private void SetupWorldUI()
    {
        _liftTextCanvas.renderMode = RenderMode.WorldSpace;
        _liftTextCanvas.worldCamera = Camera.main;

        RectTransform canvasRect = _liftTextCanvas.GetComponent<RectTransform>();
        canvasRect.position = transform.position + new Vector3(0.15f, 3.1f, 0);
        canvasRect.localScale = Vector3.one * 0.01f;
    }

    private void GameInput_OnPlayerSelect(object sender, EventArgs e)
    {
        if (FloorManager.Instance.FloorCompleted() && _isClose)
        {
            OnElevatorUsed?.Invoke();
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.transform.TryGetComponent(out Player player))
        {
            _isClose = true;
            _liftText.gameObject.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.transform.TryGetComponent(out Player player))
        {
            _isClose = false;
            _liftText.gameObject.SetActive(false);
        }
    }
}
