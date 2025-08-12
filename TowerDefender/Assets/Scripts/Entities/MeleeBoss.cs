using System.Collections;
using UnityEngine;

public class MeleeBoss : Boss
{
    public override void PerformTaunt()
    {
        if (Stats.OnTaunt) return;
        base.PerformTaunt();
        StartCoroutine(IETaunt());
    }

    public override IEnumerator IECastSpell(float delay)
    {
        Vector3 spawnArea = TargetGate.transform.position + AttackOffset;
        VFXPassive.Play();
        yield return new WaitForSeconds(delay);
        if (TargetGate == null) yield break;
        AOESkill.gameObject.SetActive(true);
        AOESkill.transform.position = spawnArea;
        AOESkill.SetTarget(spawnArea, false);
        SkillEffect();

        VFXPassive.Stop();
        AttackCoroutine = null;
    }

    public override IEnumerator IETaunt()
    {
        PassiveCol.gameObject.SetActive(true);
        DisableMovement(true);
        PassiveCol.SFX.Play();
        PlayAnimator(CharacterAnimationState.Anim.Taunt);
        yield return new WaitUntil(() => !Stats.OnTaunt);
        DisableMovement(false);
        PassiveCol.gameObject.SetActive(false);
        StartCoroutine(IEPerformTaunt());

    }

    public virtual void SkillEffect() { }
}
