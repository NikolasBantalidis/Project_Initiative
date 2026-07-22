using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class PathVisualizer : MonoBehaviour
{
    [SerializeField] private ParticleSystem pathNodePrefab;
    [SerializeField] private float spacing = 0.5f;
    [SerializeField] private float verticalOffset = 0.5f;
    [SerializeField] private NavMeshAgent agent;
    private Coroutine drawCoroutine;
    private List<ParticleSystem> nodePool = new List<ParticleSystem>();
    private Vector3 lastDestination;
    private Transform poolContainer;

    public void StartDrawingPath()
    {
        StopDrawingPath();
        drawCoroutine = StartCoroutine(DrawPathRoutine());
    }


    public void StopDrawingPath()
    {
        if (drawCoroutine != null)
        {
            StopCoroutine(drawCoroutine);
            drawCoroutine = null;
        }
     
    }


    // This method draws dots along the given NavMeshPath.
    private void DrawDotsAlongPath(NavMeshPath path)
    {
        if (pathNodePrefab == null) return;

        int nodeIndex = 0;
        float distanceSinceLastNode = spacing;

        // We flatten the player's position to easily check if arrows are spawning under their boots
        Vector3 flatPlayerPos = new Vector3(agent.transform.position.x, 0f, agent.transform.position.z);

        for (int i = 0; i < path.corners.Length - 1; i++)
        {
            Vector3 startPoint = path.corners[i];
            Vector3 endPoint = path.corners[i + 1];

            float segmentLength = Vector3.Distance(startPoint, endPoint);
            Vector3 direction = (endPoint - startPoint).normalized;

            float distanceAlongSegment = 0f;

            while (distanceAlongSegment + (spacing - distanceSinceLastNode) <= segmentLength)
            {
                distanceAlongSegment += (spacing - distanceSinceLastNode);
                distanceSinceLastNode = 0f;

                Vector3 targetPosition = startPoint + (direction * distanceAlongSegment);
                Vector3 flatTargetPos = new Vector3(targetPosition.x, 0f, targetPosition.z);
                if (Vector3.Distance(flatPlayerPos, flatTargetPos) < (spacing * 0.8f))
                {
                    continue;
                }

                targetPosition.y += verticalOffset;

                ParticleSystem node = GetOrCreateNode(nodeIndex);
                node.transform.position = targetPosition;

                if (direction != Vector3.zero)
                {
                    node.transform.rotation = Quaternion.LookRotation(direction);
                }

                if (!node.gameObject.activeSelf)
                {
                    node.gameObject.SetActive(true);
                    node.Clear();
                    node.Play();
                }

                nodeIndex++;
            }
            distanceSinceLastNode += (segmentLength - distanceAlongSegment);
        }

        for (int i = nodeIndex; i < nodePool.Count; i++)
        {
            if (nodePool[i].gameObject.activeSelf)
            {
                nodePool[i].gameObject.SetActive(false);
            }
        }
    }

    // This method retrieves a node from the pool or creates a new one if necessary.
    private ParticleSystem GetOrCreateNode(int index)
    {
        if (index < nodePool.Count)
        {
            return nodePool[index];
        }
        if (poolContainer == null)
        {
            GameObject containerObject = new GameObject(gameObject.name + "PathPool");
            poolContainer = containerObject.transform;
        }
        ParticleSystem newNode = Instantiate(pathNodePrefab, Vector3.zero, Quaternion.identity);
        newNode.transform.SetParent(poolContainer);
        nodePool.Add(newNode);

        return newNode;
    }

    // This method hides all nodes in the pool.
    private void HideAllNodes()
    {
        nodePool.RemoveAll(item => item == null);
        for (int i = 0; i < nodePool.Count; i++)
        {
            nodePool[i].gameObject.SetActive(false);
        }
    }


    // This coroutine continuously checks the agent's path and draws or hides nodes accordingly.
    private IEnumerator DrawPathRoutine()
    {
        while (true)
        {
            while (agent.pathPending)
            {
                yield return null;
            }

            if (agent.hasPath && agent.path.corners.Length >= 2)
            {
                float remainingDist = agent.remainingDistance;
                bool hasArrived = remainingDist != Mathf.Infinity && remainingDist <= (agent.stoppingDistance + 0.2f);
                bool isPhysicallyStuck = agent.velocity.sqrMagnitude < 0.01f && remainingDist <= (agent.stoppingDistance + 1.5f);
                if (hasArrived || isPhysicallyStuck)
                {
                    HideAllNodes();

                    if (isPhysicallyStuck)
                    {
                        agent.ResetPath();
                    }
                }
                else
                {
                    DrawDotsAlongPath(agent.path);
                }
            }
            else
            {
                HideAllNodes();
            }

            yield return new WaitForSeconds(0.1f);
        }
    }
}
