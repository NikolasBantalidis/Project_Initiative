using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.UI;
using TMPro;

public class HeroTurnDecider : MonoBehaviour
{
    
   [SerializeField] private Transform contentContainer;
   [SerializeField] private TurnPortraitUi heroIndicatorPrefab;

    private void Start()
    {
        PartySpawner.Instance.Spawners();
        DetermineTurnOrders();
    }

    //Assigns all the heroes under a single list 
    private void DetermineTurnOrders()
    {
        List<HeroActor> activeHeroActors = PartySpawner.Instance.spawnedActorsOnBoard;

        Debug.Log($"There are {activeHeroActors.Count} physical actors on the board.");
        List<HeroActor> finalActorOrder = activeHeroActors.OrderByDescending(actor => actor.GetHeroData().GetSpeed()).ThenBy(actor => Random.value).ToList();
        SpawnTurnOrderUI(finalActorOrder);
        TurnOrderIndicator.Instance.RecieveOrderAndStart(finalActorOrder);
    }


    private void SpawnTurnOrderUI(List<HeroActor> turnOrderList)
    {
        for (int i = 0; i < turnOrderList.Count; i++)
        {
            TurnPortraitUi newPortrait = Instantiate(heroIndicatorPrefab, contentContainer);
            newPortrait.SetUpPortrait(turnOrderList[i].GetHeroData(), i + 1);
        }
    }
}
