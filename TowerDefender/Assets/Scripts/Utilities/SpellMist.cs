using UnityEngine;
public class SpellMist : PlayerSpell
{
    public override void Awake()
    {
        base.Awake();
    }
    public void OnEnable()
    {
        SFX.Play();
        CancelInvoke(nameof(Die));
        Invoke(nameof(Die), MistSpell.Attribute.Duration);
        transform.position =  GameSettings.BaseMistSpawn;
    }
    public override void Die()
    {
        base.Die();
    }
    public void ProcessMob(Mob mob)
    {
        if (mob.gameObject.activeSelf)
        {
           mob.Blind(GenerateRandomLocation(mob.transform.position),
               MistSpell.Attribute.Duration);
        }
    }
    private Vector3[] GenerateRandomLocation(Vector3 originalPos)
    {
        int vector = MistSpell.Attribute.MaxDamage;
        Vector3[] maxLocation = new Vector3[MistSpell.Attribute.Power];
        for (int i = 0; i < MistSpell.Attribute.Power - 1; i++)
            maxLocation[i] = originalPos + new Vector3(
                Random.Range(-vector, vector),
                Random.Range(-vector, vector),
                Random.Range(-vector, vector)
                );
        return maxLocation;
    }
    private void OnTriggerEnter(Collider collider)
    {
        if (collider.TryGetComponent(out Mob mob))
        {
            ProcessMob(mob);
        }
    }
    


}
