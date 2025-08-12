using System;

[Serializable]
public class Entity
{
    public int Level = 1;
    public int Health;
    public int Armor;
    public int MagicResist;
    public int HealthRegen;
    public int Damage;
    public float AttackSpeed;
    public float AttackRange;
    public float Cooldown;
    public float Speed;
    public float SkillDamage;
    public float SkillDuration;
    public float PassiveRate;
    public float PassiveDuration;
    public float PassiveRange;
    public int BaseLevelUpgradeCost;
    public int BaseDamageUpgradeCost;
    public int BaseSpeedUpgradeCost;
    public int BaseCost;
    public int Gold;
    public Mob.MobType Type;

    public bool Attacked = false;
    public bool IsAttacking = false;
    public bool IsStunned = false;
    public bool IsBlind = false;
    public bool IsWithinRange = false;
    public bool OnRegen = false;
    public bool OnTaunt = false;
    public bool HasDied = false;
    public bool MovementStopped = false;

    public Entity Buff = null;

    public void Refresh()
    {
        Attacked = false;
        IsAttacking = false;
        IsStunned = false;
        IsBlind = false;
        IsWithinRange = false;
        OnRegen = false;
        OnTaunt = false;
        HasDied = false;
        MovementStopped = false;
    }

    public Entity Class()
    {
        return new Entity()
        {
            Level = this.Level,
            Health = this.Health,
            Armor = this.Armor,
            MagicResist = this.MagicResist,
            HealthRegen = this.HealthRegen,
            Damage = this.Damage,
            AttackSpeed = this.AttackSpeed,
            AttackRange = this.AttackRange,
            Cooldown = this.Cooldown,
            Speed = this.Speed,
            SkillDamage = this.SkillDamage,
            SkillDuration = this.SkillDuration,
            PassiveRate = this.PassiveRate,
            PassiveDuration = this.PassiveDuration,
            PassiveRange = this.PassiveRange,
            Gold = this.Gold,
            Type = this.Type,
            
 
            Attacked = this.Attacked,
            IsAttacking = this.IsAttacking,
            IsStunned = this.IsStunned,
            IsBlind = this.IsBlind,
            IsWithinRange = this.IsWithinRange,
            OnRegen = this.OnRegen,
            OnTaunt = this.OnTaunt,
            HasDied = this.HasDied,
            MovementStopped = this.MovementStopped,
            

            Buff = this.Buff?.Class() // Clone buff if it exists
        };
    }
}