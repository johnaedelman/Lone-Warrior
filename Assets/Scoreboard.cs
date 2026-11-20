using UnityEngine;

public class Scoreboard : MonoBehaviour
{
    public static Scoreboard gameSession;
    [SerializeField] private ScorePopup scorePopupPrefab;
    [SerializeField] private SpriteRenderer spriteRenderer;

    public int score;
    public int enemyKills;
    public int damageDealt;
    public float timeAlive;
    public bool endScreen = false;
    

    private void Awake()
    {
        timeAlive = Time.time;
        spriteRenderer.enabled = false; 
        gameSession = this;
    }

    public void gameOver()
    {
        endScreen = true;
        spriteRenderer.enabled = true;
        ScorePopup score = Instantiate(scorePopupPrefab, new Vector3(0f, 0f, 0f), Quaternion.identity);
        score.SetScore(score.ToString());
    }
    
}