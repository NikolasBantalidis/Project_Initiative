using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    [SerializeField] private InputActionReference moveAction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    public event Action<Vector2> moveChanged;

    private Vector2 moveValue { get; set; }

    #region OnEnable & OnDisable
    private void OnEnable()
    {
        EnableActions();
        SubscribeCallbacks();
    }

    private void OnDisable()
    {
        DisableActions();
        UnsubscribeCallbacks();
    }
    #endregion

    #region Enable & Disable Actions
    private void EnableActions()
    {
        if (moveAction != null)
        {
            moveAction.action.Enable();
        }
    }

    private void DisableActions()
    {
        if (moveAction != null)
        {
            moveAction.action.Disable();
        }
    }
    #endregion

    #region Subscribe & Unsubscribe Callbacks
    private void SubscribeCallbacks()
    {
        moveAction.action.performed += OnMove;
    }

    private void UnsubscribeCallbacks()
    {
        moveAction.action.performed -= OnMove;
    }
    #endregion

    private void OnMove(InputAction.CallbackContext context)
    {
        bool pressed = context.ReadValueAsButton();
        moveChanged?.Invoke(moveValue);
    }
}
