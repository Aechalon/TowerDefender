using UnityEngine;
using System.Collections;
using System.Threading.Tasks;

public class CannonUnit : BaseGateUnit
{
    public Transform FirePoint {  get; private set; }
    public Transform Muzzle {  get; private set; }
    public Vector3 TargetOffset;

    // Damage for the current engagement; Stats keeps the unmodified base values
    private int _attackDamage;
    private static readonly WaitForSeconds AimDelay = new WaitForSeconds(1f);
    private static readonly WaitForSeconds StopDelay = new WaitForSeconds(.5f);

    public override void Awake()
    {
        Stats = Unit.Cannon.Class();
        FirePoint = transform.GetChild(transform.childCount-1);
        Muzzle = transform.GetChild(0).transform.GetChild(0);

    }
    protected override async Task InitializeAsync()
    {
        SFXShoot = await AssetLoader.Instance.AddSound(gameObject, GameResourcePath.SFXCannonShootPath, false);
        VFXShoot = await AssetLoader.Instance.Spawn(GameResourcePath.VFXCannonShootPPath, parent: transform);
        VFXShoot.SetActive(false);

        await ProjectilePool.Instance.Preload(GameResourcePath.CannonballProjectilePPath, 2);
    }
    public override void Shoot()
    {
        if (TargetMob == null || !TargetMob.gameObject.activeSelf) return;
        Projectile cannonball = ProjectilePool.Instance.Get<Projectile>(GameResourcePath.CannonballProjectilePPath);
        if (cannonball == null) return;

        LookAtTarget(TargetMob);
        cannonball.SetTargetMob(TargetMob);
        cannonball.SetTarget(TargetMob.transform.position + TargetOffset, false);
        cannonball.SetDamage(_attackDamage, false);
        cannonball.Launch(FirePoint.position);

        PlayVFX();
        PlayShared(SFXShoot);

    }
    public override IEnumerator IEAttackTarget()
    {
        Stats.IsAttacking = true;

        #region Bomber Hero Buff
        // Computed into locals: writing damage back into Stats compounded on every shot
        float bomberBuff = 0;
        if (Gate != null)
            bomberBuff = Player.Instance.PlayerUnit[Gate.GateID].GateHero == Hero.GateHero.BomberHero ?
                HeroSkill.GetPassive(HeroSkill.Passive.CANNON_DAMAGE) : 0;

        int cannonUpgrade = GateUnit.GetUnitLevel(GateUnit.UnitUpgradeType.CannonDamage);
        _attackDamage = Mathf.RoundToInt((Stats.Damage * cannonUpgrade) + bomberBuff);

        float cannonSpeed = Stats.AttackSpeed - GateUnit.GetUnitLevel(GateUnit.UnitUpgradeType.CannonSpeed) * .1f;
        WaitForSeconds shotDelay = new WaitForSeconds(Mathf.Max(MinAttackInterval, cannonSpeed));
        #endregion

        while (Stats.IsAttacking)
        {

            yield return AimDelay;
            TargetMob = PickTargetFromPool();

            if (!Stats.IsAttacking)
            {
                yield return StopDelay;
                break;
            }

            if (TargetMob == null || TargetMob.Stats.Health <= 0)
                break;

            Shoot();
            yield return shotDelay;
        }
        Stats.IsAttacking = false;
    }

    public void PlayVFX() => VFXShoot.SetActive(true);

    public void LookAtTarget(Mob mob)
    {
        Muzzle.transform.LookAt(mob.transform.position, transform.forward);
        Muzzle.transform.eulerAngles = new Vector3(0, Muzzle.transform.eulerAngles.y, 0);
    }


}
