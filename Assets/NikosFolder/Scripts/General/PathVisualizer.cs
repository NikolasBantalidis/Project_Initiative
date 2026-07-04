using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class PathVisualizer : MonoBehaviour
{
    [SerializeField] private GameObject pathNodePrefab;
    [SerializeField] private float spacing = 0.5f;
    [SerializeField] private NavMeshAgent agent;
    private Coroutine drawCoroutine;
    private List<GameObject> nodePool = new List<GameObject>();

    private void Awake()
    {
       
    }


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

    // This coroutine continuously checks the agent's path and draws dots along it.
    private IEnumerator DrawPathRoutine()
    {
        yield return new WaitForEndOfFrame();

        while (agent.hasPath || agent.pathPending)
        {
            NavMeshPath path = agent.path;

            if (path.corners.Length >= 2)
            {
                DrawDotsAlongPath(path);
            }
            else
            {
                HideAllNodes();
            }

            yield return null;
        }

        HideAllNodes();
    }

    // This method draws dots along the given NavMeshPath.
    private void DrawDotsAlongPath(NavMeshPath path)
    {
        HideAllNodes();

        if (pathNodePrefab == null) return;

        int nodeIndex = 0;

        for (int i = 0; i < path.corners.Length - 1; i++)
        {
            Vector3 startPoint = path.corners[i];
            Vector3 endPoint = path.corners[i + 1];

            float distance = Vector3.Distance(startPoint, endPoint);
            Vector3 direction = (endPoint - startPoint).normalized;

            // Step along the path segment and place a dot every spacing distance
            for (float y = spacing; y < distance; y += spacing)
            {
                Vector3 position = startPoint + (direction * y);
                position.y += 0.1f;

                GameObject node = GetOrCreateNode(nodeIndex);
                node.transform.position = position;
                node.SetActive(true);

                nodeIndex++;
            }
        }
    }

    // This method retrieves a node from the pool if it exists; otherwise, it creates a new one.
    private GameObject GetOrCreateNode(int index)
    {
        if (index < nodePool.Count)
        {
            return nodePool[index];
        }

        GameObject newNode = Instantiate(pathNodePrefab, Vector3.zero, Quaternion.identity);

        newNode.transform.SetParent(transform);
        nodePool.Add(newNode);

        return newNode;
    }

    // This method hides all nodes in the pool.
    private void HideAllNodes()
    {
        for (int i = 0; i < nodePool.Count; i++)
        {
            nodePool[i].SetActive(false);
        }
    }
}
