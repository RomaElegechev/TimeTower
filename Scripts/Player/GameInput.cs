using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameInput : MonoBehaviour
{
    public static GameInput Instance { get; private set; }

    public event EventHandler OnPlayerAttack;
    public event EventHandler OnPlayerDash;
    public event EventHandler OnPlayerAltAttack;
    public event EventHandler OnPlayerSelect;
    public event EventHandler OnPlayerInventory;
    public event EventHandler OnPlayerGoal;

    [SerializeField] private float TimeToRestart = 2f;

    private float _timeR;

    private bool _isPressed;

    private PlayerInputActions _playerInputActions;

    private void Awake()
    {
        Instance = this;

        _playerInputActions = new PlayerInputActions();
        _playerInputActions.Enable();

        _playerInputActions.Combat.Attack.started += PlayerAttack_started;
        _playerInputActions.Combat.AltAttack.started += PlayerAltAttack_started;

        _playerInputActions.Player.Dash.started += PlayerDash_started;

        _playerInputActions.Game.Restart.started += Restart_started;
        _playerInputActions.Game.Restart.canceled += Restart_canceled;

        _playerInputActions.Game.Select.started += Select_started;
        _playerInputActions.Game.Pause.started += Pause_started;
        _playerInputActions.Game.Inventory.started += Inventory_started;
        _playerInputActions.Game.Goal.started += Goal_started;
    }

    private void Update()
    {
        if (Time.time - _timeR >= TimeToRestart && _isPressed)
        {
            SceneManager.LoadScene("SampleScene");
        }
    }

    public Vector2 GetMovementVector() => _playerInputActions.Player.Move.ReadValue<Vector2>();

    public Vector3 GetMousePosition() => Mouse.current.position.ReadValue();

    public void DisableMovement() => _playerInputActions.Disable();

    private void Goal_started(InputAction.CallbackContext obj)
    {
        if (Time.timeScale > 0) OnPlayerGoal?.Invoke(this, EventArgs.Empty);
    }

    private void Restart_canceled(InputAction.CallbackContext obj)
    {
        _isPressed = false;
    }

    private void Restart_started(InputAction.CallbackContext obj)
    {
        _timeR = Time.time;
        _isPressed = true;
    }

    private void PlayerAltAttack_started(InputAction.CallbackContext obj)
    {
        if (Time.timeScale > 0) OnPlayerAltAttack?.Invoke(this, EventArgs.Empty);
    }

    private void PlayerAttack_started(InputAction.CallbackContext obj)
    {
        if (Time.timeScale > 0) OnPlayerAttack?.Invoke(this, EventArgs.Empty);
    }

    private void PlayerDash_started(InputAction.CallbackContext obj)
    {
        if (Time.timeScale > 0) OnPlayerDash?.Invoke(this, EventArgs.Empty);
    }

    private void Select_started(InputAction.CallbackContext obj)
    {
        if (Time.timeScale > 0) OnPlayerSelect?.Invoke(this, EventArgs.Empty);
    }

    private void Inventory_started(InputAction.CallbackContext obj)
    {
        OnPlayerInventory?.Invoke(this, EventArgs.Empty);
    }

    private void Pause_started(InputAction.CallbackContext obj)
    {
        Interface.Instance.SetPause();
    }
}
