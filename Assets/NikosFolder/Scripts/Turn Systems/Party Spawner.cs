using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class PartySpawner : MonoBehaviour
{

    public static PartySpawner Instance;

    [SerializeField] private Transform[] player1SpawnPoints;
    [SerializeField] private Transform[] player2SpawnPoints;
    public List<HeroActor> spawnedActorsOnBoard = new List<HeroActor>();

    private void Awake()
    {
        Instance = this;
    }

    //if inside the roster the playerids match they spawn the heroes of that player
    public void Spawners()
    {
        Debug.Log($"CRITICAL CHECK: PartySaver has {PartySaver.Instance.HeroesInList().Count} rosters in its list.");
        spawnedActorsOnBoard.Clear();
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
            GameObject spawnedClone = Instantiate(prefabSpawn, spawnPoints[i].position, spawnPoints[i].rotation);
            HeroActor actorOnBoard = spawnedClone.GetComponent<HeroActor>();
            if (actorOnBoard != null)
            {
                actorOnBoard.SetHeroData(teamHeroes[i]);
                spawnedActorsOnBoard.Add(actorOnBoard);
            }
            else
            {
                Debug.Log($"{prefabSpawn.name} is missing the HeroActor script");
            }
        }
    }
}
