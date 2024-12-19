using UnityEngine;

public class CannonUnit : MonoBehaviour
{
    public Transform FirePoint {  get; private set; }
    public Transform Muzzle {  get; private set; }
    public Mob TargetMob { get; private set; }
    private void Awake()
    {
        FirePoint = transform.GetChild(transform.childCount-1);
        Muzzle = transform.GetChild(0).transform.GetChild(0);
    }
    public void SetTarget(Mob mob) => TargetMob = mob;

    public void LookAtTarget(Mob mob)
    {
        Muzzle.transform.LookAt(mob.transform.position, transform.forward);
        Muzzle.transform.eulerAngles = new Vector3(0, Muzzle.transform.eulerAngles.y, 0);
    }

   
}
