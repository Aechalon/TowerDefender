using UnityEngine;

public class HealerHero : HeroUnit
{
    public override async void Awake()
    {
        base.Awake();
        Stats = Hero.HealerHero.Class();

        HeroType = Hero.GateHero.HealerHero;
        string skillPrefab = HeroSkill.GetHeroSkill(HeroSkill.SkillName.Sleep);
        if (AOEProjectile != null) return;
        GameObject aoeSkill = await AssetLoader.Instance.Spawn(skillPrefab);
        SetAOE(aoeSkill.GetComponent<SkillSphereAOE>());
        AOEProjectile.gameObject.SetActive(false);

    }
    public override void ActivateSkillType()
    {
        AOEProjectile.gameObject.SetActive(true);
        int level = GateUnit.GetHeroLevel(Hero.GateHero.ArcherHero);
        level = level == 0 ? 1 : level;
        float totalDamage;
        Vector3 targetPos = TargetMob.transform.position;

        totalDamage = Stats.SkillDamage * level;
        Stats.Damage = Mathf.RoundToInt(totalDamage);
      
        AOEProjectile.gameObject.SetActive(true);
        AOEProjectile.transform.position = targetPos;
        AOEProjectile.SetTarget(TargetMob.transform.position, false);
        AOEProjectile.SetDamage(Stats.Damage, true);
        base.ActivateSkillType();
    }

}
