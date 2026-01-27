using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private PlayerInput playerInput;
    [SerializeField] private Rigidbody rb;
    private float speed = 5f;
    private Vector2 moveInput;

    private void Awake()
    {
       // playerInput = GetComponent<PlayerInput>();
        playerInput = new PlayerInput();
    }

    private void OnEnable()
    {
        playerInput.Player.Enable();
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        moveInput = playerInput.Player.Movement.ReadValue<Vector2>();
        PlayerMove();
    }

    private void PlayerMove()
    {
        Vector3 move = new Vector3(moveInput.x,0,moveInput.y);
        rb.MovePosition(rb.position + move * speed * Time.deltaTime);
        Quaternion targetRotation = Quaternion.LookRotation(move);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, speed*Time.deltaTime);
    }
}
