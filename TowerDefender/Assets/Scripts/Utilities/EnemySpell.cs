using System.Collections;
using UnityEngine;

public class EnemySpell : MonoBehaviour
{
    public float Damage { get; private set; }
    public bool Casted { get; private set; }
    public float DamageDuration = 2;
    private void Awake()
    {
        Casted = false;
        LifeSpan(DamageDuration + 1);
    }
    public void SetDamage(float damage) => Damage = damage;
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Gate gate))
        {
            if (Casted) return;
            Casted = true;
            foreach (ParticleSystem particle in transform.GetComponentsInChildren<ParticleSystem>())
            {
                particle.Stop();
                if (particle.isPlaying) return;
                var main = particle.main;
                main.duration = DamageDuration;
                particle.Play();
            }
            StartCoroutine(IEContinousDamage(gate));

        }
    }
    private IEnumerator IEContinousDamage(Gate gate)
    {
        float elapsedTime = 0;
        while (elapsedTime < DamageDuration)
        {
            gate.TakeDamage(Mathf.RoundToInt(Damage));
            yield return new WaitForSeconds(0.1f);
            elapsedTime += 0.1f;
        }
    }
    public void LifeSpan(float time) => gameObject.SetActive(false);
}
