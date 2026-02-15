using Unity.AI.Navigation;
using UnityEngine;

public class BoardManager : MonoBehaviour
{
    [SerializeField] private TileGenerator tileGenerator;
    [SerializeField] private PartySpawner partySpawner;
    [SerializeField] private NavMeshSurface navMeshSurface;

    private GameObject[,] tilesPos;
    private void Awake()
    {
      tilesPos= tileGenerator.GenerateTileGrid();
        
    }

    private void Start()
    {
        if (navMeshSurface != null)
        {
            navMeshSurface.BuildNavMesh();
        }
        Vector3 spawnPos = tilesPos[0, 0].transform.position + Vector3.up * 1f;
        partySpawner.InstatiatePlayer(spawnPos);
    }
}
