using System.Collections;
using UnityEngine;

public class MeleeMob : Mob
{
    public Gate TargetGate { get; private set; }

    private IEnumerator AttackTarget()
    {
        while (TargetGate.Health > 0)
        {
            DisableMovement(true);
            int attackType = Random.Range(0, 4);
            PlayAnimator(attackType < 2 ? AIAnimatorState.AttackA : AIAnimatorState.AttackB);
            TargetGate.TakeDamage(Damage);
            yield return new WaitForSeconds(AttackSpeed);

        }
        if(TargetGate.Health <= 0)
        {
            DisableMovement(false);
            yield return null;
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Gate gate))
        {
            Debug.Log("Gate Detected");
            TargetGate = gate;
            StartCoroutine(AttackTarget());

        }
    }


}
