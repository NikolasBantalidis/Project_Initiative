using UnityEngine;

public class HeroActor : MonoBehaviour
{
    private HeroData heroData;
    private bool isMyTurn = false;
    [SerializeField] private MeshRenderer childRenderer;

    [SerializeField] private Material defaultWhiteMaterial;
    [SerializeField] private Material activeGreenMaterial;

    public HeroData GetHeroData() => heroData; 

    public void SetHeroData(HeroData myData)
    {
        heroData = myData;
    }

    public void BeginTurn()
    {
        isMyTurn = true;
        if (childRenderer != null)
        {
            childRenderer.material = activeGreenMaterial;
            Debug.Log($"[COLOR LOG] {gameObject.name} successfully turned GREEN.");
        }
        else
        {
            // If it fails to turn green, this will scream at you in red text!
            Debug.Log($"[COLOR ERROR] {gameObject.name} tried to turn green, but the childRenderer slot in the Inspector is EMPTY");
        }
    }

    public void EndTurn()
    {

        isMyTurn=false;
        childRenderer.material = defaultWhiteMaterial;
    }
}
