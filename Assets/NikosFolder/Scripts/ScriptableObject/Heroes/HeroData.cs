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
   [SerializeField]private GameObject heroPrefab;
    #endregion

    #region Public Getters
    public HeroClasses GetHeroClasses() => heroClasses;
    public float GetPhysicalResistance() => physicalResistance;
    public float GetMagicalResistance() => magicalResistance;
    public float GetHeroHealth() => heroHealth;
    public GameObject GetHeroPrefab() => heroPrefab;
    #endregion
}
