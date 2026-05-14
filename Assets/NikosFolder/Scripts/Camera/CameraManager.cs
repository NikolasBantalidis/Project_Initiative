using Unity.Cinemachine;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [Header("Cinemachine Cameras")]
    [SerializeField] private CinemachineCamera lockedCamera;
    [SerializeField] private CinemachineCamera freeLookCamera;

    [Header("References")]
    [SerializeField] private Transform wasdCameraTarget;
    [SerializeField] private CameraController cameraController;

    private bool isCameraLocked = true;
    private HeroActor currentActiveHero;
    private PlayerInputHandler currentInputHandler;

    public void CameraToggle()
    {
        if (isCameraLocked) UnlockCamera();
        else CameraLock();
    }

    public void StartTurn(HeroActor newActiveHero)
    {
        if (currentInputHandler != null)
        {
            currentInputHandler.CameraToggleInstantiated -= CameraToggle;
        }

        currentActiveHero = newActiveHero;
        currentInputHandler = currentActiveHero.GetPlayerInputHandler();
        lockedCamera.Target.TrackingTarget = currentActiveHero.transform;
        cameraController.SetCameraControllerInput(currentActiveHero.GetPlayerInputHandler());
        if (currentInputHandler != null)
        {
            currentInputHandler.CameraToggleInstantiated += CameraToggle;
            cameraController.SetCameraControllerInput(currentInputHandler);
        }
        wasdCameraTarget.position = currentActiveHero.transform.position;
        CameraLock(); 
    }

    private void CameraLock()
    {
        isCameraLocked = true;
        lockedCamera.Priority = 10;
        freeLookCamera.Priority = 0;
        if (cameraController != null)
        {
            cameraController.CameraRotationReset();
        }
    }

    private void UnlockCamera()
    {
        isCameraLocked = false;


        if (currentActiveHero != null)
        {
            wasdCameraTarget.position = currentActiveHero.transform.position;
        }

        lockedCamera.Priority = 0;
        freeLookCamera.Priority = 10;
    }



}
