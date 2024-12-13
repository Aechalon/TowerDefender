using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Ray _ray;
    private RaycastHit _hit;
    public GameObject unitPanel;

    private void Update()
    {
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (EventSystem.current.IsPointerOverGameObject(PointerInputModule.kMouseLeftId)) return;
            if (Player.Instance.OnMenu) return; 
            _ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(_ray, out _hit))
            {
                if (!_hit.collider.TryGetComponent(out Gate gate)) return;

                unitPanel.SetActive(true);
                unitPanel.GetComponent<UnitHandler>().StartCanvas(gate);

            }

        }
    }



}
