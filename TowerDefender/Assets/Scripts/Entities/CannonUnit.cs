using UnityEngine;
using System.Collections;
using System.Threading.Tasks;

public class CannonUnit : BaseGateUnit
{
    public Transform FirePoint {  get; private set; }
    public Transform Muzzle {  get; private set; }
    public Vector3 TargetOffset;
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

        GameObject projectile = await AssetLoader.Instance.Spawn(GameResourcePath.CannonballProjectilePPath, FirePoint.transform.position, Quaternion.identity);
        SetProjectile(projectile.GetComponent<Projectile>());
    }
    public override void Shoot()
    {
        if (TargetMob == null || !TargetMob.gameObject.activeSelf) return;

        float cannonSpeedUpgrade = Stats.AttackSpeed - GateUnit.GetUnitLevel(GateUnit.UnitUpgradeType.CannonSpeed) * .1f;
        float cannonSpeed = cannonSpeedUpgrade;

        #region Bomber Hero Buff
        GateUnitEntity gate = Player.Instance.PlayerUnit[Gate.GateID];

        float bomberBuff = gate.GateHero == Hero.GateHero.BomberHero ?
            HeroSkill.GetPassive(HeroSkill.Passive.CANNON_DAMAGE) : 0;

        int cannonUpgrade = GateUnit.GetUnitLevel(GateUnit.UnitUpgradeType.CannonDamage);

        float totalDamage = (Stats.Damage * cannonUpgrade) + bomberBuff;
        Stats.Damage = Mathf.RoundToInt(totalDamage);
        Stats.Speed = cannonSpeed;
        #endregion

        LookAtTarget(TargetMob);
        Projectile.SetTargetMob(TargetMob);
        Projectile.gameObject.SetActive(true);
        Projectile.SetTarget(TargetMob.transform.position + TargetOffset, true);
        Projectile.SetDamage(Stats.Damage, false);
        Projectile.SetOrigin(FirePoint.position);
        Projectile.Launch(FirePoint.position);

        PlayVFX();
        SFXShoot.Play();

    }
    public override IEnumerator IEAttackTarget()
    {
        Stats.IsAttacking = true;
        while (Stats.IsAttacking)
        {

            yield return new WaitForSeconds(1f);
            TargetMob = PickTargetFromPool();

            if (!Stats.IsAttacking)
            {
                yield return new WaitForSeconds(.5f);
                break;
            }

            if (TargetMob == null || TargetMob.Stats.Health <= 0)
                break;

            Shoot();
            yield return new WaitForSeconds(Stats.Speed);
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
