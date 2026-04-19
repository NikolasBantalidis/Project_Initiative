using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private CanvasGroup mainMenuCanvasGroup;
    [SerializeField] private GameObject exitPanel;

    public void OpenExitPanel()
    {
        //mainMenuCanvasGroup.interactable = false;
        //mainMenuCanvasGroup.blocksRaycasts = false;
        exitPanel.SetActive(true);
    }

    public void CloseExitPanel()
    {
        //mainMenuCanvasGroup.interactable = true;
        //mainMenuCanvasGroup.blocksRaycasts = true;
        exitPanel.SetActive(false);
    }
}
