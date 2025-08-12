using System.Collections.Generic;
using UnityEngine;

public class PlayerSpell : MonoBehaviour
{
    public BaseSpell.Type SpellType;
    public List<Mob> AffectedMob;
    public ParticleSystem[] VFX {  get; private set; }
    public AudioSource SFX { get; private set; }

    public virtual void Awake()
    {
        SFX = GetComponent<AudioSource>();
        AudioManager.Instance.AddSFX(SFX);
        VFX = GetComponentsInChildren<ParticleSystem>();
    }
 
    public virtual void Die()
    {
        AffectedMob.Clear();
        foreach (ParticleSystem vfx in VFX)
            vfx.Stop();
           
    }   


}
