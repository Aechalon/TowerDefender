using UnityEngine;
public class PassiveCollider : MonoBehaviour
{
    public Mob Owner;
    public int MaxRadius;
    public float Duration;
    public string SFXPath;
    public Entity Buff;
    public SphereCollider SphereCollider { get; private set; }
    public AudioSource SFX { get; private set; }
    private void Awake()
    {
        SphereCollider = GetComponent<SphereCollider>();
        SFX = GetComponent<AudioSource>();
    }
    private async void Start()
    {
        AudioManager.Instance.AddSFX(SFX);
        if (SFXPath == string.Empty) return;
        SFX.clip = await AssetLoader.Instance.Load<AudioClip>(SFXPath);
        SphereCollider.radius = MaxRadius;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Mob mob))
        {
            if (mob != Owner)
            mob.ModifyStats(Buff, Duration); 
        } 
    }
 
}
