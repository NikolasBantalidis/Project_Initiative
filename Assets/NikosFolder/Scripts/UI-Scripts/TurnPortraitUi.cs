using TMPro;
using UnityEngine;

public class TurnPortraitUi:MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI thisText;
    [SerializeField] private GameObject activeHighlightBox;
    private HeroActor trackedActor;
    private int myTurnNumber;


    //This will later be with actual images for now its text
    public void SetUpPortrait(HeroActor heroActor,int turnNumber)
    {
        trackedActor = heroActor;
        myTurnNumber = turnNumber;

        if (trackedActor != null && trackedActor.GetMyHealth() != null)
        {
            trackedActor.GetMyHealth().OnHealthChange += UpdateUI;
        }
        TurnManager.OnTurnChanged += HandleTurnChange;
        FroceUiDraw();
        if (activeHighlightBox != null) activeHighlightBox.SetActive(false);
    }

    private void HandleTurnChange(HeroActor currentActiveHero)
    {
        if (activeHighlightBox != null)
        {
            bool isMyTurn = (currentActiveHero == trackedActor);
            activeHighlightBox.SetActive(isMyTurn);
        }
    }
    private void UpdateUI(float currentHP, float maxHP)
    {
        if (trackedActor == null) return;

        HeroData data = trackedActor.GetHeroData();
        string darkGreen = "#008000";
        string currentHpColor = (currentHP < maxHP) ? "#FF0000" : darkGreen;
        if (data != null)
        {
            thisText.text = $"{myTurnNumber}. {data.GetHeroName()}\n({data.GetOwnerId()})\n<color={darkGreen}>HP: </color><color={currentHpColor}>{currentHP}</color><color={darkGreen}>/{maxHP}</color>";
        }
    }

    private void OnDestroy()
    {
        if (trackedActor != null && trackedActor.GetMyHealth() != null)
        {
            trackedActor.GetMyHealth().OnHealthChange -= UpdateUI;
        }
        TurnManager.OnTurnChanged -= HandleTurnChange;
    }

    private void FroceUiDraw()
    {
        if (trackedActor == null) return;

        HealthManager health = trackedActor.GetMyHealth();
        if (health != null)
        {
            UpdateUI(health.GetCurrentHealth(), health.GetMaxHealth());
        }
    }
}
