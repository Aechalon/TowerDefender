using Pathfinding;
using UnityEngine;


public class HeroUnit : MonoBehaviour
{
    private Animator _animator;
    private AIPath _pathing;

    private void Awake()
    {
        _animator = GetComponentInChildren<Animator>();
        _pathing = GetComponent<AIPath>();
        _pathing.OnTargetReachedDelegate += EventOnTargetReached;
        _pathing.OnNewTargetPath += EventOnNewDestination;
    }
    private void EventOnTargetReached() => PlayAnimator(AnimationState.Anim.Idle);
    private void EventOnNewDestination() => PlayAnimator(AnimationState.Anim.Walk);
    public void ActivateActiveSkill()
    {
        PlayAnimator(AnimationState.Anim.AttackA);
    }


    private void PlayAnimator(AnimationState.Anim state) =>
        _animator.Play(state.ToString());

    
  


   


}
