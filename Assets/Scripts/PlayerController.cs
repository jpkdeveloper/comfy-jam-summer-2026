using KinematicCharacterController;
using System;
using System.Collections;
//using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

// This handle both the input and movement
// It would be a good idea to make them 2 different classes
// But it's just easier to cramp them into one class
[RequireComponent(typeof(PlayerResources))]
[RequireComponent(typeof(PlayerCaster))]
public class PlayerController : MonoBehaviour, ICharacterController, IPlayer
{
    public enum MoveState
    {
        None,
        Grounded,
        Falling,
        Floating
    }

    // Gets call when the player die
    public static UnityAction OnPlayerDeath;

    public static UnityAction<IInteractionHandler> OnInteract;
    public static UnityAction<IInteractionHandler> OnInteractableSelect;
    public static UnityAction OnInteractableDeselect;

    public Transform Transform => transform;
    public StatusEffectHandler StatusEffectsHandler => StatusManager;
    public PlayerResources Resource => _playerResource;
    public SpellBook SpellBook => _playerCaster.SpellBook;

    private PlayerInput _InputComponent;
    private KinematicCharacterMotor _Motor;
    public GameObject PlayerCamera;

    public StatusEffectHandler StatusManager;
    private PlayerCaster _playerCaster;
    private PlayerResources _playerResource;

    public Transform BookPosition1;
    public Transform BookPosition2;
    private Coroutine _BookUpdateHandle;

    [Header("Movement")]
    [SerializeField] private float _baseMoveSpeed = 200.0f;
    public float Defense { get => _playerResource.Defense; set => _playerResource.Defense = value; }
    public float Deceleration = 0.5f;

    public float JumpForce = 30.0f;
    public float FallAcceleration = 18.0f;
    public float AirAcceleration = 1.0f;
    [field: SerializeField] public float Gravity { get; set; } = 180.0f;
    private bool _IsJumping = false;
    private float AirTime = 0f;

    private Vector3 _MovementVector = Vector3.zero;
    private Vector2 _LookVector = Vector3.zero;
    private Vector3 _PendingVelocity = Vector3.zero;
    private Vector3 _PendingImpulse = Vector3.zero;
    private Vector3 _JumpForce = Vector3.zero;
    private Vector3 _VelocityLastFrame = Vector3.zero;

    [Header("Camera")]
    [SerializeField]
    private Vector2 _MouseSensitivity = new Vector2(10.0f, 10.0f);

    private Vector2 _StoreCursorPositon;
    //public float CameraTiltAngle = 0.25f;
    //public float CameraTiltSpeed = 20.0f;
    //private float _LastCameraTilt;

    [Header("Flag")]
    public bool IsDead => _playerResource.IsDead;

    [SerializeField]
    private bool _IsCrafting = false;
    public bool IsCrafting
    {
        get { return _IsCrafting; }
        set 
        {
            if (IsReading)
                return;

            _IsCrafting = value;

            _playerCaster.SpellBook.SetOpen(_IsCrafting);

            if (_BookUpdateHandle != null)
                StopCoroutine(_BookUpdateHandle);

            // Restore the mouse positon
            if (_IsCrafting)
            {
                Cursor.lockState = CursorLockMode.None;
                Mouse.current.WarpCursorPosition(_StoreCursorPositon);
                _BookUpdateHandle = StartCoroutine(UpdateBookPosition(BookPosition1, 0.5f));
                return;
            }

            _StoreCursorPositon = Mouse.current.position.value;
            Cursor.lockState = CursorLockMode.Locked;
            _BookUpdateHandle = StartCoroutine(UpdateBookPosition(BookPosition2, 0.5f));
            return;
        }
    }

    private bool _IsReading = false;
    public bool IsReading
    {
        get { return _IsReading; }
        set
        {
            _IsReading = value;

            if (IsCrafting)
                IsCrafting = false;
        }
    }

    private MoveState _MovementState = MoveState.None;

    [Header("Interaction")]
    public float InteractionDetectionDistance = 2.0f;

    [SerializeField]
    private IInteractionHandler _SelectedInteractable;

