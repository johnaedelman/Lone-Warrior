using System;
using TMPro;
using UnityEngine;

public class ScoreCounter : MonoBehaviour
{

    private TMP_Text text;
    private Color originalColor;
    private ScorePopup spop;

    private void Awake()
    {
        text = GetComponentInChildren<TMP_Text>();
        spop = GetComponent<ScorePopup>();
        originalColor = text.color;
    }

    public void SetScore(string score)
    {
        text.text = score;
    }
    void Update()
    {
        spop.SetScore("Score: " + Scoreboard.gameSession.totalScore.ToString());
    }

}
