using TMPro;
using UnityEngine;

public class TurnPortraitUi:MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI thisText;


    //This will later be with actual images for now its text
    public void SetUpPortrait(HeroData heroData,int turnNumber)
    {
        thisText.text = $"{turnNumber}. {heroData.name}\n({heroData.GetOwnerId()})";
    }
}
