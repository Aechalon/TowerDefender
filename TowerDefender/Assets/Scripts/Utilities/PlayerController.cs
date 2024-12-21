using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Variables")]
    private Ray _ray;
    private RaycastHit _hit;
    public GameObject unitPanel;

    [Header("Settings")]
    [SerializeField]
    private Camera _mainCamera;
    [SerializeField]
    private float _panSpeed = 10.0f;
    [SerializeField]
    private float _zoomSpeed = 5f;

    [SerializeField] private Vector2 _depthBound = new Vector2(-8, 1);
    [SerializeField] private Vector2 _widthBound = new Vector2(-4, 3);
    [SerializeField] private Vector2 _heightBound = new Vector2(12, 2);
    [SerializeField] private LayerMask _ignoreLayers;

    public Vector3 TouchStart { get; private set; }
    public Vector2 TouchPosition{ get; private set; }
    public bool Drag { get; private set; }
    public float MouseScrollY { get; private set; }
    public float GroundZ;

    public InputSystem_Actions PlayerInput { get; private set; }

    private void Awake()
    {
        PlayerInput = new InputSystem_Actions();
        PlayerInput.UI.Scroll.performed += context => MouseScrollY = context.ReadValue<float>();
        PlayerInput.UI.Pinch.performed += Scroll;
        GameManager.Instance.SettingsChanged += OnSettingsChange;
    }
    private void OnSettingsChange()
    {
        _panSpeed = Player.Instance.PanSpeed;
        _zoomSpeed = Player.Instance.ZoomSpeed;
    }

    private void OnEnable()
    {
        PlayerInput.Enable();
    }

    private void OnDisable()
    {
        PlayerInput.Disable();
    }

    private void Update()
    {
        if (PlayerInput.Player.Click.WasPressedThisFrame())
        {
            if (EventSystem.current.IsPointerOverGameObject()) return;
            if (Player.Instance.OnMenu) return;
            if(GameSceneManager.Instance.PlayerReady)
            {
                TouchStart = GetWorldPosition(GroundZ);
                return;
            }
            _ray = Camera.main.ScreenPointToRay(PlayerInput.UI.Touch.ReadValue<Vector2>());
            if (Physics.Raycast(_ray, out _hit, 1000, ~_ignoreLayers))
            {
                 Debug.Log(_hit.collider.name);
                if (_hit.collider.TryGetComponent(out Gate gate))
                {
                    unitPanel.SetActive(true);
                    unitPanel.GetComponent<UnitHandler>().StartCanvas(gate);
                }
                else if (_hit.collider.TryGetComponent(out WallMount wallMount) && Player.Instance.OwnedGold > ArcherUnit.Cost)
                        wallMount.SpawnArcherUnit();
                else
                    TouchStart = GetWorldPosition(GroundZ);
            }
                
        }

        if (Player.Instance.OnMenu) return;
        if (PlayerInput.Player.Click.IsPressed())
        {
            if (EventSystem.current.IsPointerOverGameObject()) return;
            Vector3 direction = TouchStart - GetWorldPosition(GroundZ);


            Vector3 cameraPosition = _mainCamera.transform.position;
            Vector3 desiredDirection = Vector3.Lerp(cameraPosition, cameraPosition + direction, _panSpeed * Time.deltaTime);

            _mainCamera.transform.position = new Vector3(Mathf.Clamp(desiredDirection.x, _widthBound.x, _widthBound.y),
                desiredDirection.y, Mathf.Clamp(desiredDirection.z, _depthBound.x, _depthBound.y));
        }
         HandleMouseScroll(MouseScrollY);
    }

    private Vector3 GetWorldPosition(float z)
    {
        Ray mousePos = _mainCamera.ScreenPointToRay(PlayerInput.UI.Touch.ReadValue<Vector2>());
        Plane ground = new Plane(Vector3.down, new Vector3(0, 0, z));
        float distance;
        ground.Raycast(mousePos, out distance);
        return mousePos.GetPoint(distance);
    }
    private void HandleMouseScroll(float mouseScroll)
    {
        if (mouseScroll == 0) return;
            Vector3 newHeight = Vector3.zero;
        newHeight.y += _zoomSpeed * -mouseScroll;
        Vector3 desiredHeight = Vector3.Lerp(_mainCamera.transform.position, new Vector3(
            _mainCamera.transform.position.x,
            Mathf.Clamp(newHeight.y + _mainCamera.transform.position.y, _heightBound.x, _heightBound.y),
            _mainCamera.transform.position.z),
            _zoomSpeed * Time.deltaTime);
        _mainCamera.transform.position = desiredHeight;
    }

    public void Scroll(InputAction.CallbackContext context)
    {
        if (context.phase != InputActionPhase.Performed)
            return;
        float scrollDistance = -context.ReadValue<Vector2>().y;
        Zoom(scrollDistance);
    }
 
    public void Zoom(float distance)
    {
        distance *= 0.01f;
        HandleMouseScroll(distance);
    }
 

}
