using UnityEngine;
using System.Collections.Generic;
public class SkillSphereAOE : Projectile
{
    [SerializeField] private HeroSkill.SkillName _skillName;
    public List<Mob> AffectedMob = new List<Mob>();

    private void Awake()
    {
        LifeSpan(3);
    }

    private void ProcessAffectedMob(Mob mob)
    {
        switch (_skillName)
        {
            case HeroSkill.SkillName.Explosion:
                mob.TakeDamage(Mathf.RoundToInt(Damage), true);
                break;
            case HeroSkill.SkillName.Sleep:
                mob.Stun(Damage);
                break;
        }

    }

    public override void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Mob mob))
        {
            ProcessAffectedMob(mob);

        }
    }
     
    public override void OnCollisionEnter(Collision collision){ }

}