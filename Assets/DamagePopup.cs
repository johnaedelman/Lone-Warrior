using TMPro;
using UnityEngine;

public class DamagePopup : MonoBehaviour
{
    [SerializeField] private float lifetime = 0.8f;
    [SerializeField] private float riseSpeed = 1.5f;

    private TextMeshPro text;
    private float timeRemaining;
    private Color originalColor;

    private void Awake()
    {
        text = GetComponent<TextMeshPro>();
        timeRemaining = lifetime;
        originalColor = text.color;
    }

    public void SetDamage(int damage)
    {
        text.text = damage.ToString();
    }

    private void Update()
    {
        transform.position += Vector3.up * riseSpeed * Time.deltaTime;

        timeRemaining -= Time.deltaTime;

        float alpha = timeRemaining / lifetime;
        text.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);

        if (timeRemaining <= 0)
        {
            Destroy(gameObject);
        }
    }
}