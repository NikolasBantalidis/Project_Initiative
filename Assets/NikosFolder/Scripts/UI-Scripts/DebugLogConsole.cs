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

    private bool needsScrollUpdate = false;

    private void Awake()
    {
        Application.logMessageReceivedThreaded += HandleLog;
        if (consolePanel != null)
        {
            consolePanel.SetActive(false);
        }
    }

    
    private void OnDestroy()
    {
        Application.logMessageReceivedThreaded -= HandleLog;
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.backquoteKey.wasPressedThisFrame)
        {
            if (consolePanel != null)
            {
                if (!consolePanel.activeSelf)
                {
                    UpdateConsoleView();
                    consolePanel.SetActive(true);
                    needsScrollUpdate = true;
                }
                else
                {
                    consolePanel.SetActive(false);
                }
               
            }
        }
        if (hasNewMessage)
        {
            if(consolePanel != null && consolePanel.activeInHierarchy)
            {
            UpdateConsoleView();

            }
            hasNewMessage = false;
        }

       
    }

    private void LateUpdate()
    {
        if (needsScrollUpdate && consolePanel != null && consolePanel.activeInHierarchy)
        {
            Canvas.ForceUpdateCanvases();

            if (scrollRect != null)
            {
                scrollRect.verticalNormalizedPosition = 0f;
            }

            needsScrollUpdate = false;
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

        needsScrollUpdate = true;
    }
 
}
