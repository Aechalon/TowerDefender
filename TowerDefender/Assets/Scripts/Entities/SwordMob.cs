using System.Threading.Tasks;
using UnityEngine;

public class SwordMob : MeleeMob
{
    public override void SetupMob()
    {
        Stats = BaseMob.Swordsman.Class();
        base.SetupMob();
    }
    public override async void Start()
    {
        await InitializeAsync();
        base.Start();
    }
    protected async Task InitializeAsync()
    {
        SFXDie = await AssetLoader.Instance.AddSound(gameObject, GameResourcePath.SFXMeleeDiePath, false);
    }
    public override void Attack(bool withinRange)
    {
        int attackType = Random.Range(0, 4);
        PlayAnimator(attackType < 2 ? CharacterAnimationState.Anim.AttackA : CharacterAnimationState.Anim.AttackB);
    }


}
