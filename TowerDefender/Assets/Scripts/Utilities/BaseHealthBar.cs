using UnityEngine;

public class BaseHealthBar : MonoBehaviour 
{
    public HealthSystem HealthSystem { get; private set; }
    public Transform HealthBarTransform { get; private set; }
    public int Health { get; private set; }
    public int MaxHealth { get; private set; }
    public Transform Parent {  get; private set; }

    public void SetParent(Transform parent) => Parent = parent;

    public BaseHealthBar Setup(int baseHealth, Transform healthBarTransform)
    {
        HealthSystem = new HealthSystem(baseHealth);
        Health = HealthSystem.GetHealth();
        MaxHealth = baseHealth;
        HealthBarTransform = healthBarTransform.transform.GetChild(1).transform;
        HealthSystem.OnHealthChanged += HealthSystem_OnHealthChanged;
        return this;
    }

    private void HealthSystem_OnHealthChanged(object sender, System.EventArgs e)
    {
        if (HealthBarTransform == null) return;
        if (float.IsNaN(HealthSystem.GetHealthPercent())) return;
        HealthBarTransform.localScale = new Vector3(HealthSystem.GetHealthPercent(), 1, 1);
    }
    public void TakeDamage(int damage)
    {
        HealthSystem.Damage(damage);
        Health = HealthSystem.GetHealth();
    }
    public void SetMaxHealth(int maxHealth)
    {
        MaxHealth = maxHealth;
        HealthSystem.SetMaxHealth(maxHealth);
    }
    public void SetHealth(int health)
    {
        Health = health;
        HealthSystem.SetHealth(health);


    }
    public int GetHealth() => HealthSystem.GetHealth();

    public bool Die()
    {
        if (Health > 0) return false;
        return true;
    }
}