using UnityEngine;
using UnityEngine.UI;

public class ActionPoints : MonoBehaviour
{
    [Header("Action Points")]
    public Image[] actionPointImages;

    [Header("Action Point Locations")]
    public Vector2 apEndTurn;
    public Vector2 apActionMenu;

    [Header("Action Point Display")]
    public RectTransform apDisplay;

    [Header("Managers")]
    public TurnManager turnManager;

    private void Start()
    {
        HideAP();
    }

    public void UpdateAP()
    {
        if (turnManager == null)
        {
            return;
        }

        for (int i = 0; i < actionPointImages.Length; i++)
        {
            if (i < turnManager.currentActionPoints)
            {
                actionPointImages[i].gameObject.SetActive(true);
            }
            else
            {
                actionPointImages[i].gameObject.SetActive(false);
            }
        }
    }

    public void ShowAP()
    {
        apDisplay.gameObject.SetActive(true);

        MoveToEndTurnButton();
        UpdateAP();
    }

    public void HideAP()
    {
        apDisplay.gameObject.SetActive(false);
    }

    public void MoveToActionMenu()
    {
        apDisplay.anchoredPosition = apActionMenu;
    }

    public void MoveToEndTurnButton()
    {
        apDisplay.anchoredPosition = apEndTurn;
    }
}
