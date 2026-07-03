using UnityEngine;

public class UIButtonProxy : MonoBehaviour
{
    public void RequestMainMenu()
    {
        if(AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayUIClick();
        }
        if (PartySaver.Instance != null)
        {
            PartySaver.Instance.ResetHeroesList();
        }

        if (SceneTransitionManager.instance != null)
        {
            SceneTransitionManager.instance.LoadMainMenu();
        }
    }

    public void RequestCharacterSelect()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayUIClick();
        }
        if (PartySaver.Instance != null)
        {
            PartySaver.Instance.ResetHeroesList();
        }

        if (SceneTransitionManager.instance != null)
        {
            SceneTransitionManager.instance.LoadCharacterSelect();
        }
    }
    public void RequestQuit()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayUIClick();
        }
        if (SceneTransitionManager.instance != null)
        {
            SceneTransitionManager.instance.QuitGame();
        }
    }
}
