using System.Collections.Generic;
using UnityEngine;

public class TurnOrderIndicator : MonoBehaviour
{
    public static TurnOrderIndicator Instance;
    private int currentIndex = 0;
    private List<HeroActor> finalTurnOrder = new List<HeroActor>();

    private void Awake()
    {
        Instance = this;
    }

    public void StartBattleLoop()
    {
        currentIndex = 0;
        if (finalTurnOrder.Count > 0)
        {
            finalTurnOrder[currentIndex].BeginTurn();
        }
    }

    public void RecieveOrderAndStart(List<HeroActor> incomingActors)
    {
        finalTurnOrder = incomingActors;
        StartBattleLoop();
    }

    public void AdvanceTurnOrder()
    {
        finalTurnOrder[currentIndex].EndTurn();

        currentIndex++;
        if (currentIndex >= finalTurnOrder.Count)
        {
            currentIndex = 0;
        }

        finalTurnOrder[currentIndex].BeginTurn();
    }
}
