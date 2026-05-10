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

    public HeroData GetHeroData() => heroData; 

    public void SetHeroData(HeroData myData)
    {
        heroData = myData;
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
