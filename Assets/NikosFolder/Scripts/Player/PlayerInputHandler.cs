using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    [SerializeField] private InputActionReference moveAction; // Pont and click player movement
    [SerializeField] private InputActionReference panAction; //Camera Movement
    [SerializeField] private InputActionReference toggleAction;


    [SerializeField] private InputActionReference rotateButtonAction; //The button for the rotate
    [SerializeField] private InputActionReference rotateDeltaAction; // The actual rotating
    [SerializeField] private InputActionReference zoomAction; //zooming in and out action

    public event Action ClickToMoveInstatiated;
    public event Action CameraToggleInstantiated;
    public event System.Action PauseMenuInstantiated;

    public Vector2 PanInput() => panAction.action.ReadValue<Vector2>();
    public bool IsRotatePressed() => rotateButtonAction != null && rotateButtonAction.action.IsPressed();
    public float RotationInput() => rotateDeltaAction != null ? rotateDeltaAction.action.ReadValue<Vector2>().x : 0f; 
    public float ZoomInput() => zoomAction != null ? zoomAction.action.ReadValue<Vector2>().y : 0f;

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
        moveAction?.action.Enable();
        panAction?.action.Enable();
        toggleAction?.action.Enable();
        rotateButtonAction?.action.Enable();
        rotateDeltaAction?.action.Enable();
        zoomAction?.action.Enable();
    }

    private void DisableActions()
    {
        UnsubscribeCallbacks();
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

    //private void Update()
    //{
    //    if (moveAction != null && moveAction.action.WasPerformedThisFrame())
    //    {
    //        bool isPointerOverUI = false;

    //        if (EventSystem.current != null)
    //        {
    //            isPointerOverUI = EventSystem.current.IsPointerOverGameObject();
    //        }
    //        if (!isPointerOverUI)
    //        {
    //            ClickToMoveInstatiated?.Invoke();
    //        }
    //    }
    //}

    private void OnMove(InputAction.CallbackContext context)
    {
        if (context.ReadValueAsButton()) ClickToMoveInstatiated?.Invoke();
    }

    public void OnCameraToggle(InputAction.CallbackContext context)
    {
        if (context.ReadValueAsButton()) CameraToggleInstantiated?.Invoke();
    }
    public void OnPauseInput(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            PauseMenuInstantiated?.Invoke();
        }
    }
}
