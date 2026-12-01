using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine;


public class PlayerController : MonoBehaviour
{
    [Header("Camera Settings")]
    [SerializeField] private Camera _mainCamera;
    [SerializeField] private float _panSpeed = 10.0f;
    [SerializeField] private float _minCameraHeight = 2f; 
    [SerializeField] private float _maxCameraHeight = 12f;
    [SerializeField] private float _zoomSpeed = 5f;
    [SerializeField] private float _panRestrictionMultiplier = 1.5f;  

    [Header("Movement Bounds")]
    [SerializeField] private Vector2 _depthBound = new Vector2(-8, 1);
    [SerializeField] private Vector2 _widthBound = new Vector2(-4, 3);
    [SerializeField] private LayerMask _ignoreLayers;

    private Ray _ray;
    private RaycastHit _hit;


    public Vector3 TouchStart { get; private set; }
    public bool SkillActivated;
    public bool Drag { get; private set; }
    public float MouseScrollY { get; private set; }
    public float GroundZ;
    public string WallTransformName { get; private set; }
    public InputSystem_Actions PlayerInput { get; private set; }
    public static PlayerController Instance;
    private void Awake()
    {
        Instance = this;
        SetupInputSystem();
    }
    public void Start()
    {
        WallTransformName = GameSceneManager.Instance.WallTransform.name;
        GameManager.Instance.SettingsChanged += OnSettingsChanged;
    }

    private void SetupInputSystem()
    {
        PlayerInput = new InputSystem_Actions();
        PlayerInput.UI.Scroll.performed += context => MouseScrollY = context.ReadValue<float>();
        PlayerInput.UI.Pinch.performed += Scroll;
    }

    private void OnSettingsChanged()
    {
        _panSpeed = GameSceneManager.Instance.GameSettings.PanValue;
        _zoomSpeed = GameSceneManager.Instance.GameSettings.ZoomValue;
    }

    private void OnEnable() => PlayerInput.Enable();
    private void OnDisable() => PlayerInput.Disable();

    private void Update()
    {
        if (Player.Instance.OnMenu) return;
        HandlePlayerSkill();
        HandleClick();
        HandleDrag();
        HandleMouseScroll(MouseScrollY);
    }

    private void HandleClick()
    {
        if (!PlayerInput.Player.Click.WasPressedThisFrame()) return;
        if (EventSystem.current.IsPointerOverGameObject() || Player.Instance.OnMenu) return;

        Drag = false;

        _ray = Camera.main.ScreenPointToRay(PlayerInput.UI.Touch.ReadValue<Vector2>());

        // Triggers are detection ranges (gate mob sphere, unit attack range), not things to click
        if (Physics.Raycast(_ray, out _hit, 1000, ~_ignoreLayers, QueryTriggerInteraction.Ignore))
        {
            // Debug.Log(_hit.transform.name);
            ProcessRayCastHit(_hit);
        }
         
        
    }

    private static Gate GetClickedGate(Collider collider)
    {
        Gate gate = collider.GetComponentInParent<Gate>();
        return gate != null && !gate.IsDead ? gate : null;
    }

    private void ProcessRayCastHit(RaycastHit hit)
    {
        if (GameSceneManager.Instance.PlayerReady && 
            !PlayerSpellManager.Instance.UsedTargetSpell)
        {
            TouchStart = GetWorldPosition(GroundZ);
            Drag = true;
            return;
        }

        switch (true)
        {
            case bool _ when GetClickedGate(hit.collider) is Gate gate
            && !PlayerSpellManager.Instance.UsedTargetSpell:
                GameSceneManager.Instance.OpenHandler(gate, true);
                break;

            // Colliders sit on child objects, so look up the hierarchy for the mount
            case bool _ when hit.collider.GetComponentInParent<WallMount>() is WallMount wallMount
            && !PlayerSpellManager.Instance.UsedTargetSpell:
                GameSceneManager.Instance.OpenWallMount(wallMount);
                break;

            case bool _ when hit.collider.GetComponentInParent<Castle>() is Castle castle
            && !PlayerSpellManager.Instance.UsedTargetSpell:
                GameSceneManager.Instance.OpenCastleHandler(true);
                break;

            case bool _ when hit.collider.transform.name == WallTransformName:
                WallMountManager.Instance.ShowHint();
                break;

            case bool _ when PlayerSpellManager.Instance.UsedTargetSpell:
                GameObject spellObj = PlayerSpellManager.Instance.GetSpell(BaseSpell.Type.SinkHole).gameObject;
                spellObj.SetActive(false);
                spellObj.SetActive(true);
                spellObj.transform.position = GetWorldPosition(GroundZ);
                PlayerSpellManager.Instance.UsedTargetSpell = false;
                SkillActivated = false;
                GameSceneManager.Instance.CursorIndicator.SetActive(false);
                break;

            default:
                TouchStart = GetWorldPosition(GroundZ);
                Drag = true;
                break;
        }
    }

