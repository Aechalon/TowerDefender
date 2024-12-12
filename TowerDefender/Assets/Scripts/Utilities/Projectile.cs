using System.Collections;

using UnityEngine;


public class Projectile : MonoBehaviour
{
    [SerializeField] private float _arcOffset = 2.0f;
    [SerializeField] private bool _curve = false;
    [SerializeField] private ParticleSystem _dmgFX;
    private bool _isFlying = false;
    public IEnumerator Fly(Vector3 startPos, Vector3 targetPos, float speed)
    {
        float amount = 0;
        float target = 1;

        while (amount != target)
        {
            //ler amount
            amount = Mathf.MoveTowards(amount, target, speed * Time.deltaTime);

            if (_curve)
            {
                //Find Relative Center of arc
                Vector3 center = (startPos + targetPos) * 0.5f;
                center -= new Vector3(0, _arcOffset, 0);

                // Interpolate over the arc relative to center
                Vector3 startRelCenter = startPos - center;
                Vector3 targetRelCenter = targetPos - center;

                //Slerp target
                transform.position = Vector3.Slerp(startRelCenter, targetRelCenter, amount);
                transform.position += center;

                Debug.DrawRay(transform.position, transform.up, Color.red);
            }

            else
            {
                if (transform == null) yield return null;
                transform.position = Vector3.Lerp(startPos, targetPos, amount);
                transform.LookAt(targetPos);
                Debug.DrawLine(startPos, targetPos, Color.green);
            }

            yield return null;
        }

//        Instantiate(_dmgFX, targetPos, Quaternion.identity);
        Destroy(gameObject);
    }

    public IEnumerator Fly2(Vector3 startPos, Vector3 targetPos, float speed)
    {
        if(_isFlying) 
        {
            yield break;
        }
        _isFlying = true;
        float amount = 0;
        float target = 1;
        float timeout = 5.0f; // Max lifetime for the arrow
        float elapsedTime = 0f;

        while (amount != target && elapsedTime < timeout)
        {
            //ler amount
            amount = Mathf.MoveTowards(amount, target, speed * Time.deltaTime);
            elapsedTime += Time.deltaTime;
            Debug.Log($"Arrow {gameObject.name} launched from {startPos} to {targetPos}");
            if (_curve)
            {
                //Find Relative Center of arc
                Vector3 center = (startPos + targetPos) * 0.5f;
                center -= new Vector3(0, _arcOffset, 0);

                // Interpolate over the arc relative to center
                Vector3 startRelCenter = startPos - center;
                Vector3 targetRelCenter = targetPos - center;

                //Slerp target
                transform.position = Vector3.Slerp(startRelCenter, targetRelCenter, amount);
                transform.position += center;

                Debug.DrawRay(transform.position, transform.up, Color.red);
            }

            else
            {
                transform.position = Vector3.Lerp(startPos, targetPos, amount);
                transform.LookAt(targetPos);
                Debug.DrawLine(startPos, targetPos, Color.green);
            }

            yield return null;
        }
        if (elapsedTime >= timeout)
        {
            Debug.LogWarning($"Arrow {gameObject.name} timed out!");
        }

    //    Instantiate(_dmgFX, targetPos, Quaternion.identity);
        ResetProjectile();
        Debug.Log($"Arrow {gameObject.name} hit target. Releasing to pool.");
        _isFlying = false;
    }

    private void ResetProjectile()
    {
        Debug.Log($"Resetting arrow: {gameObject.name}");
        StopAllCoroutines();
        transform.position = Vector3.zero;
        transform.rotation = Quaternion.identity;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Mob mob))
        {
            mob.TakeDamage(20);
            Destroy(gameObject);
        }
    }

}
