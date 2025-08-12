public class BaseSpell 
{
    public int MinDamage;
    public int MaxDamage;
    public int Power;
    public int Cost;
    public float Cooldown;
    public float Duration;
    public float Rate;
    public float Speed;

    public enum Type
    {
        Mist,
        SinkHole,
        Lightning,
        None,
    };

}
public class LightningSpell 
{
    public static BaseSpell Attribute = new BaseSpell()
    {
        Duration = 8,
        MinDamage = 20,
        MaxDamage = 300,
        Speed = 5,
        Rate = 1f,
        Cost = 100,
        Cooldown = 6
    };
}
public class SinkHoleSpell
{
    public static BaseSpell Attribute = new BaseSpell()
    {
        Duration = 4,
        MaxDamage = 99999,
        Power = 10,
        Cost = 50,
        Cooldown = 5,
    };
}
public class MistSpell
{
    public static BaseSpell Attribute = new BaseSpell()
    {
        Duration = 5,
        MaxDamage = 3,
        Power = 5,
        Cost = 25,
        Cooldown = 5,
    };
}