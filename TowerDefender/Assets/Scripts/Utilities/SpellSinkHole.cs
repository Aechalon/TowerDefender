using System.Collections;
using UnityEngine;
public class SpellSinkHole : PlayerSpell
{

    private ToggleAnimation _animationToggle;
    public override void Awake()
    {
        base.Awake();
        _animationToggle = GetComponent<ToggleAnimation>();
    }
    public void OnEnable()
    {
        SFX.Play();
        CancelInvoke(nameof(Die));
        Invoke(nameof(Die), SinkHoleSpell.Attribute.Duration);
        if (_animationToggle == null) return;
        _animationToggle.ToggleState(true);
   
    }
    public override void Die()
    {
        base.Die();
        _animationToggle.ToggleState(false);
    }
    public void ProcessMob(Mob mob)
    {
        if (!mob.gameObject.activeSelf) return;

        StartCoroutine(IEPullToCenter(mob.transform));
        mob.SetCollider(false);
        mob.TakeDamage(SinkHoleSpell.Attribute.MaxDamage, true, 1);

    }
    private IEnumerator IEPullToCenter(Transform mob)
    {
        Vector3 gravity = new Vector3(0, -SinkHoleSpell.Attribute.Power * .5f, 0);
        while (true)
        {
            mob.transform.position = Vector3.Lerp(mob.transform.position, 
                transform.position + gravity, (SinkHoleSpell.Attribute.Power * .1f) * Time.deltaTime);
            if (Vector3.Distance(mob.transform.position, transform.position) < .3f)
            break;
            yield return new WaitForSeconds(.01f);
        }

    }
    private void OnTriggerEnter(Collider collider)
    {
        if (collider.TryGetComponent(out Mob mob))
        {
            ProcessMob(mob);
        }
    }
    


}
