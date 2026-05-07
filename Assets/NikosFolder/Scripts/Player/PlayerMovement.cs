using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.AI;

public class PlayerMovement : MonoBehaviour
{
    #region Private Variables
    [SerializeField] private HeroActor myHeroActor;
    [SerializeField] private PlayerInputHandler inputHandler;
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Camera cam;
    [SerializeField] private LayerMask tileMask;
    [SerializeField] private float rayDistance = 200f;
    private float heroDistanceSpeed;
    private NavMeshPath navMeshPath;
    
 
    [SerializeField] private float destinationYOffset = 0f;
    #endregion

    private void Awake()
    {
        if (cam == null) cam = Camera.main;
        if (agent == null) agent = GetComponent<NavMeshAgent>();

        navMeshPath = new NavMeshPath();
    }

    private void Start()
    {
        heroDistanceSpeed = myHeroActor.GetHeroData().GetHeroTotalMovementSpeed();
    }

    private void OnEnable()
    {
        if (inputHandler != null)
        {
            inputHandler.clickToMoveInstatiated += OnClickToMove;
        }
    }

    private void OnDisable()
    {
        if (inputHandler != null)
        {
            inputHandler.clickToMoveInstatiated -= OnClickToMove;
        }
    }
    #region Methods
    private void OnClickToMove()
    {
        if (!TurnManager.Instance.IsItMyTurn(myHeroActor))
        {
            return;
        }
        if (cam == null || agent == null || Mouse.current == null) return;
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = cam.ScreenPointToRay(new Vector3(mousePos.x, mousePos.y, 0f));
        RaycastHit hit;
        bool didHit = Physics.Raycast(ray, out hit, rayDistance, tileMask);

        if (!didHit) return;
        
        Vector3 destination = hit.point + Vector3.up * destinationYOffset;
        CalculatePathLength(destination);
        MoveAsFarAsPossible();
    }


    //Straigh line "strings" calculations (Euclidean Distance) that from one start position to another end position
    //It calculates distance in case of objects that are placed inside the area.
    private float CalculatePathLength(Vector3 targetPosition)
    {
        if (agent.CalculatePath(targetPosition, navMeshPath))
        {
            float totalDistance = 0f;

            for(int i =0; i<navMeshPath.corners.Length - 1; i++)
            {
                totalDistance += Vector3.Distance(navMeshPath.corners[i], navMeshPath.corners[i+1]);  //I think of it like a brick is placed in the middle of a string line and it measures (the brick) the extra pivot points he has to take to reach the end destination
            }
          return totalDistance;
        }

        return Mathf.Infinity;
    }


    private void MoveAsFarAsPossible()
    {
        float remainingMovement = heroDistanceSpeed;
        Vector3 finalDestination = transform.position;

        for(int i = 0; i < navMeshPath.corners.Length - 1; i++)
        {
            Vector3 currentCorner = navMeshPath.corners[i];
            Vector3 nextCorner = navMeshPath.corners[i+1];  

            float distanceNextToCorner = Vector3.Distance(currentCorner, nextCorner);

            if(remainingMovement >= distanceNextToCorner)
            {
                remainingMovement -= distanceNextToCorner;
                finalDestination = nextCorner;
            }
            else
            {
                Vector3 direction = (nextCorner-currentCorner).normalized;
                finalDestination = currentCorner + (direction*remainingMovement);
                remainingMovement = 0;
                break;
            }
        }
        float movementUsed = heroDistanceSpeed - remainingMovement;
        heroDistanceSpeed -= movementUsed;
        agent.SetDestination(finalDestination);
    }

    #endregion
}
