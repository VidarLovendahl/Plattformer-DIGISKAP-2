using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int health = 5;
    [SerializeField] private float invulnerableTime = 1f;
    public int Health => health;

    private bool isInvulnerable;
    private int startingHealth;
    
    

    void Start()
    {
        startingHealth = health;
    }

    public void ResetHealth()
    {
        health = startingHealth;
    }

    public void TakeDamage()
    {
        if (health <= 0)
        {
            FindAnyObjectByType<LevelManager>().RestartScene();
        }
        else if (!isInvulnerable)
        {
            health--;
            isInvulnerable = true;
            Invoke("CancelInvulnerability", invulnerableTime);
            Debug.Log("Player Health: " + health);
        }
    }

    private void CancelInvulnerability()
    {
        isInvulnerable = false;
    }
}
