using UnityEngine;
using TMPro;
using UnityEngine.Rendering;
public class ToolTipManager : MonoBehaviour
{
    public static ToolTipManager Instance;
    [SerializeField] private GameObject toolTipBox;
    [SerializeField] private TextMeshProUGUI toolTipText;
    [SerializeField] private RectTransform canvasRectTransform;

  [SerializeField] private RectTransform toolTipRect;
    private Vector2 toolTipOffset = new Vector2(15f,-15f);

    private void Awake()
    {
        if(Instance = null)
        {
            Instance = this;
            DontDestroyOnLoad(transform.root.gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }



    public void ShowToolTip(string content)
    {
        toolTipText.text = content;
        toolTipBox.SetActive(true);
    }

    public void HideToolTip()
    {
        toolTipBox?.SetActive(false);
        toolTipText.text = "";
    }

    //updates the tool tips Position so it doesnt "overflow" outside of bounds
    public void UpdateToolTipPosition(Vector2 screenPosition)
    {
        if(toolTipBox.activeSelf) return;
        
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRectTransform,screenPosition,null,out Vector2 localPoint);
        localPoint = localPoint + toolTipOffset;

        float rightEdge = localPoint.x + toolTipRect.rect.width;
        float bottomEdge = localPoint.y - toolTipRect.rect.height;

        if(rightEdge > canvasRectTransform.rect.xMax)
        {
            localPoint.x = canvasRectTransform.rect.xMax - toolTipRect.rect.width;
        }
        if (bottomEdge < canvasRectTransform.rect.yMin)
        {
            localPoint.y = canvasRectTransform.rect.yMin + toolTipRect.rect.height;
        }

        toolTipRect.anchoredPosition = localPoint;
    }
}
