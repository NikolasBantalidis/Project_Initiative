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
        public ToolTipTrigger abilityTooltip;
    }

    #region Private Variables

    [SerializeField] private AbilityUISlot[] uiSlots;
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
        TurnManager.OnTurnChanged -= UpdateAbilityButtons;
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
                if(uiSlots[i].abilityTooltip != null)
                {
                    string nameText = currentAbilities[i].GetAbilityName(); 
                    string descriptionText = currentAbilities[i].GetAbilityDescription();
                    uiSlots[i].abilityTooltip.SetupAbilityTooltip(nameText, descriptionText);
                    uiSlots[i].abilityTooltip.enabled = true;
                }
            }
            else
            {
                uiSlots[i].abilityButton.interactable = false;
                uiSlots[i].abilityIcon.sprite = null;
                uiSlots[i].abilityIcon.enabled = false;
                if (uiSlots[i].abilityTooltip != null)
                {
                    uiSlots[i].abilityTooltip.enabled = false;
                }
            }
         }
    }

    public void OnAbilityClicked(int buttonIndex)
    {



        if (currentAbilities == null || currentAbilities.Count == 0)
        {

            return;
        }

 
        if (buttonIndex >= currentAbilities.Count || currentAbilities[buttonIndex] == null)
        {

            return;
        }


        if (CombatHandler.Instance == null)
        {
        
            return;
        }

     
        CombatHandler.Instance.SelectAbility(buttonIndex);
    }
}
