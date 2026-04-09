using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class PartySpawner : MonoBehaviour
{
    [SerializeField] private Transform[] player1SpawnPoints;
    [SerializeField] private Transform[] player2SpawnPoints;


    private void Start()
    {
      
    }


    //if inside the roster the playerids match they spawn the heroes of that player
    public void Spawners()
    {
        foreach (PlayerRoster roster in PartySaver.Instance.HeroesInList())
        {
            if (roster.GetPlayerID() == PlayerIDs.Player1)
            {
                TeamSpawner(roster.GetSelectedHeroes(),player1SpawnPoints);
            }
            else if (roster.GetPlayerID() == PlayerIDs.Player2)
            {
                TeamSpawner(roster.GetSelectedHeroes(), player2SpawnPoints);
            }
        }
    }
    
    //Takes each hero from the player and instantiates on the spawnpoints
    private void TeamSpawner(List<HeroData> teamHeroes, Transform[] spawnPoints)
    {
        for(int i = 0; i < teamHeroes.Count; i++)
        {
            if(i>=spawnPoints.Length) break;
            GameObject prefabSpawn = teamHeroes[i].GetHeroPrefab();
            Instantiate(prefabSpawn, spawnPoints[i].position, spawnPoints[i].rotation);
        }
    }
}
