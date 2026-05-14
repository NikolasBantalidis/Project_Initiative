using UnityEngine;
using Unity.Cinemachine;

public class CameraController : MonoBehaviour
{

    [Header("References")]
     private PlayerInputHandler inputHandler;

    [Header("Settings")]
    [SerializeField] private float panSpeed = 10f;
    [SerializeField] private float rotationSpeed = 20f;
    [SerializeField] private float zoomSpeed = 2f;
    [SerializeField] private float minZoom = 5f;
    [SerializeField] private float maxZoom = 30f;

    public PlayerInputHandler CameraControlerInput() => inputHandler;

    public void SetCameraControllerInput(PlayerInputHandler newInputHandler)
    {
        inputHandler = newInputHandler;
    }
    
    
    private void LateUpdate()
    {
        CameraMovement();
    }


    private void CameraMovement()
    {
        if (inputHandler == null) return;
        Vector2 inputDirection = inputHandler.PanInput();
        if(inputDirection == Vector2.zero) return;
            
        Vector3 camForward = Camera.main.transform.forward;
        Vector3 camRight = Camera.main.transform.right;

        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDirection = (camForward*inputDirection.y) + (camRight*inputDirection.x);
        transform.Translate(moveDirection*panSpeed*Time.deltaTime,Space.World);
        
    }
}
