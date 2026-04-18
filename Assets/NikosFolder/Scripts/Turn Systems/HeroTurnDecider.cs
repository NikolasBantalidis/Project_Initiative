using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.UI;
using TMPro;

public class HeroTurnDecider : MonoBehaviour
{
    List<HeroData> allHeroes = new List<HeroData>();
   
   [SerializeField] private Transform contentContainer;
   [SerializeField] private GameObject heroIndicatorPrefab;
   [SerializeField] private TextMeshProUGUI thisText;

    private void Start()
    {
        DetermineTurnOrders();
    }

    //Assigns all the heroes under a single list 
    private void DetermineTurnOrders()
    {
        allHeroes.AddRange(PartySaver.Instance.GetHeroesForPlayer(PlayerIDs.Player1));
        allHeroes.AddRange(PartySaver.Instance.GetHeroesForPlayer(PlayerIDs.Player2));
        Debug.Log($"There are {allHeroes.Count} items in the master list.");
        List<HeroData> finalTurnOrder = allHeroes.OrderByDescending(hero => hero.GetSpeed()).ThenBy(hero => Random.value).ToList();

        for (int i = 0; i < finalTurnOrder.Count; i++)
        {
            Debug.Log($"Turn {i + 1} : {finalTurnOrder[i].name},Speed {finalTurnOrder[i].GetSpeed()},{finalTurnOrder[i].GetOwnerId()}");
        }
        SpawnTurnOrderUI(finalTurnOrder);
    }


    private void SpawnTurnOrderUI(List<HeroData> turnOrderList) 
        {
            for (int i = 0; i < turnOrderList.Count; i++)
            {
                GameObject newIndicator = Instantiate(heroIndicatorPrefab,contentContainer); 
            if (thisText != null)
            {
                thisText.text = $"{i + 1}. {turnOrderList[i].name}\n({turnOrderList[i].GetOwnerId()})";
            }
        }
        }
}
