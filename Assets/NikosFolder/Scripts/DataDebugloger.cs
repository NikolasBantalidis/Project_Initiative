using UnityEngine;
using System.Collections.Generic;

public class DataDebugloger : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CheckPlayerHeroes();
    }

    private void CheckPlayerHeroes()
    {
        foreach(PlayerRoster roster in PartySaver.Instance.HeroesInList())
        {
            PlayerIDs whatPlayer = roster.GetPlayerID();
            List<HeroData> whatHeroes = roster.GetSelectedHeroes();
            Debug.Log($"{whatPlayer} has  {whatHeroes.Count} Heroes ");

            foreach(HeroData hero in whatHeroes)
            {
                Debug.Log($"{whatPlayer} has these heroes : {hero.name}");
            }
        }
    }
}
