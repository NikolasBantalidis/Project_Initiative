using UnityEngine;

public class HeroColorizer : MonoBehaviour
{
    [SerializeField] private Renderer heroRenderer;
    [SerializeField] private int materialIndexToChange = 0;

    // Applies the team color to the hero's material based on the owner ID.
    public void ApplyTeamColor(PlayerIDs ownerID)
    {
        if (heroRenderer == null || TeamColorManager.Instance == null) return;

        Material teamMat = TeamColorManager.Instance.GetMaterialForPlayer(ownerID);

        if (teamMat != null)
        {
            Material[] currentMaterials = heroRenderer.materials;

            if (materialIndexToChange < currentMaterials.Length)
            {
                currentMaterials[materialIndexToChange] = teamMat;
                heroRenderer.materials = currentMaterials;
            }
        }
    }
}
