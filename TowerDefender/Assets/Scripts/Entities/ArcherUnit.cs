using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

public class ArcherUnit : BaseGateUnit
{
    public override void Awake()
    {
        base.Awake();
       
        Stats = Unit.Archer.Class();
    }
    protected override async Task InitializeAsync()
    {
        Vector3 projectileOrigin = transform.position + new Vector3(0, .2f, 0);

        SFXDie = await AssetLoader.Instance.AddSound(gameObject, GameResourcePath.SFXArcherDiePath, false); 
        SFXShoot = await AssetLoader.Instance.AddSound(gameObject, GameResourcePath.SFXArcherShootPath, false);

        GameObject projectile = await 
            AssetLoader.Instance.Spawn(GameResourcePath.ArrowProjectilePPath, projectileOrigin, Quaternion.identity);

        Projectile = projectile.GetComponent<Projectile>();
        Projectile.SetOrigin(projectileOrigin);
    }
    public override IEnumerator IEAttackTarget()
    {
        DisableMovement(true);
        Stats.IsAttacking = true;

        #region ArcherBuff
        float archerSpeedUpgrade =
            Stats.AttackSpeed
            - (GateUnit.GetUnitLevel(GateUnit.UnitUpgradeType.ArcherSpeed) * .1f);
        int archerDamageUpgrade = GateUnit.GetUnitLevel(GateUnit.UnitUpgradeType.ArcherDamage);
        float archerHeroBuff = 0;
        if (Gate != null)
        archerHeroBuff = 
            Player.Instance.PlayerUnit[Gate.GateID].GateHero
            == Hero.GateHero.ArcherHero
            ? HeroSkill.GetPassive(HeroSkill.Passive.ARCHER_SPEED) : 0;
        float totalAttackSpeed = archerSpeedUpgrade - archerHeroBuff;
        float totalDamage = Stats.Damage * archerDamageUpgrade;
        #endregion

        Stats.AttackSpeed = totalAttackSpeed;
        Stats.Damage = Mathf.RoundToInt(totalDamage);


        while (Stats.IsAttacking && !Stats.HasDied)
        {
            PlayAnimator(CharacterAnimationState.Anim.Reload);
            if (TargetPool.Count <= 0)
            {
                Stats.IsAttacking = false;
                break;
            }

            TargetMob = PickTargetFromPool();

            if(TargetMob != null)
            {
                transform.LookAt(TargetMob.transform.position, transform.forward);
                transform.eulerAngles = new Vector3(0, transform.eulerAngles.y, 0);
            }

            if (TargetMob == null || TargetMob.Stats.Health <= 0)
                break;

            Shoot();
            yield return new WaitForSeconds(Stats.AttackSpeed);
         
        }

        Stats.IsAttacking = false;
        DisableMovement(false);
    }
    public override void Shoot()
    {
        if (TargetMob == null || !TargetMob.gameObject.activeSelf) return;
        SFXShoot.Play();
        PlayAnimator(CharacterAnimationState.Anim.AttackA);
        Projectile.gameObject.SetActive(true);
        Projectile.SetTargetMob(TargetMob);
        Projectile.SetTarget(TargetMob.transform.position, true);
        Projectile.SetDamage(Stats.Damage, false);

    }
    public override void Die()
    {
        if (Stats.HasDied) return;
        if (Gate != null)
            Player.Instance.PlayerUnit[Gate.GateID].Archers -= 1;

        
        DisableMovement(true);
        PlayAnimator(CharacterAnimationState.Anim.Die);
        base.Die();
    }



}
