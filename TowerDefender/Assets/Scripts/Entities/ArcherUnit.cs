using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

public class ArcherUnit : BaseGateUnit
{
    private static readonly Vector3 ProjectileOffset = new Vector3(0, .2f, 0);

    // Damage for the current engagement; Stats keeps the unmodified base values
    private int _attackDamage;

    public override void Awake()
    {
        base.Awake();

        Stats = Unit.Archer.Class();
    }

    #region ArcherBuff
    // Shared with WallMountHandler so the purchase preview matches what the archer does
    public static float GetAttackInterval(float baseAttackSpeed, float heroBuff = 0)
    {
        float speedUpgrade = GateUnit.GetUnitLevel(GateUnit.UnitUpgradeType.ArcherSpeed) * .1f;
        return Mathf.Max(MinAttackInterval, baseAttackSpeed - speedUpgrade - heroBuff);
    }

    public static int GetDamage(int baseDamage)
    {
        int damageUpgrade = GateUnit.GetUnitLevel(GateUnit.UnitUpgradeType.ArcherDamage);
        return baseDamage * damageUpgrade;
    }
    #endregion

    protected override async Task InitializeAsync()
    {
        SFXDie = await AssetLoader.Instance.AddSound(gameObject, GameResourcePath.SFXArcherDiePath, false);
        SFXShoot = await AssetLoader.Instance.AddSound(gameObject, GameResourcePath.SFXArcherShootPath, false);

        await ProjectilePool.Instance.Preload(GameResourcePath.ArrowProjectilePPath, 2);
    }
    public override IEnumerator IEAttackTarget()
    {
        DisableMovement(true);
        Stats.IsAttacking = true;

        float archerHeroBuff = 0;
        if (Gate != null)
        archerHeroBuff =
            Player.Instance.PlayerUnit[Gate.GateID].GateHero
            == Hero.GateHero.ArcherHero
            ? HeroSkill.GetPassive(HeroSkill.Passive.ARCHER_SPEED) : 0;

        // Computed into locals: writing these back into Stats compounded on every engagement
        _attackDamage = GetDamage(Stats.Damage);
        WaitForSeconds attackDelay = new WaitForSeconds(GetAttackInterval(Stats.AttackSpeed, archerHeroBuff));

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
            yield return attackDelay;

        }

        Stats.IsAttacking = false;
        DisableMovement(false);
    }
    public override void Shoot()
    {
        if (TargetMob == null || !TargetMob.gameObject.activeSelf) return;
        Projectile arrow = ProjectilePool.Instance.Get<Projectile>(GameResourcePath.ArrowProjectilePPath);
        if (arrow == null) return;

        PlayShared(SFXShoot);
        PlayAnimator(CharacterAnimationState.Anim.AttackA);
        arrow.SetTargetMob(TargetMob);
        arrow.SetOrigin(transform.position + ProjectileOffset);
        arrow.SetTarget(TargetMob.transform.position, true);
        arrow.SetDamage(_attackDamage, false);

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
