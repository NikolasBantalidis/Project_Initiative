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
    private LayerMask mask = 6;
    private bool haveIClicked = false;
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
        bool didIHit = Physics.Raycast(ray, out hit, mask);
        if (didIHit && haveIClicked)
        {
           gameObject.transform.position = Vector3.MoveTowards(gameObject.transform.position,hit.point,speed*Time.deltaTime);
           // rb.MovePosition(hit.point);
           Debug.Log($"hit point position is : {hit.point}");
        }
    }

    private void OnMouseMovementClick()
    {
      haveIClicked = true;
    }

    #endregion
}
