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
        
    }

    private void OnDisable()
    {
        
    }
    #endregion

    #region Enable & Disable Actions
    private void EnableActions()
    {

    }

    private void DisableActions()
    {

    }
    #endregion

    #region Subscribe & Unsubscribe Callbacks
    private void SubscribeCallbacks()
    {

    }

    private void UnsubscribeCallbacks()
    {

    }
    #endregion

    private void OnMove(InputAction.CallbackContext context)
    {
        moveValue = context.ReadValue<Vector2>();
        moveChanged?.Invoke(moveValue);
    }
}
