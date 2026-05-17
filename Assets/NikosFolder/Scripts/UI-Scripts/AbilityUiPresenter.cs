using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AbilityUiPresenter : MonoBehaviour
{
    [System.Serializable]
    public struct AbilityUISlot
    {
        public Button abilityButton;
        public Image abilityIcon;
    }

    #region Private Variables

    [SerializeField] private AbilityUISlot[] uiSlots;
    //Here i will add private variable of hero combat instead of the dummy version i do now
    private List<AbilityData> currentAbilities = new List<AbilityData>();

    #endregion

    private void Start()
    {
        if(TurnManager.Instance != null)
        {
            TurnManager.OnTurnChanged += UpdateAbilityButtons;
            for(int i  =0; i< uiSlots.Length; i++)
            {
                int index = i;
                uiSlots[i].abilityButton.onClick.AddListener(() => OnAbilityClicked(index));
            }
        }
    }

    private void OnDestroy()
    {
        if (TurnManager.Instance != null)
        {
            TurnManager.OnTurnChanged -= UpdateAbilityButtons;
        }
    }

    private void UpdateAbilityButtons(HeroActor activeHero)
    {
        currentAbilities = activeHero.GetHeroData().GetHeroAbilities();
        for (int i = 0; i < uiSlots.Length; i++)
        {

            if (i < currentAbilities.Count && currentAbilities[i] != null)
            {
                uiSlots[i].abilityButton.interactable = true;
                uiSlots[i].abilityIcon.sprite = currentAbilities[i].GetAbilityIcon();
                uiSlots[i].abilityIcon.enabled = true;
            }
            else
            {
                uiSlots[i].abilityButton.interactable = false;
                uiSlots[i].abilityIcon.sprite = null;
                uiSlots[i].abilityIcon.enabled = false;
            }
         }
    }

    public void OnAbilityClicked(int buttonIndex)
    {
        Debug.Log($"<color=magenta>--- UI BUTTON CLICKED: Index {buttonIndex} ---</color>");

        // 2. Is the ability list empty?
        if (currentAbilities == null || currentAbilities.Count == 0)
        {
            Debug.LogError("<color=red>UI ERROR:</color> The UI has no abilities loaded for this hero!");
            return;
        }

        // 3. Did we click a button index that doesn't exist?
        if (buttonIndex >= currentAbilities.Count || currentAbilities[buttonIndex] == null)
        {
            Debug.LogError($"<color=red>UI ERROR:</color> Clicked index {buttonIndex}, but it is empty or out of range!");
            return;
        }

        // 4. Is the Combat Manager missing?
        if (CombatHandler.Instance == null)
        {
            Debug.LogError("<color=red>UI ERROR:</color> HeroCombat.Instance is NULL! The UI cannot find the Combat Manager on the map!");
            return;
        }

        // IF IT SURVIVES ALL CHECKS, SEND IT!
        Debug.Log("<color=green>UI SUCCESS:</color> Sending ability to Combat Manager...");
        CombatHandler.Instance.SelectAbility(buttonIndex);
    }
}
