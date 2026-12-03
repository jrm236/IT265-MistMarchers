using UnityEngine;
using UnityEngine.Splines;
using System.Collections.Generic;

public class HandLayout : MonoBehaviour
{
    [Header("Spline")]
    public SplineContainer splineContainer;

    [Header("Player 1 Tokens")]
    public Transform[] player1Tokens;

    [Header("Player 2 Tokens")]
    public Transform[] player2Tokens;

    public void ShowPlayerHand(PlayerID player)
    {
        if (player == PlayerID.Player1)
        {
            LayoutTokens(player1Tokens);
        }
        else
        {
            LayoutTokens(player2Tokens);
        }
    }

    private void LayoutTokens(Transform[] tokens)
    {
        if (splineContainer == null)
        {
            return;
        }

        List<Transform> activeTokens = new List<Transform>();

        foreach (Transform token in tokens)
        {
            if (token != null && token.gameObject.activeSelf)
            {
                activeTokens.Add(token);
            }
        }

        if (activeTokens.Count == 0)
        {
            return;
        }

        for (int i = 0; i < activeTokens.Count; i++)
        {
            float t;

            if (activeTokens.Count == 1)
            {
                t = 0.5f;
            }
            else
            {
                t = (float)i / (activeTokens.Count - 1);
            }

            Vector3 splinePosition = splineContainer.EvaluatePosition(t);
            activeTokens[i].position = splinePosition;
            SetTokenRotation(activeTokens[i], i, activeTokens.Count);
            PlacementToken placementToken = activeTokens[i].GetComponent<PlacementToken>();

            if (placementToken != null)
            {
                placementToken.SaveHandPosition();
            }
        }
    }

    private void SetTokenRotation(Transform token, int index, int tokenCount)
    {
        float rotationAmount = 0f;

        if (tokenCount == 2)
        {
            if (index == 0)
            {
                rotationAmount = 8f;
            }
            else
            {
                rotationAmount = -8f;
            }
        }
        else if (tokenCount >= 3)
        {
            if (index == 0)
            {
                rotationAmount = 10f;
            }
            else if (index == tokenCount - 1)
            {
                rotationAmount = -10f;
            }
        }

        token.rotation = Quaternion.Euler(0f, 0f, rotationAmount);
    }
}
