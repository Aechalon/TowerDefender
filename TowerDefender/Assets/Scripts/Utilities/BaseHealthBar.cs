using UnityEngine;

public class BaseHealthBar : MonoBehaviour
{
    public HealthSystem HealthSystem { get; private set; }
    private Transform HealthBarTransform;
    public int Health { get; private set; }
    public int MaxHealth { get; private set; }

    public BaseHealthBar Setup(int baseHealth, Vector3 position, Vector3 scale, Transform parent)
    {
        HealthSystem = new HealthSystem(baseHealth);
        Health = HealthSystem.GetHealth();
        Transform healthBarTransform = Instantiate(Resources.Load<GameObject>(BaseHealthSystem.HealthBarPrefabPath).transform,
            position, Quaternion.identity, parent);
        HealthBarTransform = healthBarTransform.transform.GetChild(1).transform; ;
        healthBarTransform.localScale = scale;
        HealthSystem.OnHealthChanged += HealthSystem_OnHealthChanged;
        return this;
    }


    private void HealthSystem_OnHealthChanged(object sender, System.EventArgs e)
    {
        if (HealthBarTransform == null) return;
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