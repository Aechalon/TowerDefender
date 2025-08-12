using System.Collections;
using UnityEngine;
public class SpellLightning : PlayerSpell
{
    public bool DestinationReached { get; private set; }

    public void OnEnable()
    {
        SFX.Play();
        transform.position =  GameSettings.BaseLightningSpawn;
        StartCoroutine(IEMove());
        CancelInvoke(nameof(Die));
        Invoke(nameof(Die), LightningSpell.Attribute.Duration);
    }   
    private IEnumerator IEMove()
    {
        Vector3 direction =
            transform.position +  GameSettings.BaseLightningDir;

        while (true)
        {
            if (Vector3.Distance(transform.position, direction) < 1f)            
                break;
            
            transform.position =
            Vector3.MoveTowards(transform.position, direction,
            LightningSpell.Attribute.Speed * Time.deltaTime);
            yield return new WaitForSeconds(.02f);
        }
    }
    private void OnTriggerEnter(Collider collider)
    {
        if (collider.TryGetComponent(out Mob mob))
        {
            if(!AffectedMob.Contains(mob))
            {
                ProcessMob(mob, true);
                AffectedMob.Add(mob);
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out Mob mob))
        {
            if (AffectedMob.Contains(mob))
            {
                ProcessMob(mob, false);
                AffectedMob.Remove(mob);
            }
        }
    }

    private void ProcessMob(Mob mob, bool state)
    {
        if (state)  
            StartCoroutine(IEProcessAffectedMob(mob));
        else
            StopCoroutine(IEProcessAffectedMob(mob));
    }
    private IEnumerator IEProcessAffectedMob(Mob mob)
    {
        yield return new WaitForEndOfFrame();
        float time = 0;
        while (true)
        {
            if (mob == null) break;
            int randomDamage = Random.Range(LightningSpell.Attribute.MinDamage,
                    LightningSpell.Attribute.MaxDamage);
            if (mob.gameObject.activeSelf)
                mob.TakeDamage(randomDamage, true);
            yield return new WaitForSeconds(LightningSpell.Attribute.Rate);
            time += 1;
            if(time >= LightningSpell.Attribute.Duration -1)
                break;
        }
        AffectedMob.Clear();
    }


}
