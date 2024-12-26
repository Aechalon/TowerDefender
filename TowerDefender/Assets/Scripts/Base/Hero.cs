public class Hero{

    public enum GateHero
    {
        ArcherHero,
        BomberHero,
        HealerHero,
        Empty,
    }

    public class BomberHero 
    {
        public static int BaseDamage = 80;
        public static int BaseCost = 100;
        public static int BaseUpgradeCost = 100;
        public static int BaseLevel = 1;
        public static float BaseSkillDamage = 100;
        public static float Cooldown = 10;
        public static float BaseAttackSpeed = 1f;
        public static float BaseAttackRange = 10;
        public static float AttackSpeedBuff = 0f;
        public static float DefenceBuff = 0f;
        public static float DamageBuff = 100f;
    }
    public class HealerHero 
    {
        public static int BaseDamage = 20;
        public static int BaseCost = 100;
        public static int BaseUpgradeCost = 100;
        public static int BaseLevel = 1;
        public static float BaseSkillDamage = 5;
        public static float Cooldown = 10;
        public static float BaseAttackSpeed = .3f;
        public static float BaseAttackRange = 10;
        public static float AttackSpeedBuff = 0f;
        public static float DefenceBuff = .10f;
        public static float DamageBuff = 0f;
    }
    public class ArcherHero 
    {
        public static int BaseDamage = 30;
        public static int BaseCost = 100;
        public static int BaseUpgradeCost = 100;
        public static int BaseLevel = 1;
        public static float BaseSkillDamage = 100;
        public static float Cooldown = 10;
        public static float BaseAttackSpeed = .3f;
        public static float BaseAttackRange = 10;
        public static float AttackSpeedBuff = 50f;
        public static float DefenceBuff = 0f;
        public static float DamageBuff = 0f;

    }
}

