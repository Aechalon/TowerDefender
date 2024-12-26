using UnityEngine;

public class Castle : MonoBehaviour
{
    public static int BaseHealth = 100;
    public static int BaseMobDamage = 10;
    public static Castle Instance;
    #region Health Variables
    static Vector3 HealthBarScale = new Vector3(.1f, .2f, .2f);
    static Vector3 HealthBarPositionOffset = new Vector3(0, 3, 0);
    public BaseHealthBar HealthBar {  get; private set; }

    #endregion

    private void Awake()
    {
        Instance = this;
        SpawnHealthBar();
    }

    #region Health
    public void SpawnHealthBar()
    {
        Transform HealthBarTransform = Instantiate(Resources.Load<GameObject>(HealthSystem.HealthBarPrefabPath),
        transform.position + HealthBarPositionOffset, Quaternion.identity, null).transform;
        HealthBarTransform.localScale = HealthBarScale;
        HealthBar = HealthBarTransform.GetComponent<BaseHealthBar>().Setup(BaseHealth,
        HealthBarTransform);
    }
    public void TakeDamage(int damage)
    {
        HealthBar.TakeDamage(damage);
        if (HealthBar.GetHealth() > 0) return;
        Die();
        
    }
    public void SetMaxHealth(int maxHealth)
    {
        HealthBar.SetMaxHealth(maxHealth);
    }
    public void SetHealth(int health)
    {
        HealthBar.SetHealth(health);
    }
    public void Die()
    {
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
