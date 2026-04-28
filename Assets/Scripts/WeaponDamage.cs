using UnityEngine;

public class WeaponDamage : MonoBehaviour
{
    public float damage = 20f;
    public bool isSwinging = false; // Changed back to false!

    void OnTriggerEnter(Collider other)
    {
        if (!isSwinging) return; // If false, the sword does nothing

        WorldHealthBar enemyHealth = other.GetComponentInParent<WorldHealthBar>();
        
        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(damage);
            isSwinging = false; // Turns off immediately so you don't double-hit
        }
    }
}