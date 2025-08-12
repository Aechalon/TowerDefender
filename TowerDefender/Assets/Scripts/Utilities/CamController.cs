using UnityEngine;
using UnityEngine.InputSystem;

public class CamController : MonoBehaviour
{
    /*
    private Vector3 Origin;
    private Vector3 Difference;
    private Vector3 ResetCamera;

    private bool drag = false;

    public Camera cam;


    private void Start()
    {
        ResetCamera = cam.transform.position;
    
    }


    private void LateUpdate()
    {
        if (Mouse.current.leftButton.isPressed)
        {
            Difference = (cam.ScreenToWorldPoint(Mouse.current.position.ReadDefaultValue())) - cam.transform.position;
            if (drag == false)
            {
                drag = true;
                Origin = cam.ScreenToWorldPoint(Mouse.current.position.ReadDefaultValue());
                Origin.z = 30;
            }

        }
        else
        {
            drag = false;
        }

        if (drag)
        {
            cam.transform.position = Origin - Difference ;
        }

        if (Mouse.current.rightButton.isPressed)
            cam.transform.position = ResetCamera;

    }
    */
}