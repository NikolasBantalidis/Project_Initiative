using System;
using UnityEngine;


public class HeroActor : MonoBehaviour
{
    public event Action<int, int> OnActionPointsChanged;

    #region Private Variables
    private HeroData heroData;
    private bool isMyTurn = false;
    [SerializeField] private MeshRenderer childRenderer;

    [SerializeField] private Material defaultWhiteMaterial;
    [SerializeField] private Material activeGreenMaterial;
    [SerializeField] private PlayerMovement movementScript;
    [SerializeField] private NavMeshSwitcher navMeshSwitcher;
    [SerializeField] private Collider playerCollider;

    [SerializeField] private PlayerInputHandler myInputHandler;
    [SerializeField] private HealthManager myHealth;
    private int currentActionPoints;
    private int maxActionPointsForUI;
    [SerializeField] private PlayerMovement myMovement;
    private int consecutiveMisses = 0;
    [SerializeField] private HeroAnimatorManager myHeroAnimatorManager;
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
    public int GetConsecutiveMisses()
    {
        return consecutiveMisses;
    }
    #endregion

    #region Methods
    public void SetHeroData(HeroData myData)
    {
        heroData = myData;
        if (myHealth != null)
        {
            myHealth.InitializeHealth(heroData.GetHeroHealth(), heroData.GetPhysicalResistance(), heroData.GetMagicalResistance());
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
        }
    }

    private void OnDisable()
    {
        myHealth.OnDeath -= HandleDeath;
    }


    #region Action Point Methods
    public void SpendActionPoints(int amount)
    {
        currentActionPoints -= amount;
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
        if (playerCollider != null)
        {
            playerCollider.enabled = false;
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
        if (childRenderer != null)
        {
            childRenderer.material = defaultWhiteMaterial;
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
