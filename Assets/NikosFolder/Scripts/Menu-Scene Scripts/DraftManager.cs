using UnityEngine;
using TMPro;
public class DraftManager : MonoBehaviour
{
    public static DraftManager Instance;
    private PlayerIDs currentPlayerSelect = PlayerIDs.Player1;
    [SerializeField] private SelectHeroButton[] allCharacterButtons;
    [SerializeField] private TextMeshProUGUI currentPlayerSelectText;
    [SerializeField] private TextMeshProUGUI totalHeroNumberText;

    public PlayerIDs GetPlayerID() => currentPlayerSelect;

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
       UpdateText();
    }

    //Takes the instance from PartySaver to call the addHeroToPlayer method and check if the register heroes are 3 then call the advance method also calls the update text
    public void SelectHero(HeroData chosenHero)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayUIClick();
        }
        PartySaver.Instance.AddHeroToPlayer(currentPlayerSelect, chosenHero);
        UpdateText();
        int currentCount = PartySaver.Instance.GetPlayerHeroCount(currentPlayerSelect);
        if (currentCount >= 3)
        {
            AdvanceDraftPhase();
        }
    }

    //Automaticaly if the first player picks three heroes it advances to the second player this will later not be automatic and will have a button option about confrimation
    public void AdvanceDraftPhase()
    {
        if (currentPlayerSelect == PlayerIDs.Player1)
        {
            currentPlayerSelect = PlayerIDs.Player2;
            ResetPicks();
            UpdateText();

        }
        else if (currentPlayerSelect == PlayerIDs.Player2)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(2);
        }
    }
    //Resets the buttons for the second player so he can choose 
    private void ResetPicks()
    {
        foreach (SelectHeroButton button in allCharacterButtons)
        {
            button.ResetButton();
        }
    }

    //Updates the text for the second and the first player 
    private void UpdateText()
    {
        switch (currentPlayerSelect)
        {
            case PlayerIDs.Player1:
            currentPlayerSelectText.text = "Player 1";
             break;
            case PlayerIDs.Player2:
            currentPlayerSelectText.text = "Player 2";
            break ;
        }

        int currentCount = PartySaver.Instance.GetPlayerHeroCount(currentPlayerSelect);
        totalHeroNumberText.text = $"Heroes Picked: {currentCount} / 3";
    }
}
