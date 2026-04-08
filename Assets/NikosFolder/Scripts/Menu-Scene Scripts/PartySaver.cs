using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public enum PlayerIDs
{
    Player1,
    Player2,
}

[System.Serializable]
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

}

public class PartySaver : MonoBehaviour
{
    public static PartySaver Instance;

    private List<PlayerRoster> playerRosterList = new List<PlayerRoster>();
    private PlayerRoster playerRoster;
    private PlayerIDs currentPlayerSelect = PlayerIDs.Player1;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SetUpMatch(2);  // this for now hard coded
        }
        else
        {
            Destroy(gameObject);
        }
    }

    //In Character Select 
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

    public void TrySelectHero(HeroData chosenHeroData)
    {
        PlayerRoster currentRoster = null;
        foreach(PlayerRoster roster in playerRosterList)
        {
            currentRoster = roster;
            break;
        }

        currentRoster.AddHeroToRoster(chosenHeroData);

        if (currentRoster.GetSelectedHeroes().Count >= 3)
        {
            AdvanceToNextPlayer();
        }
    }

    private void AdvanceToNextPlayer()
    {
            if (currentPlayerSelect == PlayerIDs.Player1)
            {
                currentPlayerSelect = PlayerIDs.Player2;
                Debug.Log("Player 1 is done.Its now Player 2s turn.");
            //Todo add button stuff functions
            }
            else
            {
                Debug.Log("Draft is completely finished");
            //Start game function button
            }
    }
}
