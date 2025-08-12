using System.Threading.Tasks;
using UnityEngine;

public class Castle : MonoBehaviour
{
    public StructureAttribute Attribute;
    public static Castle Instance;
    public Material CastleMaterial;
    public bool ManaRegen { get; private set; }
    public ParticleSystem[] VFXFaith { get; private set; }
    public AudioSource SFXMana { get; private set; }
    #region Health Variables
    static Vector3 HealthBarScale = new Vector3(.1f, .2f, .2f);
    static Vector3 HealthBarPositionOffset = new Vector3(0, 3, 0);
    public BaseHealthBar HealthBar { get; private set; }

    protected virtual async Task InitializeAsync()
    {
        VFXFaith = (await AssetLoader.Instance.Spawn(
            GameResourcePath.VFXFaithPPath,
            transform.position,
            Quaternion.identity, transform)).GetComponentsInChildren<ParticleSystem>();
        SFXMana = await AssetLoader.Instance.AddSound(gameObject, GameResourcePath.BGMFaithRegen, false);

        await Task.CompletedTask;
    }

    #endregion
    private void Awake()
    {
        Instance = this;
        ManaRegen = false;

        if (CastleMaterial == null)
            CastleMaterial = transform.GetChild(0).GetComponent<MeshRenderer>().materials[2];
    }
    private void Start()
    {
        _ = SpawnHealthBar();
        _ = InitializeAsync();

        AudioManager.Instance.AddSFX(SFXMana);
    }

    public void SetManaVFXParticle(int maxParticles)
    {
        foreach (ParticleSystem vfx in VFXFaith)
        {
            vfx.Stop();
            var main = vfx.main;
            main.maxParticles = Mathf.Clamp(
                maxParticles,
                 GameSettings.MinManaParticles,
                 GameSettings.MaxManaParticles);
            vfx.Play();
        }
    }
    public void RetrieveAttribute()
    {
        Attribute = new StructureAttribute()
        {
            MaxHealth = Player.Instance.CastleLevel *  DefaultGameSettings.DefaultCastleHealth,
            Health = Player.Instance.CastleHealth,
            Level = Player.Instance.CastleLevel,
            Population = CalculatePopulation(Player.Instance.CastleHealth),
            IsDead = false
        };
        SetMaxHealth(Attribute.MaxHealth);
        SetHealth(Attribute.Health);
        CastleMaterial.color = LevelColorManager.Instance.GetFlagLevelColor(Mathf.Clamp(Attribute.Level, 0, 6));
        if (ManaRegen)
            SetManaVFXParticle(Attribute.Population);

        TakeDamage(Attribute.Health - Player.Instance.CastleHealth);

        GameSceneManager.Instance.ManaUI.UpdateSlider(BaseSpell.Type.None, false);
    }
    public void OnManaRegen(bool state)
    {
        ManaRegen = state;
        if (state)
        {
            foreach (ParticleSystem vfx in VFXFaith)
                vfx.Play();
            if (SFXMana.isPlaying) return;
            SFXMana.Play();
            return;
        }
        foreach (ParticleSystem vfx in VFXFaith)
            vfx.Stop();
        AudioManager.Instance.FadeOut(SFXMana);
    }
    #region Health
    public async Task SpawnHealthBar()
    {
        Transform healthBarTransform = (await AssetLoader.Instance.Spawn(GameResourcePath.HealthBarPPath,
        transform.position + HealthBarPositionOffset, Quaternion.identity, null)).transform;
        healthBarTransform.localScale = HealthBarScale;
        HealthBar = healthBarTransform.GetComponent<BaseHealthBar>().Setup(DefaultGameSettings.DefaultCastleHealth,
        healthBarTransform);
        RetrieveAttribute();
    }

    public int GetUpgradeCost(int level)
    {
        int costMultiplier = 250;
        int newLevel = level;
        if (newLevel == 0) return 0;
        return (newLevel * newLevel + 1) / 2 * costMultiplier;
    }

    public void TakeDamage(int damage)
    {
        HealthBar.TakeDamage(damage);
        Attribute.Health = HealthBar.Health;
        Attribute.Population = CalculatePopulation(Attribute.Health);
        Player.Instance.CastleHealth = Attribute.Health;
        if (ManaRegen)
            SetManaVFXParticle(Attribute.Population);

        if (Attribute.Health > 0) return;
        Die();

    }
    public void SetMaxHealth(int maxHealth)
    {
        Attribute.MaxHealth = maxHealth;
        HealthBar.SetMaxHealth(maxHealth);
    }
    public void SetHealth(int health)
    {
        Attribute.Health = health;
        HealthBar.SetHealth(health);
    }
    public int CalculatePopulation(int health)
    {
        if (health <= 0) return 0;
        return Mathf.RoundToInt(health /  DefaultGameSettings.DefaultCastleDamage);
    }
    public void Die()
    {
        if (Attribute.IsDead) return;
        Attribute.IsDead = true;
        SFXMana.Stop();
        foreach (ParticleSystem vfx in VFXFaith)
            vfx.Stop();
        GameManager.Instance.SetGameOver();
    }
    public void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.TryGetComponent(out Mob mob))
        {
            mob.ReturnToPool();
            TakeDamage(DefaultGameSettings.DefaultCastleDamage);
            LevelManager.Instance.MobDied(mob.Stats.Type);
        }
    }

    #endregion
}
public class StructureAttribute
{
    public int MaxHealth;
    public int Health;
    public int Level;
    public int Population;
    public bool IsDead;
}
