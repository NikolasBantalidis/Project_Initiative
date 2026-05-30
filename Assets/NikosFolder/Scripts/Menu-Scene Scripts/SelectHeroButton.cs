using UnityEngine;
using UnityEngine.UI;

public class SelectHeroButton : MonoBehaviour
{
    [SerializeField] private HeroData heroDataOfButton;
    [SerializeField] private Button buttonComponent;
    public void OnButtonPressed()
    {
        //buttonComponent.interactable = false;
        DraftManager.Instance.SelectHero(heroDataOfButton);
    }
    public void ResetButton()
    {
        buttonComponent.interactable = true;
    }
}
