using UnityEngine;
using UnityEngine.EventSystems;

public class ToolTipTrigger : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler, IPointerMoveHandler
{
    [SerializeField] private string tooltipContent;

    public void SetupAbilityTooltip(string abilityName, string abilityDescription)
    {
        tooltipContent = $"<b>{abilityName}</b>\n{abilityDescription}";
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if(ToolTipManager.Instance != null)
        {
            ToolTipManager.Instance.ShowToolTip(tooltipContent);
            ToolTipManager.Instance.UpdateToolTipPosition(eventData.position);
        }
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        if(ToolTipManager.Instance != null)
        {
            ToolTipManager.Instance.UpdateToolTipPosition(eventData.position);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (ToolTipManager.Instance != null)
        {
            ToolTipManager.Instance.HideToolTip();
        }
    }
    public void SetDynamicContent(string newContent)
    {
        tooltipContent = newContent;
    }
}
