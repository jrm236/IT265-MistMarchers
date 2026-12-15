using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ActionLogUI : MonoBehaviour
{
    [Header("Action Log")]
    public GameObject actionLogPanel;

    public TMP_Text logText;
    public ScrollRect scrollRect;

    public void ToggleActionlog()
    {
        if (actionLogPanel == null)
        {
            return;
        }

        actionLogPanel.SetActive(!actionLogPanel.activeSelf);
    }

    public void AddLogs(string message)
    {
        if (logText == null)
        {
            return;
        }

        if (string.IsNullOrEmpty(logText.text))
        {
            logText.text = message;
        }
        else
        {
            logText.text += "\n" + message;
        }

        ScrollToBottom();
    }

    public void ClearLog()
    {
        if (logText != null)
        {
            logText.text = "";
        }
    }

    private void ScrollToBottom()
    {
        if (scrollRect == null)
        {
            return;
        }

        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0f;
    }

}
