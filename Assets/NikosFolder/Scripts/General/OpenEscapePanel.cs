using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class OpenEscapePanel : MonoBehaviour
{
    [SerializeField] private GameObject escapePanel;
    [SerializeField] private InputActionReference pauseAction;

    private void Awake()
    {
        if (escapePanel != null)
        {
            escapePanel.SetActive(false);
        }
        Time.timeScale = 1f;
    }

    private void OnEnable()
    {
        if (pauseAction != null)
        {
            pauseAction.action.Enable();
            pauseAction.action.performed += OnPauseInput;
        }
    }

    private void OnDisable()
    {
        if (pauseAction != null)
        {
            pauseAction.action.performed -= OnPauseInput;
            pauseAction.action.Disable();
        }
    }

    private void OnPauseInput(InputAction.CallbackContext context)
    {
        ToggleMenu();
    }

    public void ToggleMenu()
    {
        if (escapePanel != null)
        {
            bool isCurrentlyOpen = escapePanel.activeSelf;
            escapePanel.SetActive(!isCurrentlyOpen);

            if (!isCurrentlyOpen)
            {
                Time.timeScale = 0f;
            }
            else
            {
                Time.timeScale = 1f;
            }
        }
    }

    public void ResumeGame()
    {
        if (escapePanel != null)
        {
            escapePanel.SetActive(false);
            Time.timeScale = 1f;
        }
    }
}
