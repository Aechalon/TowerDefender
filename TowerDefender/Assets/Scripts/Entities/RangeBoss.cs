using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

public class RangeBoss : Boss
{
    public SkillFrozenArrow SkillProjectile { get; private set; }

    public void SetSkillProjectile(SkillFrozenArrow skill) => SkillProjectile = skill;
    
    public async Task SpawnDefaultArrow()
    {
        Vector3 projectileOrigin = transform.position + AttackOffset;
        Projectile = (await AssetLoader.Instance.Spawn(GameResourcePath.EnemyArrowProjectilePPath, projectileOrigin, Quaternion.identity))
            .GetComponent<EnemyProjectile>();

    }

    public virtual void Shoot()
    {
        if (TargetGate == null) return;
        PlayAnimator(CharacterAnimationState.Anim.AttackA);
        Vector3 projectileOrigin = transform.position + AttackOffset;
        AttackType = Mathf.RoundToInt(Random.Range(0, AttackTypeRange.z));
        if (Projectile == null)
        {
            _ = SpawnDefaultArrow();
        }
        EnemyProjectile Arrow = Projectile;
        if (AttackType < AttackTypeRange.x)
        {
            Entity frozenArrowStats = new Entity()
            {
                AttackSpeed = Stats.SkillDamage,
            };
            SkillProjectile.SetStat(frozenArrowStats, Stats.SkillDuration);

            Arrow = SkillProjectile;
            StartCoroutine(IECastSpell(0));
        }
        Arrow.SetTargetGate(TargetGate);
        Arrow.SetOrigin(projectileOrigin);
        Arrow.gameObject.SetActive(true);
        Arrow.SetTarget(TargetGate.transform.position + TargetOffset, true);
        Arrow.SetDamage(Stats.Damage, false);
        Stats.Attacked = false;
    }

    public override IEnumerator IECastSpell(float delay)
    {
        VFXPassive.Play();
        yield return new WaitForSeconds(delay);
        VFXPassive.Stop();
    }

    public override void Attack(bool withinRange)
    {
        if (TargetGate == null) return;
        transform.LookAt(TargetGate.transform.position, Vector3.up);
        Shoot();
    }
}
