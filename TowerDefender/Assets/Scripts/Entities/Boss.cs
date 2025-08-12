using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

public class Boss : Mob
{
    public int AttackType;
    public Vector3 AttackTypeRange = new Vector3(6, 8, 10);

    protected Coroutine AttackCoroutine;
    protected Coroutine TauntCoroutine;
    protected Coroutine SpellCoroutine;
    protected Coroutine PassiveTauntCoroutine;

    protected PassiveCollider PassiveCol;
    protected ParticleSystem VFXPassive;
    protected SkillSphereAOE AOESkill;

    public virtual void DealDamage() { }
    public virtual void SetPassive() { }

    public virtual void SetupBoss()
    {
        _ = SpawnPassive();
        SetPassive();
        base.SetupMob();
        
    }


    public override void PerformTaunt()
    {
        if (Stats.OnTaunt) return;
        base.PerformTaunt();

        if (TauntCoroutine != null)
        {
            StopCoroutine(TauntCoroutine);
        }
        TauntCoroutine = StartCoroutine(IETaunt());
    }

    public async Task SpawnPassive()
    {
        PassiveCol = (await AssetLoader.Instance.Spawn(GameResourcePath.ArcherGateUnitPPath, transform.position, transform.rotation))
            .GetComponent<PassiveCollider>();
        PassiveCol.gameObject.SetActive(false);

        if (PassiveTauntCoroutine != null)
        {
            StopCoroutine(PassiveTauntCoroutine);
        }
        PassiveTauntCoroutine = StartCoroutine(IEPerformTaunt());
    }

    public IEnumerator IEPerformTaunt()
    {
        try
        {
            float time = BossMob.Knight.PassiveRate;
            while (time > 0 && !Stats.HasDied)
            {
                time -= Time.deltaTime;
                yield return null;
            }

            if (!Stats.HasDied)
            {
                PerformTaunt();
            }
        }
        finally
        {
            PassiveTauntCoroutine = null;
        }
    }

    public virtual IEnumerator IETaunt()
    {
        try
        {
            // Implement in derived classes
            yield break;
        }
        finally
        {
            TauntCoroutine = null;
        }
    }

    public void CastSpell(float delay)
    {
        if (SpellCoroutine != null)
        {
            StopCoroutine(SpellCoroutine);
        }
        SpellCoroutine = StartCoroutine(IECastSpell(delay));
    }

    public virtual IEnumerator IECastSpell(float delay)
    {
        try
        {
            // Implement in derived classes
            yield break;
        }
        finally
        {
            SpellCoroutine = null;
        }
    }

    public void Attack(float delay)
    {
        if (AttackCoroutine != null)
        {
            StopCoroutine(AttackCoroutine);
        }
        AttackCoroutine = StartCoroutine(IEAttack(delay));
    }

    protected virtual IEnumerator IEAttack(float delay)
    {
        try
        {
            // Implement in derived classes
            yield break;
        }
        finally
        {
            AttackCoroutine = null;
        }
    }

    public override void Die()
    {
        if (AttackCoroutine != null) StopCoroutine(AttackCoroutine);
        if (TauntCoroutine != null) StopCoroutine(TauntCoroutine);
        if (SpellCoroutine != null) StopCoroutine(SpellCoroutine);
        if (PassiveTauntCoroutine != null) StopCoroutine(PassiveTauntCoroutine);

        AttackCoroutine = null;
        TauntCoroutine = null;
        SpellCoroutine = null;
        PassiveTauntCoroutine = null;

        // Clean up VFX and other components
        if (VFXPassive != null)
        {
            VFXPassive.Stop();
        }

        if (PassiveCol != null)
        {
            PassiveCol.gameObject.SetActive(false);
        }

        base.Die();
    }

    private void OnDisable()
    {
        if (AttackCoroutine != null) StopCoroutine(AttackCoroutine);
        if (TauntCoroutine != null) StopCoroutine(TauntCoroutine);
        if (SpellCoroutine != null) StopCoroutine(SpellCoroutine);
        if (PassiveTauntCoroutine != null) StopCoroutine(PassiveTauntCoroutine);

        AttackCoroutine = null;
        TauntCoroutine = null;
        SpellCoroutine = null;
        PassiveTauntCoroutine = null;
    }
}
