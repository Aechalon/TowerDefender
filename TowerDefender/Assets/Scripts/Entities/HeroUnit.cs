using Pathfinding;
using System.Collections;
using UnityEngine;

public class HeroUnit : MonoBehaviour
{
    public Hero.GateHero HeroType;
    public Mob TargetMob;
    public Gate Gate { get; private set; }
    public Animator Animator { get; private set; }
    public AIPath AIPath { get; private set; }
    public float Cooldown {  get; private set; }
    public int Retry {  get; private set; }

    private void Start()
    {
        Animator = GetComponentInChildren<Animator>();
        AIPath = GetComponent<AIPath>();
        AIPath.OnTargetReachedDelegate += EventOnTargetReached;
        AIPath.OnNewTargetPath += EventOnNewDestination;
        Cooldown = GetBaseCooldown(HeroType) - 7;
        StartCoroutine(WaitForActiveSkill());
        Retry = 3;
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
    private void EventOnTargetReached() => PlayAnimator(AnimationState.Anim.Idle);
    private void EventOnNewDestination() => PlayAnimator(AnimationState.Anim.Walk);

    public void SetGate(Gate owner) => Gate = owner;

    private IEnumerator WaitForActiveSkill()
    {
        while(Cooldown > 0)
        {
            if(TargetMob != null)
            Cooldown -= 1;
            yield return new WaitForSeconds(1);
        }
        Cooldown = GetBaseCooldown(HeroType);
        ActivateActiveSkill();
        yield return new WaitForSeconds(1f);
        AIPath.canMove = true;
        StartCoroutine(WaitForActiveSkill());
    }
    public void AnimEventSetMove(bool state) => AIPath.canMove = state;

    public void ActivateActiveSkill()
    {
        AIPath.canMove = false;
        if(TargetMob != null)
        {
            transform.LookAt(TargetMob.transform.position, transform.forward);
            transform.eulerAngles = new Vector3(0, transform.eulerAngles.y, 0);
            StartCoroutine(IEActivateSkill(HeroType));
        }
   

        Animator.Play(AnimationState.Anim.AttackA.ToString());
    }
    public void Die()
    {
        GetComponent<Rigidbody>().isKinematic = false;
        PlayAnimator(AnimationState.Anim.Die);
        AIPath.canMove = false;
        Destroy(gameObject, 2f);

    }
    public void PlayAnimator(AnimationState.Anim state)
    {
        StartCoroutine(IEPlayAnimator(state));
    }

    private IEnumerator IEPlayAnimator(AnimationState.Anim state)
    {
        yield return new WaitUntil(()=> AIPath.canMove);
        Animator.Play(state.ToString());
    }

    public IEnumerator IEActivateSkill(Hero.GateHero type)
    {
        if(TargetMob == null)
        {
            Retry -= 1;
            if (Retry < 0)
            {
                CancelCast();
                yield break;
            }
            yield return new WaitForSeconds(1);
             StartCoroutine(IEActivateSkill(type));
        }
        Vector3 targetPos = TargetMob.transform.position;

        string skillPrefab = HeroSkill.GetHeroSkill(type);
        Debug.Log(skillPrefab);
        switch(type)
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
    public void CancelCast()
    {
        Retry = 3;
        StopCoroutine(IEActivateSkill(HeroType));
    }
       

}
