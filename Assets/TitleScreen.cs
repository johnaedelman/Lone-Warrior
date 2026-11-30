using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(SpriteRenderer))]
public class TitleScreen : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "GameScene";
    [SerializeField] private Sprite defaultSprite;
    [SerializeField] private Sprite startPressed;
    [SerializeField] private Sprite quitPressed;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    public void StartGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
    
    public void HoverStart()
    {
        spriteRenderer.sprite = startPressed;
    }

    public void HoverQuit()
    {
        spriteRenderer.sprite = quitPressed;
    }

    public void StopHovering()
    {
        spriteRenderer.sprite = defaultSprite;
    }
}