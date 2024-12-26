using Pathfinding;
using System.Collections;
using UnityEngine;

public class HeroUnit : MonoBehaviour
{
    public Hero.GateHero HeroType;
    public Gate Gate { get; private set; }
    public Mob TargetMob;
    public Animator Animator { get; private set; }
    public AIPath AIPath { get; private set; }
    public ParticleSystem VFX { get; private set; }
    public int Retry { get; private set; }
    public float Cooldown {  get; private set; }
    public bool CanMove { get; private set; }
    public bool Dead { get; private set; }

    private void Start()
    {
        VFX = GetComponentInChildren<ParticleSystem>();
        Animator = GetComponentInChildren<Animator>();
        AIPath = GetComponent<AIPath>();
        VFX.Stop();
        AIPath.OnTargetReachedDelegate += EventOnTargetReached;
        AIPath.OnNewTargetPath += EventOnNewDestination;
        Cooldown = GetBaseCooldown(HeroType) - 7;
        StartCoroutine(WaitForActiveSkill());
        Retry = 3;
    }

    public void SetGate(Gate owner) => Gate = owner;
    public void PlayAnimator(AnimationState.Anim state) => Animator.Play(state.ToString());
    public void DisableMovement(bool state)
    {
        AIPath.canMove = !state;
        CanMove = !state;
    }

    private float GetBaseCooldown(Hero.GateHero hero)
    {
        return hero switch
        {
            Hero.GateHero.ArcherHero => Hero.ArcherHero.Cooldown,
            Hero.GateHero.BomberHero => Hero.BomberHero.Cooldown,
            Hero.GateHero.HealerHero => Hero.HealerHero.Cooldown,
            _ => Hero.ArcherHero.Cooldown
        };

    }
    private void EventOnTargetReached()
    {
        if(Dead) return;
        PlayAnimator(Cooldown > 0 ?
        AnimationState.Anim.Meditate : AnimationState.Anim.Idle);
    }

    private void EventOnNewDestination()
    {
        if (Dead) return;
        PlayAnimator(Cooldown > 0 ? AnimationState.Anim.Meditate :
        CanMove ? AnimationState.Anim.Walk : AnimationState.Anim.Idle);
    }

    private IEnumerator WaitForActiveSkill()
    {
        if (Cooldown < 1) yield break;
        VFX.Play();
        DisableMovement(true);    
        while (Cooldown > 0)
        {
            Cooldown -= 1;
            if (Cooldown == 0)
                break;
            yield return new WaitForSeconds(1);
        }
        DisableMovement(false);
        VFX.Stop();
        yield break;
    }
  

    public void ActivateSkill(Mob mob)
    {
        StartCoroutine(IEActivateSkill(mob));
        TargetMob = mob;

    }
    public IEnumerator IEActivateSkill(Mob mob)
    {
        yield return new WaitUntil(() => Cooldown < 1);
        DisableMovement(false);
  
        if (TargetMob == null)
            yield break;
        
        if (mob != null)
        {
            transform.LookAt(mob.transform.position);
            transform.eulerAngles = new Vector3(0, transform.eulerAngles.y, 0);
            StartCoroutine(IEActivateSkill(HeroType, mob.transform.position));
        }
        Cooldown = GetBaseCooldown(HeroType);
        Animator.Play(AnimationState.Anim.AttackA.ToString());
        StartCoroutine(WaitForActiveSkill());
    }
    public void Die()
    {
        Dead = true;
        GetComponent<Rigidbody>().isKinematic = false;
        PlayAnimator(AnimationState.Anim.Die);
        DisableMovement(false);
        Destroy(gameObject, 2f);

    }

    public IEnumerator IEActivateSkill(Hero.GateHero type, Vector3 mobPosition)
    {

        Vector3 targetPos = mobPosition;

        string skillPrefab = HeroSkill.GetHeroSkill(type);
        Debug.Log(skillPrefab);
        yield return new WaitForSeconds(.5f);
        switch (type)
        {
            case Hero.GateHero.ArcherHero:
                Mob highestHPMob = null;
                foreach (Gate gate in Player.Instance.Gate)
                    foreach (Mob mob in gate.TargetPool)
                    {
                        if (highestHPMob == null)
                            highestHPMob = mob;
                        if (mob.Health > highestHPMob.Health)
                            highestHPMob = mob;
                    }

                if (highestHPMob == null) yield break;
                int numberOfArrows = Hero.ArcherHero.BaseLevel + 2;
                for(int i = 0; i < numberOfArrows; i++)
                    if(highestHPMob != null)
                    {
                        SkillHomingProjectile projectile = Instantiate(Resources.Load<GameObject>(skillPrefab),
                        transform.position, transform.rotation).GetComponent<SkillHomingProjectile>();
                        projectile.SetTarget(targetPos);
                        projectile.Launch(transform.position);
                        yield return new WaitForSeconds(.1f);
                    }
                
                break;
            case Hero.GateHero.BomberHero:
                Instantiate(Resources.Load(skillPrefab), targetPos, transform.rotation);
                break;
            case Hero.GateHero.HealerHero:
                Instantiate(Resources.Load(skillPrefab), targetPos, transform.rotation);
                break;
            default:
                Debug.Log("Hero Type Invalid");
                yield break;

        }
      

    }

       

}
