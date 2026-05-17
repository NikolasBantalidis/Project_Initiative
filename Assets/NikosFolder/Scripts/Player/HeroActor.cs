using UnityEngine;


public class HeroActor : MonoBehaviour
{
    private HeroData heroData;
    private bool isMyTurn = false;
    [SerializeField] private MeshRenderer childRenderer;

    [SerializeField] private Material defaultWhiteMaterial;
    [SerializeField] private Material activeGreenMaterial;
    [SerializeField] private PlayerMovement movementScript;
    [SerializeField] private NavMeshSwitcher navMeshSwitcher;

    [SerializeField] private PlayerInputHandler myInputHandler;
    [SerializeField] private string ownerID;
    [SerializeField] private HealthManager myHealth;

    [SerializeField] private PlayerMovement myMovement;

    public HeroData GetHeroData() => heroData; 
    public PlayerInputHandler GetPlayerInputHandler() => myInputHandler;
    public string GetOwnerID() => ownerID;
    public HealthManager GetMyHealth() => myHealth;
    public PlayerMovement GetPlayerMovement() => myMovement;

    public void SetHeroData(HeroData myData)
    {
        heroData = myData;
        if (myHealth != null)
        {
            myHealth.InitializeHealth(heroData.GetHeroHealth(), heroData.GetPhysicalResistance(), heroData.GetMagicalResistance());
        }
    }

    public void InitializeActor(string newOwnerID)
    {
        ownerID = newOwnerID;
    }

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
    }
}
