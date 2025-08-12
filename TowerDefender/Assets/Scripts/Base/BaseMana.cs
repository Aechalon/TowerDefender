public class BaseMana 
{
    public const int DefaultMaxMana = 100;
    public int MaxMana = DefaultMaxMana;
    public int Mana = DefaultMaxMana;

    public bool UseMana(int cost)
    {
        if(cost > Mana)
            return false;

        Mana -= cost;
        return true;
    }
    public void RegenMana(int newMana) => Mana = newMana;
    
    public float GetManaNormalized()
    {
        if (Mana <= 0) return 0;
        return Mana / MaxMana;
    }

}
