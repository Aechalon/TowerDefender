public class HeroSkill
{


    public static string GetHeroSkill(HeroSkill.SkillName skill)
    {
        return skill switch
        {
            SkillName.FireArrow => GetSkillPrefabString(AreaType.Target, SkillName.FireArrow),
            SkillName.Sleep => GetSkillPrefabString(AreaType.AOE, SkillName.Sleep),
            SkillName.Explosion => GetSkillPrefabString(AreaType.AOE, SkillName.Explosion),
            _ => GetSkillPrefabString(AreaType.Target, SkillName.FireArrow)

        };
    }
    public static string GetSkillPrefabString(AreaType type, SkillName skillName) 
        => GameResourcePath.FolderSkillPath + "Skill" + type.ToString() + skillName.ToString() + ".prefab";

    public static float GetPassive(Passive passive)
    {
        return (int)passive switch
        {
            0 => (Hero.ArcherHero.Buff.AttackSpeed * .01f) + ((Player.Instance.HeroLevel[(int)Hero.GateHero.ArcherHero]-1) * .10f),
            1 => (Hero.BomberHero.Buff.Damage * .1f) * Player.Instance.HeroLevel[(int)Hero.GateHero.BomberHero],
            2 => (Hero.HealerHero.Buff.Armor * .1f) * Player.Instance.HeroLevel[(int)Hero.GateHero.HealerHero],
            _ => 0
        };
    }

    public enum AreaType
    {
        Target,
        AOE
    }

    public enum SkillName
    {
        FireArrow,
        Explosion,
        Sleep
    }
    public enum Passive
    {
        ARCHER_SPEED,
        CANNON_DAMAGE,
        GATE_HEALTH
    }
}
 
