using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputAction rightClickAction; 
    [SerializeField] private Camera playerCamera;

    [Header("Movement")]
    [SerializeField] private float speed = 6f;
    [SerializeField] private float rotationSpeed = 12f;
    [SerializeField] private float stopDistance = 0.2f;

    [Header("Navigation")]
    [SerializeField] private NavMeshAgent agent;


    [Header("Raycast")]
    [SerializeField] private LayerMask groundMask;   // Set to Ground layer only
    [SerializeField] private float rayDistance = 500f;

    private Vector3 targetPosition;
    private bool hasTarget;

    private void OnEnable()
    {
        rightClickAction.Enable();
        rightClickAction.performed += OnRightClick;
    }

    private void OnDisable()
    {
        rightClickAction.performed -= OnRightClick;
        rightClickAction.Disable();
    }

    private void OnRightClick(InputAction.CallbackContext context)
    {
        Ray ray = GetMouseRay();

        Vector3 groundPoint;
        if (!TryGetGroundPointBehindObjects(ray, out groundPoint))
            return;

        Vector3 navPoint;
        if (!TryGetNearestPointOnNavMesh(groundPoint, out navPoint))
            return;

        NavMeshPath path = new NavMeshPath();
        bool pathFound = NavMesh.CalculatePath(agent.transform.position, navPoint, NavMesh.AllAreas, path);

        if (!pathFound || path.status != NavMeshPathStatus.PathComplete)
            return;

        agent.SetPath(path);

        targetPosition = navPoint;
        hasTarget = true;
    }

    private Ray GetMouseRay()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        return playerCamera.ScreenPointToRay(mousePosition);
    }

    private bool TryGetGroundPointBehindObjects(Ray ray, out Vector3 groundPoint)
    {
        groundPoint = Vector3.zero;

        RaycastHit[] hits = Physics.RaycastAll(ray, rayDistance, ~0, QueryTriggerInteraction.Ignore);
        if (hits == null || hits.Length == 0)
            return false;

        float closestGroundDistance = float.PositiveInfinity;
        bool found = false;

        int i = 0;
        while (i < hits.Length)
        {
            RaycastHit hit = hits[i];

            if (hit.collider != null)
            {
                int hitLayer = hit.collider.gameObject.layer;
                int hitLayerBit = 1 << hitLayer;

                bool isGround = (groundMask.value & hitLayerBit) != 0;

                if (isGround && hit.distance < closestGroundDistance)
                {
                    closestGroundDistance = hit.distance;
                    groundPoint = hit.point;
                    found = true;
                }
            }

            i++;
        }

        return found;
    }

    private bool TryGetNearestPointOnNavMesh(Vector3 point, out Vector3 navPoint)
    {
        navPoint = Vector3.zero;

        NavMeshHit hit;
        bool found = NavMesh.SamplePosition(point, out hit, 2.0f, NavMesh.AllAreas);
        if (!found)
            return false;

        navPoint = hit.position;
        return true;
    }

    private void OnDrawGizmos()
    {
        if (!hasTarget)
            return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(targetPosition, 0.2f);
    }
}


