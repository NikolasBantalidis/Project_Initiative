using System.Collections.Generic;
using UnityEngine;



[System.Serializable]
public struct TeamMaterialMap
{
    [SerializeField] private PlayerIDs ownerID;
    [SerializeField] private Material teamMaterial;

    public PlayerIDs GetOwnerID() => ownerID;
    public Material GetTeamMaterial() => teamMaterial;
}

public class TeamColorManager : MonoBehaviour
{
    public static TeamColorManager Instance;
    [SerializeField] private List<TeamMaterialMap> playerMaterials;

    private void Awake()
    {
        Instance = this;
    }

    public Material GetMaterialForPlayer(PlayerIDs id)
    {
        foreach (TeamMaterialMap map in playerMaterials)
        {
            if (map.GetOwnerID() == id)
            {
                return map.GetTeamMaterial();
            }
        }
        return null;
    }
}
