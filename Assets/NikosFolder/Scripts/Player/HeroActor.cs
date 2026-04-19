using UnityEngine;

public class HeroActor : MonoBehaviour
{
    private HeroData heroData;
    private bool isMyTurn = false;
    [SerializeField] private Color turnIndicator;
    [SerializeField] private Material indicatorMaterial;

    public void BeginTurn()
    {
        isMyTurn = true;
        turnIndicator = Color.green;
        indicatorMaterial.color = turnIndicator;
    }

    public void EndTrun()
    {

        isMyTurn=false;
        turnIndicator = Color.white;
        indicatorMaterial.color = turnIndicator;
    }
}
