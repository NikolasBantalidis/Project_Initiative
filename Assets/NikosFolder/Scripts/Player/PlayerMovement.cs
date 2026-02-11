using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    #region SerializeFields private
    [SerializeField] private float speed = 5f;
    [SerializeField] private PlayerInputHandler inputHandler;
    #endregion

    #region Private variables
    private Rigidbody rb;
    private Camera cam;
    private Vector2 moveInput;
    private Vector3 startPosition;
    #endregion

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        cam = Camera.main;
    }

    private void OnEnable()
    {
        
    }

    private void OnDisable()
    {
        
    }

    private void Start()
    {
        
    }

    private void FixedUpdate()
    {
        PlayerOnClickMove();
    }



    #region Base Movement


    private void PlayerOnClickMove()
    {
        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
        RaycastHit hit;
        Vector3 currentVelocity = rb.linearVelocity;
        Vector3 move = new Vector3(moveInput.x * speed, moveInput.y * speed, 0f);
        if (Physics.Raycast(transform.position,transform.TransformDirection(Vector3.forward*-1),out hit, 100f)) 
        {

            rb.linearVelocity = new Vector3(move.x, currentVelocity.y, 0f);
        }
    }

    private void OnMovementValueChanged(Vector2 value)
    {
        moveInput = value;
    }

    #endregion
}
