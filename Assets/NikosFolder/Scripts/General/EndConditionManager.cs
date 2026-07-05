using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndConditionManager : MonoBehaviour
{
    public static EndConditionManager Instance;
    public static PlayerIDs lastWinner;

    private void Awake()
    {
        Instance = this;
    }

    public void CheckWinCondition(List<HeroActor> remainingHeroes)
    {
        if (remainingHeroes == null || remainingHeroes.Count == 0) return;

        PlayerIDs firstTeamID = remainingHeroes[0].GetOwnerID();
        bool isMatchOver = true;

        for (int i = 1; i < remainingHeroes.Count; i++)
        {
            if (remainingHeroes[i].GetOwnerID() != firstTeamID)
            {
                isMatchOver = false;
                break;
            }
        }

        if (isMatchOver)
        {
            TriggerMatchEnd(firstTeamID);
        }
    }

    private void TriggerMatchEnd(PlayerIDs winner)
    {
        lastWinner = winner;
       SceneTransitionManager.instance.LoadNextScene();
        Debug.Log("<color=red>Match ended </color>");

        StartCoroutine(WaitAndLoadScene());
    }

    private IEnumerator WaitAndLoadScene()
    {
        yield return new WaitForSeconds(2f);
        SceneTransitionManager.instance.LoadNextScene();
    }
}
