using UnityEngine;
using Unity.Cinemachine;

public class CameraController : MonoBehaviour
{

    #region Private Variables
    [Header("References")]
     private PlayerInputHandler inputHandler;
    [SerializeField] private CinemachineFollow lockedCameraFollow;
    [SerializeField] private CinemachineFollow freeLookCameraFollow;

    [Header("Settings")]
    [SerializeField] private float panSpeed = 10f;
    [SerializeField] private float rotationSpeed = 20f;
    [SerializeField] private float zoomSpeed = 2f;
    [SerializeField] private float minZoom = 5f;
    [SerializeField] private float maxZoom = 30f;
    #endregion

    #region Public Getters & Setters
    public PlayerInputHandler CameraControlerInput() => inputHandler;

    public void SetCameraControllerInput(PlayerInputHandler newInputHandler)
    {
        inputHandler = newInputHandler;
    }
    #endregion


    private void LateUpdate()
    {
        if(inputHandler == null) return;
        CameraMovement();
        CameraZoomAndRotate();
    }

    #region Methods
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

    private void CameraZoomAndRotate()
    {
        float zoomDelta = inputHandler.ZoomInput();
       float rotateDelta = inputHandler.IsRotatePressed() ? inputHandler.RotationInput() : 0f;


        if (inputHandler.IsRotatePressed())
        {
            rotateDelta = inputHandler.RotationInput();
        }
        ApplyModifications(lockedCameraFollow,zoomDelta,rotateDelta);
        ApplyModifications(freeLookCameraFollow,zoomDelta,rotateDelta);
    }

    private void ApplyModifications(CinemachineFollow followComponent, float zoomDelta, float rotateDelta)
    {
        if(followComponent == null) return;

        Vector3 offSet = followComponent.FollowOffset;

        if(zoomDelta != 0f)
        {
            float zoomDir = Mathf.Sign(zoomDelta) * -1f;
            offSet += offSet.normalized * zoomDir * zoomSpeed;

            if(offSet.magnitude < minZoom)
            {
                offSet = offSet.normalized * minZoom;
            }
            if(offSet.magnitude > maxZoom)
            {
                offSet = offSet.normalized * maxZoom;
            }
        }
        if(rotateDelta != 0f)
        {
            float angle = rotateDelta * rotationSpeed;
            offSet = Quaternion.Euler(0f, angle, 0f) * offSet;
        }

        followComponent.FollowOffset = offSet;
    }

    public void CameraRotationReset()
    {
        Vector3 defaultOffset = new Vector3(0,10,-8);

        if (lockedCameraFollow != null)
        {
            lockedCameraFollow.FollowOffset = defaultOffset;
        }

        if (freeLookCameraFollow != null)
        {
            freeLookCameraFollow.FollowOffset = defaultOffset;
        }
    }
    #endregion
}