    private Vector2 CurrentWidthBound
    {
        get
        {
            float expandedMinX = _widthBound.x * _panRestrictionMultiplier;
            float expandedMaxX = _widthBound.y * _panRestrictionMultiplier;

            float minX = Mathf.Lerp(expandedMinX, -1, ZoomProgress);
            float maxX = Mathf.Lerp(expandedMaxX, -1, ZoomProgress);

            return new Vector2(minX, maxX);
        }
    }

    private float ZoomProgress
    {
        get
        {
            float currentHeight = _mainCamera.transform.position.y;
            float totalRange = _maxCameraHeight - _minCameraHeight;
            float currentProgress = (currentHeight - _minCameraHeight) / totalRange;
            return Mathf.Clamp01(currentProgress);
        }
    }

    private Vector2 CurrentDepthBound
    {
        get
        {
            float expandedMinZ = _depthBound.x;
            float expandedMaxZ = _depthBound.y * _panRestrictionMultiplier;

            float cameraHeight = _mainCamera.transform.position.y;
            float heightProgress = Mathf.InverseLerp(_minCameraHeight, _maxCameraHeight, cameraHeight);

            // Keep minimum Z constant at _depthBound.x
            float minZ = Mathf.Lerp(expandedMinZ, _depthBound.x, heightProgress);
            float maxZ = Mathf.Lerp(expandedMaxZ, _depthBound.y, heightProgress);

            return new Vector2(minZ, maxZ);
        }
    }

    private void HandlePlayerSkill()
    {
        if (!SkillActivated) return;
        Vector3 position = GetWorldPosition(14);
        position.y += .1f;
        GameSceneManager.Instance.CursorIndicator.transform.position = position;
    }

    private void HandleDrag()
    {
        if (!PlayerInput.Player.Click.IsPressed() || !Drag || EventSystem.current.IsPointerOverGameObject()) return;

        Vector3 direction = TouchStart - GetWorldPosition(GroundZ);
        Vector3 cameraPosition = _mainCamera.transform.position;
        Vector3 desiredDirection = Vector3.Lerp(cameraPosition, cameraPosition + direction, _panSpeed * Time.deltaTime);

        _mainCamera.transform.position = new Vector3(
            Mathf.Clamp(desiredDirection.x, CurrentWidthBound.x, CurrentWidthBound.y),
            desiredDirection.y,
            Mathf.Clamp(desiredDirection.z, CurrentDepthBound.x, CurrentDepthBound.y)
        );
    }


    public Vector3 GetWorldPosition(float z)
    {
        Ray mousePos = _mainCamera.ScreenPointToRay(PlayerInput.UI.Touch.ReadValue<Vector2>());
        Plane ground = new Plane(Vector3.down, new Vector3(0, 0, z));
        ground.Raycast(mousePos, out float distance);
        return mousePos.GetPoint(distance);
    }


    private void HandleMouseScroll(float mouseScroll)
    {
        if (mouseScroll == 0) return;

        Vector3 currentPos = _mainCamera.transform.position;
        float targetY = currentPos.y + (_zoomSpeed * -mouseScroll);
        float newY = Mathf.Clamp(targetY, _minCameraHeight, _maxCameraHeight);

        // Calculate new position with bounds restriction
        Vector3 desiredHeight = Vector3.Lerp(
            currentPos,
            new Vector3(currentPos.x, newY, currentPos.z),
            _zoomSpeed * Time.unscaledDeltaTime
        );

        // Conform to current width bounds based on new height
        _mainCamera.transform.position = new Vector3(
            Mathf.Clamp(desiredHeight.x, CurrentWidthBound.x, CurrentWidthBound.y),
            desiredHeight.y,
            Mathf.Clamp(desiredHeight.z, CurrentDepthBound.x, CurrentDepthBound.y)
        );
    }

    public void Scroll(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Performed)
        {
            float scrollDistance = -context.ReadValue<Vector2>().y * 0.01f;
            HandleMouseScroll(scrollDistance);
        }
    }
}