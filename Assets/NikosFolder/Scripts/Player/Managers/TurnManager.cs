using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System;

public class TurnManager : MonoBehaviour
{

    public static TurnManager Instance;

    public static event Action<HeroActor> OnTurnChanged;

    private int currentIndex = 0;

    private List<HeroActor> finalTurnOrder = new List<HeroActor>();

    [SerializeField] private CameraManager mainCameraManager;
    [SerializeField] private MovementBarPresenter movementBarPresenter;

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        Invoke(nameof(StartBattleLoop), 0.1f);
    }
    public void StartBattleLoop()
    {

        currentIndex = 0;
        if (finalTurnOrder.Count > 0)
        {
            HeroActor startingHero =  finalTurnOrder[currentIndex];
            PlayerMovement movementScript = startingHero.GetPlayerMovement();
            if (movementScript != null) movementBarPresenter.SetActiveHero(movementScript);
            startingHero.BeginTurn();
            OnTurnChanged?.Invoke(startingHero);
            TimerManager.Instance.StartTimer(OptionsManager.GetHeroTurnTime());
            mainCameraManager.StartTurn(startingHero);
            
        }
    }

    public void RecieveOrderAndStart(List<HeroActor> incomingActors)
    {
        finalTurnOrder = incomingActors;
        StartBattleLoop();
    }

    public void AdvanceTurnOrder()
    {
        TimerManager.Instance.StopTimer();
        finalTurnOrder[currentIndex].EndTurn();

        PlayerMovement oldMovement = finalTurnOrder[currentIndex].GetPlayerMovement();
        if (oldMovement != null) oldMovement.ForceStopMovement();

        currentIndex++;
        if (currentIndex >= finalTurnOrder.Count)
        {
            currentIndex = 0;
        }
        HeroActor nextHero = finalTurnOrder[currentIndex];

        PlayerMovement nextMovement = nextHero.GetPlayerMovement();
        if (nextMovement != null)
        {
            movementBarPresenter.SetActiveHero(nextMovement);
        }
        nextHero.BeginTurn();
        OnTurnChanged?.Invoke(nextHero);

        TimerManager.Instance.StartTimer(OptionsManager.GetHeroTurnTime());

        mainCameraManager.StartTurn(nextHero);

    }


    public bool IsItMyTurn(HeroActor requestingActor)
    {
        if(finalTurnOrder == null || finalTurnOrder.Count == 0)  return false;


        return finalTurnOrder[currentIndex] == requestingActor;
    }

    public void RemoveHeroFromOrder(HeroActor deadHero)
    {
        int indexToRemove = finalTurnOrder.IndexOf(deadHero);

        if (indexToRemove != -1)
        {
            finalTurnOrder.RemoveAt(indexToRemove);
            if (indexToRemove <= currentIndex)
            {
                currentIndex--;
                if (currentIndex < 0)
                {
                    currentIndex = 0;
                }
            }
            if (EndConditionManager.Instance != null)
            {
                EndConditionManager.Instance.CheckWinCondition(finalTurnOrder);
            }
        }
    }

    public void AddHeroToOrder(HeroActor revivedHero)
    {
        if (!finalTurnOrder.Contains(revivedHero))
        {
            finalTurnOrder.Add(revivedHero);
            Debug.Log($"<color=cyan>{revivedHero.GetHeroData().GetHeroName()} was added back to the turn order!</color>");
        }
    }
}
