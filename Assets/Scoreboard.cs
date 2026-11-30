using System;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class Scoreboard : MonoBehaviour
{
    public static Scoreboard gameSession;
    [SerializeField] private ScorePopup scorePopupPrefab;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Canvas canvasHandle;

    public int totalScore;
    public int enemyKills;
    public int damageDealt;
    public float timeAlive;
    public int enemyCount;
    public bool endScreen = false;
    private Animator anim;
    

    private void Awake()
    {
        timeAlive = Time.time;
        spriteRenderer.enabled = false; 
        gameSession = this;
        anim = GetComponent<Animator>();
    }

    public void gameOver(bool win)
    {   
        if (win)
        {
            anim.SetTrigger("victory");
            totalScore += 10000;
        }
        endScreen = true;
        spriteRenderer.enabled = true;
        timeAlive = Time.time - timeAlive;
        // Time bonus
        totalScore += Convert.ToInt32(5000f - 8*timeAlive);

        // Render all the objects for each tracked statistic
        ScorePopup score = Instantiate(scorePopupPrefab, canvasHandle.transform, false);
        score.SetScore(totalScore.ToString());
        RectTransform scoreRect = score.GetComponent<RectTransform>();
        scoreRect.anchoredPosition = new Vector2(155f, 135f);

        ScorePopup kills = Instantiate(scorePopupPrefab, canvasHandle.transform, false);
        kills.SetScore(enemyKills.ToString());
        RectTransform killsRect = kills.GetComponent<RectTransform>();
        killsRect.anchoredPosition = new Vector2(260f, 3f);

        ScorePopup damage = Instantiate(scorePopupPrefab, canvasHandle.transform, false);
        damage.SetScore(damageDealt.ToString());
        RectTransform damageRect = damage.GetComponent<RectTransform>();
        damageRect.anchoredPosition = new Vector2(185f, -130f);

        ScorePopup time = Instantiate(scorePopupPrefab, canvasHandle.transform, false);
        time.SetScore(MathF.Round(timeAlive, 3).ToString() + "s");
        RectTransform timeRect = time.GetComponent<RectTransform>();
        timeRect.anchoredPosition = new Vector2(115f, -258f);
        
    }

}