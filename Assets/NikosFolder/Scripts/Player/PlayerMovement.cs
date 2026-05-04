using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.AI;

public class PlayerMovement : MonoBehaviour
{
    #region SerializeFields private
    [SerializeField] private HeroActor myHeroActor;
    [SerializeField] private PlayerInputHandler inputHandler;
    [SerializeField] private NavMeshAgent agent;
    [SerializeField] private Camera cam;
    [SerializeField] private LayerMask tileMask;
    [SerializeField] private float rayDistance = 200f;
 
    [SerializeField] private float destinationYOffset = 0f;
    #endregion

    private void Awake()
    {
        if (cam == null) cam = Camera.main;
        if (agent == null) agent = GetComponent<NavMeshAgent>();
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
        agent.SetDestination(destination);
    }

    #endregion
}
