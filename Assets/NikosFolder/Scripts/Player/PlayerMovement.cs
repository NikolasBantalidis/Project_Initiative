using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.AI;

public class PlayerMovement : MonoBehaviour
{
    #region SerializeFields private
    [SerializeField] private PlayerInputHandler inputHandler;
    [SerializeField] private float speed;
   [SerializeField] private NavMeshAgent agent;
    #endregion

    #region Private variables
    private Rigidbody rb;
    private Camera cam;
    private Vector2 moveInput;
    private Vector3 startPosition;
    private LayerMask mask = 6;
    private bool haveIClicked = false;
    private Ray ray;
    private bool didIHit;
    #endregion

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.interpolation = RigidbodyInterpolation.Extrapolate;
        cam = Camera.main;
         mask = LayerMask.GetMask("Ground");
    }

    private void OnEnable()
    {
        inputHandler.clickToMoveInstatiated += OnMouseMovementClick;
        Debug.Log("I am getting enabled on Player Movement");
    }

    private void OnDisable()
    {
        inputHandler.clickToMoveInstatiated -= OnMouseMovementClick;
    }

    private void Start()
    {
        
    }

    private void FixedUpdate()
    {
      RayCastHitChecker();
    }



    #region Base Movement


    private void RayCastHitChecker()
    {
        if (haveIClicked) 
        { 
            ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
            RaycastHit hit;
            didIHit = Physics.Raycast(ray, out hit,mask);
            if(didIHit)
            {
                agent.SetDestination(hit.point);
                haveIClicked = false; 
                return;
            }
        }
       
      
    }

    private void OnMouseMovementClick()
    {
      haveIClicked = true;
        Debug.Log("OnMouseMovementClick has been called");
    }

    #endregion
}
