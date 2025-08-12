using System.Collections;
using UnityEngine;

public class ModelViewController : MonoBehaviour
{
    public Transform TargetObject;

    public Vector3 DefaultPosition { get; private set; }
    public Vector3 DefaultRotation { get; private set; }

    public void Start()
    {
        DefaultPosition = transform.position;
        DefaultRotation = transform.eulerAngles;

    }
    public void SetState(bool state)
    {
        if(state)
        {
            StartCoroutine(RotateAround());
            return;
        }
        StopAllCoroutines();
    }

    public IEnumerator RotateAround()
    {
        transform.SetPositionAndRotation(DefaultPosition, Quaternion.Euler(DefaultRotation));
        while (true)
        {
            transform
                .RotateAround(TargetObject.transform.position, 
                Vector3.up,
                 GameSettings.ModelViewerSpeed
                 * Time.deltaTime);
         //   transform.LookAt(TargetObject);
            yield return new WaitForEndOfFrame();
        }

    }
}
