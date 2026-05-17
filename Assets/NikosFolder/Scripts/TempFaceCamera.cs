using UnityEngine;

public class TempFaceCamera : MonoBehaviour
{
   private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void LateUpdate()
    {
        if(mainCamera != null)
        {
            transform.forward = mainCamera.transform.forward;
        }
    }
}
