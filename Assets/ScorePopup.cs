using System;
using TMPro;
using UnityEngine;

public class ScorePopup : MonoBehaviour
{

    private TMP_Text text;
    private Color originalColor;

    private void Awake()
    {
        text = GetComponentInChildren<TMP_Text>();
        originalColor = text.color;
    }

    public void SetScore(string score)
    {
        text.text = score;
    }

}