using System.Threading.Tasks;
using UnityEngine;

public class TankMob : MeleeMob
{
    public override void SetupMob()
    {
        Stats = BaseMob.Tank.Class();
        base.SetupMob();

    }
    public override async void Start()
    {
        await InitializeAsync();
        base.Start();
    }
    protected async Task InitializeAsync()
    {
        SFXDie = await AssetLoader.Instance.AddSound(gameObject, GameResourcePath.SFXTankDiePath, false);
    }
    public override void Attack(bool withinRange)
    {
        int attackType = Random.Range(0, 4);
        PlayAnimator(attackType < 2 ? CharacterAnimationState.Anim.AttackA : CharacterAnimationState.Anim.AttackB);
    }
    public override void DealDamage()
    {
        if (TargetGate == null) return;
        TargetGate.TakeDamage(Stats.Damage);
    }

    public override void Die()
    {
        base.Die();
    }

 


}
