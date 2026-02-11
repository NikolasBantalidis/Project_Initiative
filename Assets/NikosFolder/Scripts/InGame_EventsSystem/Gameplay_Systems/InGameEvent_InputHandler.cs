using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InGameEvent_InputHandler : MonoBehaviour
{
    [Header("Gameplay Input Action References")]
    [SerializeField] private InputActionReference turnBaseMode;
    public event Action ButtonPressed;

    #region Enable & Disable 

    private void OnEnable()
    {
        EnableAction();
        SubscribeCallbacks();
    }

    private void OnDisable()
    {
      DisableAction();
      UnsubscribeCallbacks();
    }

    #endregion

    #region Enable & Disable Actions

    private void EnableAction()
    {
        turnBaseMode.action.Enable();
    }

    private void DisableAction()
    {
        turnBaseMode.action.Disable();
    }

    #endregion


    #region Subscribe & Unscribe Callbacks

    private void SubscribeCallbacks()
    {
        turnBaseMode.action.performed += OnButtonPressed;
    }

    private void UnsubscribeCallbacks()
    {
        turnBaseMode.action.performed -= OnButtonPressed;   
    }

    #endregion


    private void OnButtonPressed(InputAction.CallbackContext context)
    {
        bool pressed = context.ReadValueAsButton();
        if(pressed) ButtonPressed?.Invoke();
    }

}
