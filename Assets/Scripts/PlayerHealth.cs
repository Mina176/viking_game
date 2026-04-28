using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("UI")]
    public Image healthBarFill;

    [Header("Stats")]
    public float maxHealth = 100f;
    private float currentHealth;
    
    public bool isBlocking = false;

    public bool isDead = false;
    private float nextDamageTime = 0f;
    void Start()
    {
        currentHealth = maxHealth;
    }

public void TakeDamage(int damage, Transform attacker)
    {
        if (isDead) return; 

        // ✅ I-FRAMES: If we took damage less than 0.5 seconds ago, ignore this extra hit!
        if (Time.time < nextDamageTime) return;

        if (isBlocking)
        {
            Debug.Log("Attack Blocked!");
            return; 
        }

        // ✅ Lock out further damage for 0.5 seconds
        nextDamageTime = Time.time + 0.5f;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = currentHealth / maxHealth;
        }

        Debug.Log($"Player took {damage} damage! HP: {currentHealth}");

        if (currentHealth <= 0f)
        {
            Die(); 
        }
    }

    void Die()
    {
        // ✅ 2. Mark as dead so TakeDamage never runs this again
        isDead = true; 
        if (GameManager.instance != null) GameManager.instance.GameOver();
        Debug.Log("Player is dead!");

        Animator animator = GetComponent<Animator>();
        if (animator != null) animator.SetTrigger("dead");

        PlayerMovement movement = GetComponent<PlayerMovement>();
        if (movement != null) movement.enabled = false;
        
        CharacterController controller = GetComponent<CharacterController>();
        if (controller != null) controller.enabled = false;
    }
    public void HealToFull()
    {
        if (isDead) return; 
        
        currentHealth = maxHealth;
        
        if (healthBarFill != null)
        {
            healthBarFill.fillAmount = 1f; // Fills the UI bar back to 100%
        }
        
        Debug.Log("Player healed to full!");
    }
}