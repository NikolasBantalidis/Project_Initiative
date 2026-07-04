using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class PlayerMovement : MonoBehaviour
{
    #region Private Variables
    [SerializeField] private HeroActor myHeroActor;
    [SerializeField] private PlayerInputHandler inputHandler;
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Camera cam;
    [SerializeField] private LayerMask tileMask;
    [SerializeField] private LayerMask uiMask;
    [SerializeField] private float rayDistance = 200f;
    [SerializeField] private PathVisualizer pathVisualizer;

    private float currentMovement;
   [SerializeField] private float maximumMovement;
    private NavMeshPath navMeshPath;
    private bool amICurrentlyMoving;
    
 
    [SerializeField] private float destinationYOffset = 0f;

    public event System.Action<float, float> OnMovementChange;
    private float totalDistanceWalkedThisTurn = 0f;
    #endregion

    private void Awake()
    {
        if (cam == null) cam = Camera.main;
        if (agent == null) agent = GetComponent<NavMeshAgent>();

        navMeshPath = new NavMeshPath();
    }

    private void Start()
    {
        maximumMovement = myHeroActor.GetHeroData().GetHeroTotalMovementSpeed();
        currentMovement = maximumMovement;
        amICurrentlyMoving = false;
    }

    private void OnEnable()
    {
        if (inputHandler != null)
        {
            inputHandler.ClickToMoveInstatiated += OnClickToMove;
        }
    }

    private void OnDisable()
    {
        if (inputHandler != null)
        {
            inputHandler.ClickToMoveInstatiated -= OnClickToMove;
        }
    }
    #region Methods

    private void OnClickToMove()
    {
        if(amICurrentlyMoving) return;
        if (!TurnManager.Instance.IsItMyTurn(myHeroActor)) return;
        if (cam == null || agent == null || Mouse.current == null) return;
        if (currentMovement <= 0.05f) return;
        if (CombatHandler.Instance != null && CombatHandler.Instance.HasQueuedAbility())
        {
            Debug.Log("Movement blocked! You are currently aiming an ability.");
            return;
        }

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = cam.ScreenPointToRay(new Vector3(mousePos.x, mousePos.y, 0f));
        RaycastHit hit;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            Debug.Log("<color=red>Movement blocked: Clicked on UI.</color>");
            return;
        }
        bool didHit = Physics.Raycast(ray, out hit, rayDistance, tileMask);
        if (!didHit) return;
        Vector3 destination = hit.point + Vector3.up * destinationYOffset;
        MoveAsFarAsPossible(destination);
    }

    
    //Straigh line "strings" calculations (Euclidean Distance) that from one start position to another end position
    //It calculates distance in case of objects that are placed inside the area.
    //Walks along the calculated path and forces the hero to stop exactly when their movement speed hits zero.
    private void MoveAsFarAsPossible(Vector3 clickDestination)
    {
        if (!agent.CalculatePath(clickDestination, navMeshPath)) return;
        float pathDistance = 0f;
        for (int i = 0; i < navMeshPath.corners.Length - 1; i++)
        {
            pathDistance += Vector3.Distance(navMeshPath.corners[i], navMeshPath.corners[i + 1]);
        }

        Vector3 finalDestination = clickDestination;
        float actualMovementCost = pathDistance;
        if (pathDistance > currentMovement)
        {
            float distanceChecked = 0f;
            for (int i = 0; i < navMeshPath.corners.Length - 1; i++)
            {
                Vector3 start = navMeshPath.corners[i];
                Vector3 end = navMeshPath.corners[i + 1];
                float segmentDist = Vector3.Distance(start, end);

                if (distanceChecked + segmentDist >= currentMovement)
                {
                    float leftover = currentMovement - distanceChecked;
                    Vector3 direction = (end - start).normalized;
                    finalDestination = start + (direction * leftover);
                    actualMovementCost = currentMovement;
                    break;
                }
                distanceChecked += segmentDist;
            }
        }
        currentMovement -= actualMovementCost;
        agent.SetDestination(finalDestination);
        amICurrentlyMoving = true;

        if (myHeroActor != null && myHeroActor.GetHeroAnimatorManager() != null)
        {
            myHeroActor.GetHeroAnimatorManager().SetRunning(true);
        }

        if (pathVisualizer != null) pathVisualizer.StartDrawingPath();

        StartCoroutine(WaitForArrival());
    }

    //Method that gets called on heroActor so it can refill the movementSpeed at the begining of the turn
    public void RefillMovementSpeed()
    {
        currentMovement = maximumMovement;
        totalDistanceWalkedThisTurn = 0f;
        OnMovementChange?.Invoke(totalDistanceWalkedThisTurn, maximumMovement);

    }

    //IEnumerator used so i dont have a whole update checking if agent arrived at destination so it can unlock the mouse click 
    private IEnumerator WaitForArrival()
    {
        yield return new WaitUntil(() => !agent.pathPending);
        Vector3 lastPos = transform.position;
        while (true)
        {
            float distThisFrame = Vector3.Distance(transform.position, lastPos);
            if (distThisFrame > 0.001f)
            {
                totalDistanceWalkedThisTurn += distThisFrame;
                OnMovementChange?.Invoke(totalDistanceWalkedThisTurn, maximumMovement);
                lastPos = transform.position;
            }
            if (!agent.isActiveAndEnabled || !agent.isOnNavMesh)
            {
                break;
            }
            if (agent.remainingDistance <= agent.stoppingDistance)
            {
                break;
            }
            if (agent.velocity.sqrMagnitude < 0.01f)
            {
                yield return new WaitForSeconds(0.2f);
                if (agent.isActiveAndEnabled && agent.isOnNavMesh && agent.velocity.sqrMagnitude < 0.01f)
                {
                    agent.ResetPath();
                    break;
                }
            }
            yield return null;
    }
            yield return new WaitUntil(() => agent.remainingDistance <= agent.stoppingDistance);
        agent.velocity = Vector3.zero;
        amICurrentlyMoving = false;
        myHeroActor.GetHeroAnimatorManager().SetRunning(false);
        float trueDistanceUsed = maximumMovement - currentMovement;
        totalDistanceWalkedThisTurn = trueDistanceUsed;
        OnMovementChange?.Invoke(totalDistanceWalkedThisTurn,maximumMovement);
        if (pathVisualizer != null) pathVisualizer.StopDrawingPath();
    }
   // Instantly stops the character from moving and cancels any active pathfinding.
    public void ForceStopMovement()
    {
      
        StopAllCoroutines();
        amICurrentlyMoving = false;
        if (pathVisualizer != null) pathVisualizer.StopDrawingPath();
        if (myHeroActor != null && myHeroActor.GetHeroAnimatorManager() != null)
        {
            myHeroActor.GetHeroAnimatorManager().SetRunning(false);
        }
        if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            agent.velocity = Vector3.zero;
            agent.ResetPath();
        }
    }
    #endregion
}
