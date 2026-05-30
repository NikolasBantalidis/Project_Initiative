using UnityEngine;

public class UIButtonProxy : MonoBehaviour
{
    public void RequestMainMenu()
    {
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
        if (SceneTransitionManager.instance != null)
        {
            SceneTransitionManager.instance.QuitGame();
        }
    }
}
