using UnityEngine;

public class PartySpawner : MonoBehaviour
{
    [SerializeField] private GameObject playerGameObject;


    public void InstatiatePlayer(Vector3 spawnPos)
    {
       playerGameObject = Instantiate(playerGameObject,spawnPos,Quaternion.identity);
    }
}
