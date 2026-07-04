using UnityEngine;

public class RangeVisualizer : MonoBehaviour
{
    public static RangeVisualizer Instance;

    [SerializeField] private Sprite defaultCirclePrefab;
    [SerializeField] private SpriteRenderer mySpriteRenderer;


    private void Awake()
    {
        Instance = this;
        if (mySpriteRenderer != null)
        {
            mySpriteRenderer.gameObject.SetActive(false);
            mySpriteRenderer.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        }
    }

    // shows a range indicator at the specified center position with the given radius. It uses a custom sprite if provided otherwise, it defaults to the default circle prefab.
    public void ShowRange(Vector3 centerPosition, float radius, Sprite customSprite)
    {
        if (mySpriteRenderer == null) return;

        Sprite spriteToUse = customSprite != null ? customSprite : defaultCirclePrefab;
        if (spriteToUse == null) return;

        mySpriteRenderer.sprite = spriteToUse;

        float baseWidth = spriteToUse.bounds.size.x;
        float targetDiameter = radius * 2f;
        float perfectScale = targetDiameter / baseWidth;

        mySpriteRenderer.transform.localScale = new Vector3(perfectScale, perfectScale, 1f);
        mySpriteRenderer.transform.position = new Vector3(centerPosition.x, centerPosition.y + 0.1f, centerPosition.z);
        mySpriteRenderer.gameObject.SetActive(true);
    }

    // Hides the range indicator by deactivating the SpriteRenderer's GameObject.
    public void HideRange()
    {
        if (mySpriteRenderer != null)
        {
            mySpriteRenderer.gameObject.SetActive(false);
        }
    }
}
