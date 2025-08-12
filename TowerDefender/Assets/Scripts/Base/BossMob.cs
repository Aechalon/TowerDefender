public class BossMob
{
    public static Entity Knight = new Entity()
    {
        Health = 1000,
        Damage = 35,
        Speed = 1f,
        AttackSpeed = 1f,
        AttackRange = 2f,
        SkillDamage = 10,
        SkillDuration = 3,
        PassiveDuration = 3,
        PassiveRange = 15,
        PassiveRate = 7,
        Gold = 50,
        Type = Mob.MobType.Boss,
        Buff = new Entity()
        {
            Health = 100,
            Speed = 1,
        }
    };
    public static Entity Archer = new Entity()
    {
        Health = 800,
        Damage = 50,
        Speed = 1.2f,
        AttackSpeed = 1f,
        AttackRange = 10f,
        SkillDamage = 10,
        SkillDuration = 3,
        PassiveDuration = 3,
        PassiveRange = 15,
        PassiveRate = 5,
        Gold = 50,
        Type = Mob.MobType.Boss,
        Buff = new Entity()
        {
            AttackSpeed = .5f,
            Damage = 50,
        }
    };


}
