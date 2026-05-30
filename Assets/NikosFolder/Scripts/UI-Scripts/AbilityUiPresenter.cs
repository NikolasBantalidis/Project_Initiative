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
