public class Unit
{
    public static int Multiplier = 1;

    public static Entity Archer = new Entity()
    {
        Health = 100,
        Speed = 1,
        AttackSpeed = 2,
        AttackRange = 15,
        Damage = 50,
        BaseDamageUpgradeCost = 100,
        BaseSpeedUpgradeCost = 500,
        BaseCost = 20

    };

    public static Entity Cannon = new Entity()
    {
        Health = 100,
        Speed = 0,
        AttackSpeed = 5,
        AttackRange = 12,
        Damage = 80,
        BaseDamageUpgradeCost = 100,
        BaseSpeedUpgradeCost = 500,
        BaseCost = 30

    };

}
