using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    [SerializeField] private InputActionReference moveAction; // Pont and click player movement
    [SerializeField] private InputActionReference panAction; //Camera Movement
    [SerializeField] private InputActionReference toggleAction;
    public event Action ClickToMoveInstatiated;
    public event Action CameraToggleInstantiated;

    private bool toggleRequest;

    public Vector2 PanInput() => panAction.action.ReadValue<Vector2>();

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
        if (moveAction != null) moveAction.action.Enable();
        if (panAction != null) panAction.action.Enable();
        if (toggleAction != null) toggleAction.action.Enable();
    }

    private void DisableActions()
    {
        if (moveAction != null) moveAction.action.Disable();
        if (panAction != null) panAction.action.Disable();
        if (toggleAction != null) toggleAction.action.Disable();
    }
    #endregion

    #region Subscribe & Unsubscribe Callbacks
    private void SubscribeCallbacks()
    {
        moveAction.action.performed += OnMove;
        toggleAction.action.performed += OnCameraToggle;
        
    }

    private void UnsubscribeCallbacks()
    {
        moveAction.action.performed -= OnMove;
        toggleAction.action.performed -= OnCameraToggle;
    }
    #endregion

    private void OnMove(InputAction.CallbackContext context)
    {
        if (context.ReadValueAsButton()) ClickToMoveInstatiated?.Invoke();
    }

    public void OnCameraToggle(InputAction.CallbackContext context)
    {
        if (context.ReadValueAsButton()) CameraToggleInstantiated?.Invoke();
    }
}
