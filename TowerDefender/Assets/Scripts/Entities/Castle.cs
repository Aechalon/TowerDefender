using UnityEngine;

public class Castle : MonoBehaviour
{
    public static int BaseHealth = 100;
    public static int BaseMobDamage = 10;
    public static Castle Instance;
    #region Health Variables
    static Vector3 HealthBarSizeOffset = new Vector3(.1f, .2f, .2f);
    private HealthBar _healthBar;
    public HealthSystem HealthSystem { get; private set; }
    static float HealthBarOffset = 3f;
    public int Health { get; private set; }
    public int MaxHealth { get; private set; }

    #endregion

    private void Awake()
    {
        Instance = this;
        SpawnHealthBar();
    }

    #region Health
    public void SpawnHealthBar()
    {
        HealthSystem healthSystem = new HealthSystem(BaseHealth);
        HealthSystem = healthSystem;
        Health = healthSystem.GetHealth();
        Transform healthBarTransform = Instantiate(Resources.Load<GameObject>(BaseHealthSystem.HealthBarPrefabPath).transform,
            transform.position + new Vector3(0, HealthBarOffset,0), Quaternion.identity);
        _healthBar = healthBarTransform.GetComponent<HealthBar>();
        healthBarTransform.localScale = HealthBarSizeOffset;
        _healthBar.Setup(healthSystem);
    }
    public void TakeDamage(int damage)
    {
        HealthSystem.Damage(damage);
        Health = HealthSystem.GetHealth();
        if (Health < 1) Die();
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
    public void Die()
    {
        _healthBar.gameObject.SetActive(false);
        transform.GetComponent<BoxCollider>().enabled = false;
        GameManager.Instance.SetGameOver(true);
    }
    public void OnCollisionEnter(Collision collision)
    {
        if(collision.transform.TryGetComponent(out Mob mob))
        {
            Destroy(mob.gameObject);
            TakeDamage(BaseMobDamage);
            LevelManager.Instance.MobDied();
       
        }
    }

    #endregion
}
