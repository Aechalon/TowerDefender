using UnityEngine;
using System.Collections;
using System.Threading.Tasks;

public class WizardMob : RangeMob
{
    public override void SetupMob()
    {
        Stats = BaseMob.Wizard.Class();
        base.SetupMob();

    }

    public override void Awake()
    {
        base.Awake();
    }
    public override async void Start()
    {
        await InitializeAsync();
        base.Start();
    }
    protected async Task InitializeAsync()
    {
        Vector3 projectileOrigin = transform.position + AttackOffset;
        SFXDie = await AssetLoader.Instance.AddSound(gameObject, GameResourcePath.SFXArcherDiePath, false);


        VFXAttack = (await AssetLoader.Instance.Spawn(GameResourcePath.VFXAttackPPath,
            transform.position + new Vector3(0, -.01f, 0), transform.rotation,transform)).
            GetComponent<ParticleSystem>();
        Spell = (await AssetLoader.Instance.Spawn(GameResourcePath.FireWallPPath, projectileOrigin))
            .GetComponent<EnemySpell>();
        Projectile = (await AssetLoader.Instance.Spawn(GameResourcePath.FireBallPPath))
            .GetComponent<EnemyProjectile>();
        VFXAttack.gameObject.SetActive(false);
        Spell.gameObject.SetActive(false);
        Projectile.gameObject.SetActive(false);
    }
    public override void Attack(bool withinRange)
    {
        int randomCast = Random.Range(0, 10);
        VFXAttack.gameObject.SetActive(true);
        if (randomCast > 6)
        {
            PlayAnimator(CharacterAnimationState.Anim.AttackB);
            StartCoroutine(IESpawnAOE(.6f));
            return;
        }
        PlayAnimator(CharacterAnimationState.Anim.AttackA);
        StartCoroutine(IESpawnProjectile(.5f));
    }
    public override IEnumerator IESpawnProjectile(float delay)
    {

        if (TargetGate == null) yield break;

        Projectile.SetTargetGate(TargetGate);
        Projectile.gameObject.SetActive(true);
        Projectile.SetTarget(TargetGate.transform.position + TargetOffset, true);
        Projectile.SetDamage(Stats.Damage, false); 
        Projectile.SetOrigin(transform.position + AttackOffset);
        Projectile.Launch(transform.position + AttackOffset);
        VFXAttack.gameObject.SetActive(false);
        yield return new WaitForSeconds(delay);
        ResetAttack();

    }
    public virtual IEnumerator IESpawnAOE(float delay)
    {
        yield return new WaitForSeconds(delay);
        ResetAttack();
        if (TargetGate == null) yield break;
        if(Spell == null) yield break;
        Spell.gameObject.SetActive(true);
        Spell.transform.SetPositionAndRotation(
            TargetGate.transform.position,
            TargetGate.transform.rotation);
        Spell.SetDamage(Stats.Damage * .1f);
        VFXAttack.gameObject.SetActive(false);
    }


}
