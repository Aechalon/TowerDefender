using UnityEngine;
using System.Collections.Generic;
using System.Collections;
public class SkillSphereAOE : MonoBehaviour
{
    [SerializeField] private HeroSkill.SkillName _skillName;
    public List<Mob> AffectedMob = new List<Mob>();

    private void Awake()
    {
        LifeSpan(3);
    }

    private void ProcessAffectedMob(List<Mob> mobs)
    {
        switch (_skillName)
        {
            case HeroSkill.SkillName.Explosion:
                foreach (Mob mob in mobs)
                    if (mob != null)
                        mob.TakeDamage(Mathf.RoundToInt(Hero.BomberHero.BaseSkillDamage));
               
                break;
            case HeroSkill.SkillName.Sleep:
                foreach (Mob mob in mobs)
                  if(mob != null)
                        mob.Stunned(Hero.HealerHero.BaseSkillDamage);
                  
                break;
        }
        GetComponent<SphereCollider>().enabled = false;
    }
    private IEnumerator IEProcessAffectedMob()
    {
        yield return new WaitForEndOfFrame();
        if (AffectedMob.Count < 0) yield break;
        ProcessAffectedMob(AffectedMob);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Mob mob))
        {
            AffectedMob.Add(mob);    
            StartCoroutine(IEProcessAffectedMob());
        }

    }

    public void LifeSpan(float time) => Destroy(gameObject, time);


}