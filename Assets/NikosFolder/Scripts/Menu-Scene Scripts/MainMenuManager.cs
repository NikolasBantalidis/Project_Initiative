using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private CanvasGroup mainMenuCanvasGroup;
    [SerializeField] private GameObject exitPanel;
    [SerializeField] private GameObject optionsPanel;

    public void OpenExitPanel()
    {

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayUIClick();
        }
        exitPanel.SetActive(true);
    }

    public void CloseExitPanel()
    {

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayUIClick();
        }
        exitPanel.SetActive(false);
    }

    public void OpenOptionsPanel()
    {
        if(AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayUIClick();
        }
        optionsPanel.SetActive(true);
    }
    
    public void CloseOptionsPanel()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayUIClick();
        }
        optionsPanel.SetActive(false);
    }
}
