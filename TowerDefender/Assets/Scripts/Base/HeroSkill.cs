public class HeroSkill
{
    public const string SkillFolderPrefab = "Prefabs/Skill/";

    public static string GetHeroSkill(Hero.GateHero hero)
    {
        return hero switch
        {
            Hero.GateHero.ArcherHero => GetSkillPrefabString(AreaType.Target, SkillName.FireArrow),
            Hero.GateHero.HealerHero => GetSkillPrefabString(AreaType.AOE, SkillName.Sleep),
            Hero.GateHero.BomberHero => GetSkillPrefabString(AreaType.AOE, SkillName.Explosion),
            _ => GetSkillPrefabString(AreaType.Target, SkillName.FireArrow)

        };
    }
    public static string GetSkillPrefabString(AreaType type, SkillName skillName) 
        => SkillFolderPrefab + "Skill" + type.ToString() + skillName.ToString();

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
}
 
