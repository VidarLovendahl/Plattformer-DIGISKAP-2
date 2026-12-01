using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Image[] hearts;
    private PlayerHealth playerHealth;

    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite emptyHeart;

    void Start()
    {
        playerHealth = FindAnyObjectByType<PlayerHealth>();
        UpdateHearts();
    }

    public void UpdateHearts()
    {
        Debug.Log("Updating hearts.  1");
        for (int i = 0; i < 5; i++)
        {
            Debug.Log("Inside the loop.  2");
            if (i < playerHealth.Health)
            {
                hearts[i].sprite = fullHeart;
            }
            else
            {
                hearts[i].sprite = emptyHeart;
            }
        }
    }
}
