using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.UI;
using TMPro;

public class HeroTurnDecider : MonoBehaviour
{
    List<HeroData> allHeroes = new List<HeroData>();
   [SerializeField] private Transform contentContainer;
   [SerializeField] private TurnPortraitUi heroIndicatorPrefab;

    private void Start()
    {
        DetermineTurnOrders();
    }

    //Assigns all the heroes under a single list 
    private void DetermineTurnOrders()
    {
        List<HeroActor> myHeroActor = new List<HeroActor>();
        allHeroes.AddRange(PartySaver.Instance.GetHeroesForPlayer(PlayerIDs.Player1));
        allHeroes.AddRange(PartySaver.Instance.GetHeroesForPlayer(PlayerIDs.Player2));
        Debug.Log($"There are {allHeroes.Count} items in the master list.");
        List<HeroData> finalTurnOrder = allHeroes.OrderByDescending(hero => hero.GetSpeed()).ThenBy(hero => Random.value).ToList();

        for (int i = 0; i < finalTurnOrder.Count; i++)
        {
            HeroActor actorOnBoard = finalTurnOrder[i].GetHeroPrefab().GetComponent<HeroActor>();
            myHeroActor.Add(actorOnBoard);
        }
        SpawnTurnOrderUI(finalTurnOrder);
        TurnOrderIndicator.Instance.AdvanceTurnOrder(myHeroActor);
    }


    private void SpawnTurnOrderUI(List<HeroData> turnOrderList) 
        {
            for (int i = 0; i < turnOrderList.Count; i++)
            {
                TurnPortraitUi newPortrait = Instantiate(heroIndicatorPrefab,contentContainer); 
                newPortrait.SetUpPortrait(turnOrderList[i],i+1);
            }
        }
}
