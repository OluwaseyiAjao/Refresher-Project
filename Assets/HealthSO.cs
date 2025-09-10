using UnityEngine;

[CreateAssetMenu(fileName = "Health", menuName = "Scriptable Objects/Health")]
public class Health : ScriptableObject
{
    public float currentHealth;
    public float maxHealth;

    public void RestoreHealth()
    {
        currentHealth = maxHealth;
    }
    
    public void DecreaseHealth(float amount)
    {
        currentHealth = Mathf.Clamp(currentHealth - amount, 0, maxHealth);
        
    }
}