    private void Awake()
    {
        if (!TryGetComponent<PlayerInput>(out _InputComponent))
        {
            Debug.LogError("Error: Player Controller: No input component forund");
            return;
        }

        if (!TryGetComponent<KinematicCharacterMotor>(out _Motor))
        {
            Debug.LogError("Error: Player Controller: No motor component forund");
            return;
        }
        _Motor.CharacterController = this;
        _playerResource = GetComponent<PlayerResources>();
        _playerCaster = GetComponent<PlayerCaster>();

        float sensitivity = OptionsManager.Instance.Sensitivity;
        _MouseSensitivity = new Vector2(sensitivity, sensitivity);

        _StoreCursorPositon = Camera.main.pixelRect.size / 2;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {

        //_Setting = Setting.Instance;
        //_Hud = PlayerHud.Instance;
        //if (_Hud == null)
        //{
        //    Debug.LogError("Error: Player Controller: No hud forund");
        //    return;
        //}

        //PlayerHud.OnGamePause += OnPauseGame;
        //PlayerHud.OnGameUnpause += OnUnpauseGame;
        BindInput();
        _playerResource.OnDeath += UnbindInput;
    }

    private void OnDestroy()
    {
        _playerResource.OnDeath -= UnbindInput;
        UnbindInput();
        //PlayerHud.OnGamePause -= OnPauseGame;
        //PlayerHud.OnGameUnpause -= OnUnpauseGame;
    }

    // Update is called once per frame
    private void Update()
    {
        //Debug.Log(_MovementState);
        if (!_Motor.GroundingStatus.IsStableOnGround)
        {
            AirTime += Time.deltaTime;
            SetMoveState(MoveState.Falling);
            return;
        }
        SetMoveState(MoveState.Grounded);
    }

    private void FixedUpdate()
    {
        CheckInteraction();
    }

    private void CheckInteraction()
    {
        // Running this is pretty heavy
        Ray cast = new Ray(PlayerCamera.transform.position, PlayerCamera.transform.forward);
        var hitInfos = Physics.RaycastAll(cast, InteractionDetectionDistance, LayerMask.GetMask("Interactable"));


        for(int i = hitInfos.Length - 1; i >= 0; i--) 
        {
            var hitInfo = hitInfos[i];

            if (hitInfo.collider.tag == "Player")
                continue;

            if (!hitInfo.collider.TryGetComponent<IInteractionHandler>(out var interactable))
            {
                break;
            }

            if (interactable == _SelectedInteractable)
                return;

            ClearSelectedIneractable();
            if (interactable.IsEnable)
            {
                _SelectedInteractable = interactable;
                _SelectedInteractable?.OnSelect();
                OnInteractableSelect?.Invoke(_SelectedInteractable);
                return;
            }
            break;
        }

        ClearSelectedIneractable();
    }

    private void ClearSelectedIneractable()
    {
        _SelectedInteractable?.OnDeselect();
        OnInteractableDeselect?.Invoke();
        _SelectedInteractable = null;
    }

    #region Input Functions

    private void BindInput()
    {
        Cursor.lockState = CursorLockMode.Locked;
        var actionMap = _InputComponent.actions.FindActionMap("Player");

        actionMap["Move"].performed += Move;
        actionMap["Move"].canceled += StopMove;

        actionMap["Look"].performed += Look;

        actionMap["Jump"].performed += StartJump;
        actionMap["Jump"].canceled += StopJump;

        actionMap["ToggleCraftingMenu"].performed += ToggleCraftingMenu;
        actionMap["Attack"].performed += Attack;

        actionMap["Interact"].performed += Interact;

        //actionMap["Pause"].performed += Pause;
    }

    private void UnbindInput()
    {
        Cursor.lockState = CursorLockMode.None;
        var actionMap = _InputComponent.actions.FindActionMap("Player");

        actionMap["Move"].performed -= Move;
        actionMap["Move"].canceled -= StopMove;

        actionMap["Look"].performed -= Look;

        actionMap["Jump"].performed -= StartJump;
        actionMap["Jump"].canceled += StopJump;

        actionMap["ToggleCraftingMenu"].canceled -= StopJump;
        actionMap["Attack"].performed -= Attack;

        actionMap["Interact"].performed -= Interact;
        //actionMap["Pause"].performed -= Pause;
    }

    private void Move(InputAction.CallbackContext ctx)
    {
        var inputVector = ctx.ReadValue<Vector2>();
        _MovementVector = new Vector3(inputVector.y, 0, inputVector.x);
    }

    private void StopMove(InputAction.CallbackContext ctx)
    {
        _MovementVector = new Vector3();
    }

    private void Look(InputAction.CallbackContext ctx)
    {
        _LookVector = ctx.ReadValue<Vector2>();
        _LookVector.y *= -1;
    }

    private void StartJump(InputAction.CallbackContext ctx)
    {
        StartCoroutine(Jump());
        _IsJumping = true;

    }

    private void StopJump(InputAction.CallbackContext ctx)
    {
        _IsJumping = false;
        //print("stop jump");
    }

    // Allow holding down button to jump
    private IEnumerator Jump()
    {
        do
        {
            if (_Motor.GroundingStatus.IsStableOnGround)
            {
                _JumpForce = transform.up * JumpForce;
                _Motor.ForceUnground();
            }
            yield return new WaitForEndOfFrame();
        }
        while (_IsJumping);
    }

    private void Attack(InputAction.CallbackContext ctx)
    {
        if (_IsCrafting) return;
        _playerCaster.TryCast();
    }

    private void ToggleCraftingMenu(InputAction.CallbackContext ctx)
    {
        IsCrafting = !IsCrafting;
    }

    private void Interact(InputAction.CallbackContext ctx)
    {
        if(_SelectedInteractable != null)
        {
            OnInteract?.Invoke(_SelectedInteractable);
            _SelectedInteractable?.OnInteract(this);
        }
    }

    //private void Pause(InputAction.CallbackContext ctx)
    //{
    //    _Hud.ActivatePauseScreen();
    //}

    private void OnPauseGame()
    {
        UnbindInput();
    }

    private void OnUnpauseGame()
    {
        BindInput();
    }

    #endregion


    #region Movement Functions
    public void AfterCharacterUpdate(float deltaTime)
    {
        if (IsDead)
        {
            return;
        }
    }

    public void BeforeCharacterUpdate(float deltaTime)
    {
        if (IsDead)
        {
            return;
        }
    }

    public bool IsColliderValidForCollisions(Collider coll) { return true; }

    public void OnDiscreteCollisionDetected(Collider hitCollider) { }

    public void OnGroundHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport)
    {
        AirTime = 0;
    }

