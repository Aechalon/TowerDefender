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
    public virtual void SetPassive() 
    { 
        if (PassiveCol == null) return;
    }

    public override void SetupMob()
    {
        _ = SetupBossAsync();
    }

    public virtual async Task SetupBossAsync()
    {
        await SpawnPassive();
        SetPassive();
        base.SetupMob();
    }

    public virtual void SetupBoss()
    {
        _ = SetupBossAsync();
   
    }


    public override void PerformTaunt()
    {
        if (Stats.OnTaunt || !gameObject.activeInHierarchy) return;
        base.PerformTaunt();

        if (TauntCoroutine != null)
        {
            StopCoroutine(TauntCoroutine);
        }
        TauntCoroutine = StartCoroutine(IETaunt());
    }

    public async Task SpawnPassive()
    {
        PassiveCol = (await AssetLoader.Instance.Spawn(GameResourcePath.PassiveColliderPPath, transform.position, transform.rotation, transform))
            .GetComponent<PassiveCollider>();
        float r = Stats.PassiveRange;
        PassiveCol.transform.localScale = new Vector3(r, r, r); 
            
        if (PassiveCol != null)
        {
            PassiveCol.gameObject.SetActive(false);

            if (PassiveTauntCoroutine != null)
            {
                StopCoroutine(PassiveTauntCoroutine);
            }
            
            // Only start the coroutine if the GameObject is active
            if (gameObject.activeInHierarchy)
            {
                PassiveTauntCoroutine = StartCoroutine(IEPerformTaunt());
            }
        }
    }

    public IEnumerator IEPerformTaunt()
    {
        if (Stats == null || !gameObject.activeInHierarchy) yield break;
        
        while (!Stats.HasDied && gameObject.activeInHierarchy)
        {
            float time = Stats.PassiveRate;
            while (time > 0 && !Stats.HasDied && gameObject.activeInHierarchy)
            {
                time -= Time.deltaTime;
                yield return null;
            }

            if (!Stats.HasDied && gameObject.activeInHierarchy)
            {
                PerformTaunt();
            }
        }
        
        // Only set to null when the boss dies or becomes inactive
        PassiveTauntCoroutine = null;
    }

    public virtual IEnumerator IETaunt()
    {
        // Implement in derived classes
        yield break;
    }

    public void CastSpell(float delay)
    {
        if (!gameObject.activeInHierarchy) return;
        
        if (SpellCoroutine != null)
        {
            StopCoroutine(SpellCoroutine);
        }
        SpellCoroutine = StartCoroutine(IECastSpell(delay));
    }

    public virtual IEnumerator IECastSpell(float delay)
    {
        if (!gameObject.activeInHierarchy) yield break;
        
        // Implement in derived classes
        yield break;
    }

    public void Attack(float delay)
    {
        if (!gameObject.activeInHierarchy) return;
        
        if (AttackCoroutine != null)
        {
            StopCoroutine(AttackCoroutine);
        }
        AttackCoroutine = StartCoroutine(IEAttack(delay));
    }

    protected virtual IEnumerator IEAttack(float delay)
    {
        if (!gameObject.activeInHierarchy) yield break;
        
        // Implement in derived classes
        yield break;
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
