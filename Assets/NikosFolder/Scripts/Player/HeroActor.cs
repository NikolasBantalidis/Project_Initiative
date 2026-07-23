using System;
using UnityEngine;


public class HeroActor : MonoBehaviour
{
    public event Action<int, int> OnActionPointsChanged;

    #region Private Variables
    [SerializeField] private HeroData heroData;
    [SerializeField] private MeshRenderer childRenderer;
    [SerializeField] private Material defaultWhiteMaterial;
    [SerializeField] private Material activeGreenMaterial;
    [SerializeField] private PlayerMovement movementScript;
    [SerializeField] private NavMeshSwitcher navMeshSwitcher;
    [SerializeField] private Collider playerCollider;
    [SerializeField] private PlayerInputHandler myInputHandler;
    [SerializeField] private HealthManager myHealth;
    [SerializeField] private PlayerMovement myMovement;
    [SerializeField] private HeroAnimatorManager myHeroAnimatorManager;
    [SerializeField] private HeroColorizer myColorizer;
    [SerializeField] private Transform handCastPoint;

    private bool isMyTurn = false;
    private int currentActionPoints;
    private int maxActionPointsForUI;
    private int consecutiveMisses = 0;
    private PlayerIDs ownerID;
    private Material myTeamMaterial;
    #endregion

    #region Public Getters
    public HeroData GetHeroData() => heroData;
    public PlayerInputHandler GetPlayerInputHandler() => myInputHandler;
    public PlayerIDs GetOwnerID() => heroData.GetOwnerId();
    public HealthManager GetMyHealth() => myHealth;
    public PlayerMovement GetPlayerMovement() => myMovement;
    public int GetCurrentAP() => currentActionPoints;
    public bool HasEnoughAP(int cost) => currentActionPoints >= cost;
    public int GetMaxAP() => maxActionPointsForUI;
    public HeroAnimatorManager GetHeroAnimatorManager() => myHeroAnimatorManager;
    public int GetConsecutiveMisses() => consecutiveMisses;
    public Transform GetHandCastPoint() => handCastPoint != null ? handCastPoint : transform;
    #endregion

    #region Methods


    public void InitializeHero(PlayerIDs playerID)
    {
        ownerID = playerID;

        if (myColorizer != null)
        {
            myColorizer.ApplyTeamColor(ownerID);
        }
        if (childRenderer != null)
        {
            myTeamMaterial = childRenderer.material;
        }
    }

  
    public void SetHeroData(HeroData myData)
    {
        heroData = myData;
        if (myHealth != null)
        {
            myHealth.InitializeHealth(heroData.GetHeroHealth(), heroData.GetPhysicalResistance(), heroData.GetMagicalResistance());
        }
        if (myColorizer != null)
        {
            myColorizer.ApplyTeamColor(heroData.GetOwnerId());
            if (childRenderer != null)
            {
                myTeamMaterial = childRenderer.material;
            }
        }
    }

    public void AddMiss()
    {
        consecutiveMisses++;
    }

    public void ResetMisses()
    {
        consecutiveMisses = 0;
    }

    #region Turn Methods
    public void BeginTurn()
    {
        isMyTurn = true;
        movementScript.RefillMovementSpeed();
        if (childRenderer != null) childRenderer.material = activeGreenMaterial;
        
       if(navMeshSwitcher !=null ) navMeshSwitcher.EnableAgent();
    }

    public void EndTurn()
    {

        isMyTurn=false;
        childRenderer.material = defaultWhiteMaterial;
        movementScript.ForceStopMovement();
        if (navMeshSwitcher != null) navMeshSwitcher.EnableObstacle();
        switch (GetHeroData())
        {
            case PriestData priest:
                GainActionPoints(priest.GetDevotionRegeneration());
                Debug.Log($"{GetHeroData().GetHeroName()} regenerated {priest.GetDevotionRegeneration()} AP!");
                break;

            case MageData mage:
                GainActionPoints(mage.GetManaRegeneration());
                Debug.Log($"{GetHeroData().GetHeroName()}  regenerated  {mage.GetManaRegeneration()} AP!");
                break;
        }  
        }
    #endregion

    private void OnEnable()
    {
        if (playerCollider != null)
        {
            HeroRegistry.Register(playerCollider, this);
            Debug.Log($"<color=green>Registered:</color> {gameObject.name} successfully joined the Registry!");
            myHealth.OnDeath += HandleDeath;
            myHealth.OnRevive += HandleRevive;
        }
    }

    private void OnDisable()
    {
        myHealth.OnDeath -= HandleDeath;
        myHealth.OnRevive -= HandleRevive;
    }


    #region Action Point Methods

    public void ResetAPForNewTurn()
    {
        currentActionPoints = maxActionPointsForUI;
        OnActionPointsChanged?.Invoke(currentActionPoints, maxActionPointsForUI);
    }

    public void SpendActionPoints(int amount)
    {
        currentActionPoints -= amount;

        if (currentActionPoints < 0)
        {
            currentActionPoints = 0;
        }

        OnActionPointsChanged?.Invoke(currentActionPoints, maxActionPointsForUI);
    }

    public void GainActionPoints(int amount)
    {
        currentActionPoints += amount;
        if (currentActionPoints > maxActionPointsForUI) currentActionPoints = maxActionPointsForUI;

        OnActionPointsChanged?.Invoke(currentActionPoints, maxActionPointsForUI);
    }
    #endregion

    private void HandleDeath()
    {
        if (TurnManager.Instance != null)
        {
            TurnManager.Instance.RemoveHeroFromOrder(this);
        }   
        if (myHeroAnimatorManager != null)
        {
            myHeroAnimatorManager.PlayDeath();
        }
        if (movementScript != null)
        {
            movementScript.ForceStopMovement();
            movementScript.enabled = false;
        }
        if (myInputHandler != null)
        {
            myInputHandler.enabled = false;
        }
    }

    //Handles the revival of the hero, re-enabling movement and input, and adding the hero back to the turn order.
    private void HandleRevive()
    {
        if (TurnManager.Instance != null)
        {
            TurnManager.Instance.AddHeroToOrder(this);
        }
        if (myHeroAnimatorManager != null)
        {
         myHeroAnimatorManager.PlayRevive();
        }
        if (movementScript != null)
        {
            movementScript.enabled = true;
        }
        if (myInputHandler != null)
        {
            myInputHandler.enabled = true;
        }
    }

    #endregion

    private void Start()
    {
        switch (GetHeroData())
        {
            case PriestData priest:
                currentActionPoints = priest.GetMaxDevotionCounters();
                maxActionPointsForUI = priest.GetMaxDevotionCounters();
                break;

            case FighterData fighter:
                currentActionPoints = 0;
                maxActionPointsForUI = fighter.GetMaxFury();
                break;

            case MageData mage:
                currentActionPoints = mage.GetMaxManaAvaiable();
                maxActionPointsForUI = mage.GetMaxManaAvaiable();
                break;
        }
        OnActionPointsChanged?.Invoke(currentActionPoints, maxActionPointsForUI);
    }
}
