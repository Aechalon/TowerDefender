using UnityEngine;
using System.Collections;
using System.Threading.Tasks;

public class ArcherHero : HeroUnit
{
    public override void Awake()
    {
        base.Awake();

        Stats = Hero.ArcherHero.Class();

        HeroType = Hero.GateHero.ArcherHero;
   

    }
    public override void ActivateSkillType()
    {
        string skillPrefab = HeroSkill.GetHeroSkill(HeroSkill.SkillName.FireArrow);
        int level = GateUnit.GetHeroLevel(Hero.GateHero.ArcherHero);
        level = level == 0 ? 1 : level;
        float totalDamage;

        totalDamage = Stats.SkillDamage * level;
        Stats.Damage = Mathf.RoundToInt(totalDamage);
        Mob highestHPMob = null;
        foreach (Gate gate in Player.Instance.Gate)
        {
            // Levels with fewer than 4 gates leave empty slots; fallen gates stay but are dead
            if (gate == null || gate.IsDead) continue;
            foreach (Mob mob in gate.TargetPool)
            {
                if (mob == null || !mob.gameObject.activeSelf || mob.Stats.HasDied) continue;

                if (highestHPMob == null)
                    highestHPMob = mob;
                if (mob.Stats.Health > highestHPMob.Stats.Health)
                    highestHPMob = mob;
            }
        }
        if (TargetPool.Count < 1) return;
        highestHPMob = highestHPMob == null ? PickTargetFromPool() : highestHPMob;
        if (highestHPMob == null) return;
        Vector3 newTargetPosition = highestHPMob.transform.position;
        int numberOfArrows = Stats.Level + 2;
        
        StartCoroutine(FireArrowCoroutine(newTargetPosition, 
            Mathf.RoundToInt(Stats.Damage), 
            numberOfArrows, 
            skillPrefab));
        
        base.ActivateSkillType();
    }

    private IEnumerator FireArrowCoroutine(Vector3 position, float damage, int numberOfArrows, string skillPrefab)
    {
        var task = FireArrowAsync(position, damage, numberOfArrows, skillPrefab);
        
        while (!task.IsCompleted)
        {
            if (this == null || !gameObject.activeInHierarchy) 
                yield break;
            
            yield return null;
        }
        
        if (task.IsFaulted)
        {
            Debug.LogError($"FireArrow failed for {gameObject.name}: {task.Exception}");
            yield break;
        }
    }

    private async Task FireArrowAsync(Vector3 position, float damage, int numberOfArrow, string resourcePath)
    {
        try 
        {
            if(Projectiles == null)
            {
                SetProjectile(new Projectile[numberOfArrow]);
            }
            else if (Projectiles.Length < numberOfArrow)
            {
                Projectile[] existingProjectile = Projectiles;
                Projectile[] newProjectile = new Projectile[numberOfArrow];
                for (int i = 0; i < existingProjectile.Length; i++)
                {
                    newProjectile[i] = existingProjectile[i];
                }
                SetProjectile(newProjectile);
            }

            Vector3 projectileOrigin = transform.position + new Vector3(0, .2f, 0);
            for (int i = 0; i < numberOfArrow; i++)
            {
                if (this == null || !gameObject.activeInHierarchy) 
                    return;

                if(Projectiles[i] == null)
                {
                    Projectiles[i] = (await AssetLoader.Instance.Spawn(resourcePath, projectileOrigin, Quaternion.identity))
                            .GetComponent<Projectile>();
                    Projectiles[i].SetOrigin(projectileOrigin);
                }

                if (Projectiles[i] != null)
                {
                    Projectiles[i].SetTargetMob(TargetMob);
                    Projectiles[i].SetTarget(position, true);
                    Projectiles[i].SetDamage(damage, true);
                    Projectiles[i].gameObject.SetActive(true);
                    Projectiles[i].LifeSpan(6);
                }
                
                await Awaitable.WaitForSecondsAsync(.2f); // 0.2 seconds delay (Task.Delay doesn't work on Web)
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error in FireArrowAsync for {gameObject.name}: {e}");
        }
    }
}
