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
        [SerializeField]private float physicalResistance;
        [SerializeField]private float magicalResistance;
        [SerializeField]private float heroHealth;
        [SerializeField]private float speed;
        [SerializeField]private GameObject heroPrefab;
        [SerializeField] private PlayerIDs ownerId;
   #endregion

    #region Public Getters
        public HeroClasses GetHeroClasses() => heroClasses;
        public float GetPhysicalResistance() => physicalResistance;
        public float GetMagicalResistance() => magicalResistance;
        public float GetHeroHealth() => heroHealth;
        public float GetSpeed() => speed;
        public GameObject GetHeroPrefab() => heroPrefab;
        public PlayerIDs GetOwnerId() => ownerId;
    #endregion

    #region Public Setters

        public void SetOwnerId(PlayerIDs myNewOwnerId)
        {
            ownerId = myNewOwnerId;
        }
    #endregion
}
