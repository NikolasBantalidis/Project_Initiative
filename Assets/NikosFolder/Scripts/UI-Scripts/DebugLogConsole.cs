using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class DebugLogConsole : MonoBehaviour
{
    [SerializeField] private GameObject consolePanel;
    [SerializeField] private TMP_Text consoleText;
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private int maxMessages = 50;

    private Queue<string> logMessages = new Queue<string>();
    private bool hasNewMessage = false;

    private void Awake()
    {
        if (consolePanel != null)
        {
            consolePanel.SetActive(false);
        }
    }

    private void OnEnable()
    {
        Application.logMessageReceivedThreaded += HandleLog;
    }

    private void OnDisable()
    {
        Application.logMessageReceivedThreaded -= HandleLog;
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.backquoteKey.wasPressedThisFrame)
        {
            Debug.Log("I AM A WHITE MESSAGE AND I WAS JUST CALLED!");
            if (consolePanel != null)
            {
                consolePanel.SetActive(!consolePanel.activeSelf);
                if (consolePanel.activeSelf)
                {
                    StartCoroutine(ForceScrollDown());
                }
            }
        }

        if (hasNewMessage && consolePanel != null && consolePanel.activeInHierarchy)
        {
            UpdateConsoleView();
            hasNewMessage = false;
        }
    }

    private void HandleLog(string logString, string stackTrace, LogType type)
    {
        string logColor = "#FFFFFF";

        if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
        {
            logColor = "#FF4444";
        }
        else if (type == LogType.Warning)
        {
            logColor = "#FFFF00";
        }

        string newLog = $"<color={logColor}>[{type}] {logString}</color>";

        lock (logMessages)
        {
            logMessages.Enqueue(newLog);
            if (logMessages.Count > maxMessages)
            {
                logMessages.Dequeue();
            }
            hasNewMessage = true;
        }
    }

    private void UpdateConsoleView()
    {
        lock (logMessages)
        {
            if (consoleText != null)
            {
                consoleText.text = string.Join("\n", logMessages);
            }
        }

        StartCoroutine(ForceScrollDown());
    }

    private IEnumerator ForceScrollDown()
    {
        yield return null;
        Canvas.ForceUpdateCanvases();

        if (scrollRect != null)
        {
            scrollRect.verticalNormalizedPosition = 0f;
        }
    }
}
