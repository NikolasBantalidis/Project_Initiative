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
    private Vector2 toolTipOffset = new Vector2(25f,25f);


    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(transform.root.gameObject);

        if (toolTipBox != null)
        {
            toolTipRect.pivot = new Vector2(0f, 0f);
            HideToolTip();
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
        if(!toolTipBox.activeSelf) return;  
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRectTransform,screenPosition,null,out Vector2 localPoint);
        localPoint = localPoint + toolTipOffset;

        float rightEdge = localPoint.x + toolTipRect.rect.width;
        float topEdge = localPoint.y + toolTipRect.rect.height;

        if(rightEdge > canvasRectTransform.rect.xMax)
        {
            localPoint.x = canvasRectTransform.rect.xMax - toolTipRect.rect.width;
        } 
        if (topEdge > canvasRectTransform.rect.yMax)
        {
            localPoint.y = canvasRectTransform.rect.yMax - toolTipRect.rect.height;
        }

        toolTipRect.anchoredPosition = localPoint;
    }
}