    public void OnMovementHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport){ }

    public void PostGroundingUpdate(float deltaTime) { }

    public void ProcessHitStabilityReport(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, Vector3 atCharacterPosition, Quaternion atCharacterRotation, ref HitStabilityReport hitStabilityReport) { }

    public void UpdateRotation(ref Quaternion currentRotation, float deltaTime)
    {

        if (IsDead || _IsCrafting)
        {
            return;
        }

        Vector2 inputVector;

        //if(_Setting)
        //    inputVector = _LookVector * deltaTime * _Setting.MouseSensitivity;
        //else
            inputVector = _LookVector * deltaTime * _MouseSensitivity;

        // Rotate the camera
        // @todo fix the jerky up and down movment
        var lookDirection = PlayerCamera.transform.localEulerAngles + new Vector3(inputVector.y, 0.0f);
        if (lookDirection.x >= 180.0f)
        {
            lookDirection.x -= 360.0f;
        }
        lookDirection.x = Mathf.Clamp(lookDirection.x, -80.0f, 80.0f);

        // Apply camera tilt
        //var moveDirection = _VelocityLastFrame;
        //moveDirection.y = 0;
        //moveDirection.Normalize();
        //var cameraTilt = Vector3.Cross(transform.forward, moveDirection).y;
        //var newCameraTilt = Mathf.Lerp(_LastCameraTilt, cameraTilt, CameraTiltSpeed * deltaTime);
        //var targetCameraTiltAngle = -(newCameraTilt) * CameraTiltAngle;
        //_LastCameraTilt = newCameraTilt;

        // Uncomment this to use camera tilt
        //var cameraRotation = Quaternion.Euler(lookDirection.x, 0, targetCameraTiltAngle);

        var cameraRotation = Quaternion.Euler(lookDirection.x, 0, lookDirection.y);
        PlayerCamera.transform.localRotation = cameraRotation;


        // Rotate the player character
        var horzonialRotation = currentRotation * Quaternion.Euler(0, inputVector.x, 0);
        currentRotation = horzonialRotation;


        _LookVector = Vector2.zero;
    }

    // TD: Add sliding off
    public void UpdateVelocity(ref Vector3 currentVelocity, float deltaTime)
    {
        if (IsDead)
        {
            currentVelocity = Vector2.zero;
            return;
        }


        //currentVelocity = Vector3.Lerp(_VelocityLastFrame, Vector3.zero, 0.99f);
        currentVelocity = Vector3.Lerp(_VelocityLastFrame, Vector3.zero, 0.9f);

        // Apply input movement
        if (_Motor.GroundingStatus.IsStableOnGround)
        {
            _PendingVelocity += transform.forward * _MovementVector.x * _baseMoveSpeed * StatusManager.SpeedMultiplier * deltaTime;
            _PendingVelocity += transform.right * _MovementVector.z * _baseMoveSpeed * StatusManager.SpeedMultiplier * deltaTime;
        }
        else
        {
            _PendingVelocity += transform.forward * _MovementVector.x * _baseMoveSpeed * StatusManager.SpeedMultiplier * AirAcceleration * deltaTime;
            _PendingVelocity += transform.right * _MovementVector.z * _baseMoveSpeed * StatusManager.SpeedMultiplier * AirAcceleration * deltaTime;
        }

        // Apply gravity
        _PendingVelocity += new Vector3(0, -(Gravity), 0) * deltaTime;


        // I dont know how this work but it feels ok so i am not touching it
        if(_MovementState != MoveState.Floating)
        {
            _JumpForce = Vector3.Lerp(_JumpForce, (new Vector3(0, -(FallAcceleration), 0) * AirTime), Deceleration);
            _PendingVelocity += _JumpForce;
        }

        if (_PendingVelocity != Vector3.zero)
        {
            currentVelocity += _PendingVelocity;
            _PendingVelocity = Vector3.zero;
        }

        currentVelocity += _PendingImpulse;

        _VelocityLastFrame = currentVelocity;


        _PendingImpulse = Vector3.Lerp(_PendingImpulse, Vector3.zero, Deceleration);
    }
    #endregion


    public void ApplyHeal(float amount) => _playerResource.ApplyHeal(amount);

    public void ApplyDamage(float damage, Vector3 knockbackDir)
        => _playerResource.ApplyDamage(damage, knockbackDir);

    public void Teleport(Vector3 worldPosition)
    {
        Teleport(worldPosition, transform.rotation);
    }

    public void Teleport(Vector3 worldPosition, Quaternion faceRotation)
    {
        _Motor.SetPosition(worldPosition);
        _Motor.SetRotation(faceRotation);
    }

    public void ApplyForce(Vector3 force)
    {
        _PendingVelocity = force;
    }

    public void ApplyImpulse(Vector3 impulse)
    {
        _PendingImpulse = impulse;
    }

    public void SetMoveState(int state)
    {
        SetMoveState((MoveState)state);
    }

    private void SetMoveState(MoveState newState)
    {

        if (_MovementState == MoveState.Floating && (MoveState)newState == MoveState.Falling)
        {
            return;
        }

        if (newState == MoveState.Floating)
        {
            AirTime = 0;
            _MovementState = MoveState.Floating;
            _Motor.ForceUnground();
            return;
        }

        if (newState == MoveState.None)
        {
            if (!_Motor.GroundingStatus.IsStableOnGround)
            {
                _MovementState = MoveState.Falling;
                return;
            }
            _MovementState = MoveState.Grounded;
            return;
        }

        _MovementState = newState;
    }

    // Play book animation
    private IEnumerator UpdateBookPosition(Transform targetTransform, float duration)
    {
        float timeElapse = 0;
        Transform startingTransform = _playerCaster.SpellBook.transform;
        do
        {
            yield return new WaitForFixedUpdate();
            timeElapse += Time.deltaTime;

            var newPosition = Vector3.Lerp(startingTransform.position, targetTransform.position, timeElapse / duration);
            var newRotation = Quaternion.Lerp(startingTransform.rotation, targetTransform.rotation, timeElapse / duration);

            _playerCaster.SpellBook.transform.position = newPosition;
            _playerCaster.SpellBook.transform.rotation = newRotation;

        } while (duration > timeElapse);
    }
}
