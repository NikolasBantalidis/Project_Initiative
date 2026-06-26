using UnityEngine;
using UnityEngine.UI;

public class MovementBarPresenter : MonoBehaviour
{
    [SerializeField] private Image movementSliderImage;

    private PlayerMovement currentHeroMovement;

    public void SetActiveHero(PlayerMovement newHero)
    {

        if (currentHeroMovement != null)
        {
            currentHeroMovement.OnMovementChange -= UpdateSlider;
        }

        currentHeroMovement = newHero;
        if (currentHeroMovement != null)
        {
            currentHeroMovement.OnMovementChange += UpdateSlider;
            movementSliderImage.fillAmount = 1f;
        }
    }


    private void UpdateSlider(float amountWalked, float maximumDistance)
    {
       if(maximumDistance <= 0.001f)
        {
            movementSliderImage.fillAmount = 0f;
        }
        else
        {
            float ratioWalked = amountWalked / maximumDistance;
            float ratioRemaining = 1f - ratioWalked;
            movementSliderImage.fillAmount = Mathf.Clamp01(ratioRemaining);
        }
    }

    private void OnDestroy()
    {
        if (currentHeroMovement != null)
        {
            currentHeroMovement.OnMovementChange -= UpdateSlider;
        }
    }
}
