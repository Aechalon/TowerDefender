public class Hero{

    public enum GateHero
    {
        ArcherHero,
        BomberHero,
        HealerHero,
        Empty,
    }
    public static Entity BomberHero = new Entity()
    {
        Level = 1,
        Health = 100,
        Speed = 1,
        Damage = 80,
        BaseCost = 100,
        SkillDamage = 200,
        Cooldown = 10,
        AttackSpeed = 1f,
        AttackRange = 12,
        BaseLevelUpgradeCost = 100,
        Buff = new Entity
        {
            Damage = 100
        }

    };
    public static Entity HealerHero = new Entity()
    {
        Level = 1,
        Health = 100,
        Speed = 1,
        Damage = 20,
        BaseCost = 100,
        SkillDamage = 5,
        Cooldown = 10,
        AttackSpeed = .3f,
        AttackRange = 12,
        BaseLevelUpgradeCost = 100,
        Buff = new Entity
        {
            Armor = 10 //.10f
        }

    };
    public static Entity ArcherHero = new Entity()
    {
        Level = 1,
        Health = 100,
        Speed = 1,
        Damage = 30,
        BaseCost = 100,
        SkillDamage = 100,
        Cooldown = 10,
        AttackSpeed = .3f,
        AttackRange = 12,
        BaseLevelUpgradeCost = 100,
        Buff = new Entity
        {
            AttackSpeed = 50,
        }

    };

}

