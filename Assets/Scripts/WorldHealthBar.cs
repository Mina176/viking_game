using UnityEngine;

public class WorldHealthBar : MonoBehaviour
{
    public Transform healthFillTransform; 
    public float maxHealth = 100f;
    private float currentHealth;
    
    public bool isBlocking = false;
    private bool isDead = false; // Added death state

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damageAmount)
    {
        if (isDead || isBlocking) return; // Ignore damage if dead or blocking

        currentHealth -= damageAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        
        if (healthFillTransform != null)
        {
            float healthPercentage = currentHealth / maxHealth;
            healthFillTransform.localScale = new Vector3(healthPercentage, 1, 1);
        }

        if (currentHealth <= 0f)
        {
            
            Die();
        }
    }

    void Die()
    {
        isDead = true;
        
        if (GameManager.instance != null) GameManager.instance.AddKill();
        Debug.Log("Enemy Dead!");

        // ✅ ADD THIS: Find the player and heal them!
        PlayerHealth player = FindObjectOfType<PlayerHealth>();
        if (player != null)
        {
            player.HealToFull();
        }

        Animator animator = GetComponent<Animator>();
        if (animator != null) animator.SetTrigger("dead");

        EnemyAI ai = GetComponent<EnemyAI>();
        if (ai != null) ai.enabled = false;

        CharacterController controller = GetComponent<CharacterController>();
        if (controller != null) controller.enabled = false;

        Destroy(gameObject, 5f);
    }
}