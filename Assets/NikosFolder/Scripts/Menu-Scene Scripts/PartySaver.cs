using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public enum PlayerIDs
{
    Player1,
    Player2,
}

//This class is used to store the selected heroes for each player
public class PlayerRoster
{
    [SerializeField] private PlayerIDs playerID;
    [SerializeField] private List<HeroData> selectedHeroes = new List<HeroData>();

    public PlayerIDs GetPlayerID() => playerID;
    public List<HeroData> GetSelectedHeroes() => selectedHeroes;
   
    public void SetPlayerID(PlayerIDs newID)
    {
        playerID = newID;
    }
    public void AddHeroToRoster(HeroData heroToAdd)
    {
        selectedHeroes.Add(heroToAdd);
    }

    public void ClearSelectedHeroes()
    {
        foreach (HeroData hero in selectedHeroes)
        {
            if (hero != null) UnityEngine.Object.Destroy(hero);
        }
        selectedHeroes.Clear();
    }

}

// This class is a singleton that manages the party roster for each player
public class PartySaver : MonoBehaviour
{
    public static PartySaver Instance;

    private List<PlayerRoster> playerRosterList = new List<PlayerRoster>();
    public List<PlayerRoster> HeroesInList() => playerRosterList;
    private PlayerIDs currentPlayerSelect = PlayerIDs.Player1;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SetUpMatch(2);  
        }
        else
        {
            Destroy(gameObject);
        }
    }
    // Adds the number of players with their ids to the roster
    public void SetUpMatch(int numberOfPlayers)
    {
        playerRosterList.Clear();
        for(int i =0; i < numberOfPlayers; i++)
        {
            PlayerRoster newRoster = new PlayerRoster();
            PlayerIDs playerIDs = (PlayerIDs)i;
            newRoster.SetPlayerID(playerIDs);
            playerRosterList.Add(newRoster);
        }
        currentPlayerSelect = PlayerIDs.Player1;
    }

    //Adds the hero to that specific player
    public void AddHeroToPlayer(PlayerIDs playerID, HeroData hero)
    {
        foreach (PlayerRoster roster in playerRosterList)
        {
            if (roster.GetPlayerID() == playerID)
            {
  
                HeroData clonedHero = Instantiate(hero);

                clonedHero.SetOwnerId(playerID);

                roster.AddHeroToRoster(clonedHero);
                return;
            }
        }
    }

    //Finds how many horoes each player has 
    public int GetPlayerHeroCount(PlayerIDs playerID)
    {
        foreach (PlayerRoster roster in playerRosterList)
        {
            if (roster.GetPlayerID() == playerID) return roster.GetSelectedHeroes().Count;
        }
        return 0;
    }

    //Grabs the actual list of the hero data for a specific player
    public List<HeroData> GetHeroesForPlayer(PlayerIDs playerID)
    {
        foreach (PlayerRoster roster in playerRosterList)
        {
            if (roster.GetPlayerID() == playerID)
            {
              
                return roster.GetSelectedHeroes();
            }
        }
        return new List<HeroData>(); 
    }

    //resets heroes list
    public void ResetHeroesList()
    {
        foreach (PlayerRoster roster in playerRosterList)
        {
            roster.ClearSelectedHeroes();
        }
        currentPlayerSelect = PlayerIDs.Player1;
    }
}
