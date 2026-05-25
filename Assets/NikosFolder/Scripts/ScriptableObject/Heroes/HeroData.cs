using System.Collections.Generic;
using System.ComponentModel;
using Unity.Collections;
using UnityEngine;


public enum HeroClasses
{
    Fighter,
    Priest,
    Mage
}

[CreateAssetMenu(fileName = "HeroData", menuName = "Scriptable Objects/HeroData")]
public class HeroData : ScriptableObject
{

   #region Private Variables
        [SerializeField]private HeroClasses heroClasses;
        [SerializeField]private string heroName;
        [SerializeField]private float physicalResistance;
        [SerializeField]private float magicalResistance;
        [SerializeField]private float heroHealth;
        [SerializeField]private float iniative;
        [SerializeField]private GameObject heroPrefab;
        [SerializeField]private PlayerIDs ownerId;
        [SerializeField]private float heroTotalMovementSpeed;
        [SerializeField]private List<AbilityData> heroAbilities = new List<AbilityData>();
        [SerializeField]private  int armourClass;
        [SerializeField]private int attackBonus;
        
   #endregion

    #region Public Getters
        public HeroClasses GetHeroClasses() => heroClasses;
        public string GetHeroName() => heroName;
        public float GetPhysicalResistance() => physicalResistance;
        public float GetMagicalResistance() => magicalResistance;
        public float GetHeroHealth() => heroHealth;
        public float GetInitiative() => iniative;
        public GameObject GetHeroPrefab() => heroPrefab;
        public PlayerIDs GetOwnerId() => ownerId;
        public float GetHeroTotalMovementSpeed() => heroTotalMovementSpeed;
        public List<AbilityData> GetHeroAbilities() => heroAbilities;
        public int GetArmourClass() => armourClass;
        public int GetAttackBonus() => attackBonus;
    #endregion

    #region Public Setters

        public void SetOwnerId(PlayerIDs myNewOwnerId)
        {
            ownerId = myNewOwnerId;
        }
    #endregion
}
