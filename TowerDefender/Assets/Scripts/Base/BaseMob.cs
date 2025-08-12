public class BaseMob
{
    public static Entity Swordsman = new Entity() {

        Health = 150,
        Damage = 30,
        Speed = 1f,
        AttackSpeed = 2f,
        AttackRange = 2f,
        Gold = 1,
        Type = Mob.MobType.Swordsman,
    };
    public static Entity Archer = new Entity(){

        Health = 100,
        Damage = 25,
        Speed = 1.5f,
        AttackSpeed = 3f,
        AttackRange = 8f,
        Gold = 2,
        Type = Mob.MobType.Archer,
    };
    public static Entity Wizard = new Entity(){

        Health = 100,
        Damage = 50,
        Speed = 1.2f,
        AttackSpeed = 3f,
        AttackRange = 8f,
        Gold = 3,
        Type = Mob.MobType.Wizard,
    };
    public static Entity Tank = new Entity(){

        Health = 250,
        Damage = 10,
        Speed = 1f,
        AttackSpeed = 3f,
        AttackRange = 2f,
        Gold = 4,
        Type = Mob.MobType.Tank,
    };

}
