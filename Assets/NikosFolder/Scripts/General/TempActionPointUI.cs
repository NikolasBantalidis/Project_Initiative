using TMPro;
using UnityEngine;

public class TempActionPointUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI apText;
    private HeroActor currentActiveHero;

    private void OnEnable()
    {
        TurnManager.OnTurnChanged += HandleTurnChange;
    }

    private void OnDisable()
    {
        TurnManager.OnTurnChanged -= HandleTurnChange;

        if (currentActiveHero != null)
        {
            currentActiveHero.OnActionPointsChanged -= UpdateAPText;
        }
    }

    private void UpdateAPText(int currentAP, int maxAP)
    {
        apText.text = $"AP: {currentAP} / {maxAP}";
        if (currentAP <= 0)
        {
            apText.color = Color.red;
        }
        else
        {
            apText.color = Color.white;
        }
    }

    private void HandleTurnChange(HeroActor newActiveHero)
    {
        if (currentActiveHero != null)
        {
            currentActiveHero.OnActionPointsChanged -= UpdateAPText;
        }

        currentActiveHero = newActiveHero;
        if (currentActiveHero != null)
        {
            currentActiveHero.OnActionPointsChanged += UpdateAPText;
            UpdateAPText(currentActiveHero.GetCurrentAP(), currentActiveHero.GetMaxAP());
        }
    }
}
