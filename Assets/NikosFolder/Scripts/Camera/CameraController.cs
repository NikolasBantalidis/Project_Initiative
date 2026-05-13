using UnityEngine;

public class CameraController : MonoBehaviour
{

    [Header("References")]
     private PlayerInputHandler inputHandler;

    [Header("Settings")]
    [SerializeField] private float panSpeed ;

    public PlayerInputHandler CameraControlerInput() => inputHandler;

    public void SetCameraControllerInput(PlayerInputHandler newInputHandler)
    {
        inputHandler = newInputHandler;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    private void LateUpdate()
    {
        CameraMovement();
    }


    private void CameraMovement()
    {
        if (inputHandler == null) return;
        Vector2 inputDirection = inputHandler.PanInput();
        if(inputDirection == Vector2.zero) return;

        Vector3 moveDirection = new Vector3(inputDirection.x,0f,inputDirection.y);
        transform.Translate(moveDirection*panSpeed*Time.deltaTime,Space.World);
        
    }
}
