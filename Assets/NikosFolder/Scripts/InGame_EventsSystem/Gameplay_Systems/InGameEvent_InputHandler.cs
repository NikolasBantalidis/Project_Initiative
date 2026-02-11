using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InGameEvent_InputHandler : MonoBehaviour
{
    [Header("Gameplay Input Action References")]
    [SerializeField] private InputActionReference turnBaseModeStart;
    [SerializeField] private InputActionReference turnBaseModeEnd;

    public event Action ButtonStartPressed;
    public event Action ButtonEndPressed;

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
        turnBaseModeStart.action.Enable();
    }

    private void DisableAction()
    {
        turnBaseModeStart.action.Disable();
    }

    #endregion


    #region Subscribe & Unscribe Callbacks

    private void SubscribeCallbacks()
    {
        turnBaseModeStart.action.performed += OnButtonStartPressed;
        turnBaseModeEnd.action.performed += OnButtonEndPressed;
    }

    private void UnsubscribeCallbacks()
    {
        turnBaseModeStart.action.performed -= OnButtonStartPressed;  
        turnBaseModeEnd.action.performed -= OnButtonEndPressed;
    }

    #endregion


    private void OnButtonStartPressed(InputAction.CallbackContext context)
    {
        bool pressed = context.ReadValueAsButton();
        if(pressed) ButtonStartPressed?.Invoke();
    }

    private void OnButtonEndPressed(InputAction.CallbackContext context)
    {
        bool pressed = context.ReadValueAsButton();
        if(pressed) ButtonEndPressed?.Invoke();
    }
}
