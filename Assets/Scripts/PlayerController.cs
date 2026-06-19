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
[RequireComponent(typeof(EntityHealth))]
[RequireComponent(typeof(PlayerCaster))]
[RequireComponent(typeof(PlayerCollectables))]
public class PlayerController : StaticInstance<PlayerController> , ICharacterController, IPlayer
{
    public enum MoveState
    {
        None,
        Grounded,
        Falling,
        Floating
    }

    public static UnityAction OnPlayerDeath;

    public static UnityAction<IInteractionHandler> OnInteract;
    public static UnityAction<IInteractionHandler> OnInteractableSelect;
    public static UnityAction OnInteractableDeselect;

    public Transform Transform => transform;
    public StatusEffectHandler StatusEffectsHandler => StatusManager;
    public EntityHealth Resource => _playerHealth;
    public PlayerCaster Caster => _playerCaster;
    public SpellBook SpellBook => _playerCaster.SpellBook;
    public PlayerCollectables Collectables { get; private set; }

    private PlayerInput _InputComponent;
    private KinematicCharacterMotor _Motor;
    public GameObject PlayerCamera;

    public StatusEffectHandler StatusManager;
    private PlayerCaster _playerCaster;
    private EntityHealth _playerHealth;

    public Transform BookPosition1;
    public Transform BookPosition2;
    private Coroutine _BookUpdateHandle;

    [Header("Movement")]
    [SerializeField] private float _baseMoveSpeed = 200.0f;
    [SerializeField] private float _responsiveness = 15f;
    public float Defense { get => _playerHealth.Defense; set => _playerHealth.Defense = value; }
    public float ImpulseDecay = 50f;

    public float JumpForce = 30.0f;
    public float JumpHorizontalBoost = 1.3f;
    public float AirAcceleration = 1.0f;


    [field: SerializeField] public float Gravity { get; set; } = 180.0f;
    private bool _IsJumping = false;
    private float AirTime = 0f;

    [Header("Spawn")]
    [SerializeField] private float _controlDelay = 4f;
    private float _controlDelayElapsed;

    private Vector3 _MovementVector = Vector3.zero;
    private Vector2 _LookVector = Vector3.zero;
    private Vector3 _PendingVelocity = Vector3.zero;
    private Vector3 _PendingImpulse = Vector3.zero;
    private float _verticalVelocity = 0f;
    private Vector3 _VelocityLastFrame = Vector3.zero;

    [Header("Camera")]
    [SerializeField]
    private Vector2 _MouseSensitivity = new Vector2(10.0f, 10.0f);

    private Vector2 _StoreCursorPositon;

    [Header("Flag")]
    public bool IsDead => _playerHealth.IsDead;

    public static event Action<bool> OnCraftingChanged;
    [SerializeField]
    private bool _IsCrafting = false;
    public bool IsCrafting
    {
        get { return _IsCrafting; }
        set 
        {
            if (IsReading && value)
            {
                IsReading = false;
                PlayerHud.CloseNote();
            }

            _IsCrafting = value;
            OnCraftingChanged?.Invoke(_IsCrafting);

            _playerCaster.SpellBook.SetOpen(_IsCrafting);

            if (_BookUpdateHandle != null)
                StopCoroutine(_BookUpdateHandle);

            // Restore the mouse positon
            if (_IsCrafting)
            {
                Cursor.lockState = CursorLockMode.None;
                Mouse.current.WarpCursorPosition(_StoreCursorPositon);
                _BookUpdateHandle = StartCoroutine(UpdateBookPosition(BookPosition1, 0.5f));
                AudioManager.PlayAudio(BookOpenSound);
                return;
            }

            _StoreCursorPositon = Mouse.current.position.value;
            Cursor.lockState = CursorLockMode.Locked;
            _BookUpdateHandle = StartCoroutine(UpdateBookPosition(BookPosition2, 0.5f));
            AudioManager.PlayAudio(BookCloseSound);
            return;
        }
    }



    private bool _IsReading = false;
    public bool IsReading {get; set;}

    public bool IsWalking;

    private MoveState _MovementState = MoveState.None;

    [Header("Interaction")]
    public float InteractionDetectionDistance = 2.0f;

    [SerializeField]
    private IInteractionHandler _SelectedInteractable;
    public IInteractionHandler CurrentInteractable => _SelectedInteractable;

    [Header("SFX")]
    public float FootStepDelay = 0.25f;
    public AudioClip[] FootStepSounds;
    public AudioClip[] JumpSound;

    public AudioClip BookOpenSound;
    public AudioClip BookCloseSound;
    public AudioClip DeathSound;
    public AudioClip HurtSound;

    Coroutine FootStepCoroutine;

    protected override void Awake()
    {
        base.Awake();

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
        _playerHealth = GetComponent<EntityHealth>();
        _playerCaster = GetComponent<PlayerCaster>();
        Collectables = GetComponent<PlayerCollectables>();


        float sensitivity = OptionsManager.Instance.Sensitivity;
        _MouseSensitivity = new Vector2(sensitivity, sensitivity);

        _StoreCursorPositon = Camera.main.pixelRect.size / 2;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static event Action OnPlayerDied;

    private void Start()
    {
        BindInput();
        _playerHealth.OnDeath += HandleDeath;
        LevelManager.OnRespawn += HandleRespawn;
        IsCrafting = false;
    }

    [Header("Death")]
    [SerializeField] private float _deathFadeDuration = 1f;
    [SerializeField] private float _deathPauseDuration = 1f;
    [SerializeField] private float _respawnFadeDuration = 1f;
    [SerializeField] private float _deathRollAmplitude = 20f;
    [SerializeField] private float _deathRollSpeed = 2.5f;
    private float _deathRoll;

    public void TriggerDeath()
    {
        if (IsDead) return;
        AudioManager.PlayAudio(DeathSound);
        HandleDeath();
    }

    private void HandleDeath()
    {
        UnbindInput();
        _MovementVector = Vector3.zero;
        _PendingVelocity = Vector3.zero;
        _PendingImpulse = Vector3.zero;
        _verticalVelocity = 0f;
        StartCoroutine(DeathRollRoutine());
        StartCoroutine(DeathSequence());
    }

    private IEnumerator DeathRollRoutine()
    {
        for (float t = 0f; IsDead; t += Time.deltaTime)
        {
            _deathRoll = Mathf.Sin(t * _deathRollSpeed) * _deathRollAmplitude;
            yield return null;
        }
        _deathRoll = 0f;
    }

    private IEnumerator DeathSequence()
    {
        yield return StartCoroutine(ScreenTransition.Instance.TransitionOut(_deathFadeDuration));
        yield return new WaitForSeconds(_deathPauseDuration);
        OnPlayerDied?.Invoke();
    }

    private void HandleRespawn()
    {
        BindInput();
        StartCoroutine(ScreenTransition.Instance.TransitionIn(_respawnFadeDuration));
    }

    private void OnDestroy()
    {
        _playerHealth.OnDeath -= HandleDeath;
        LevelManager.OnRespawn -= HandleRespawn;
        UnbindInput();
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
        IsWalking = true;
        if (FootStepCoroutine == null)
            FootStepCoroutine = StartCoroutine(PlayFootStep());

    }

    private void StopMove(InputAction.CallbackContext ctx)
    {
        _MovementVector = new Vector3();
        IsWalking = false;
        if (FootStepCoroutine != null)
        {
            StopCoroutine(FootStepCoroutine);
        }
        FootStepCoroutine = null;
    }

    private IEnumerator PlayFootStep()
    {
        do
        {
            if (_Motor.GroundingStatus.IsStableOnGround)
            {
                AudioManager.PlayAudio(FootStepSounds[UnityEngine.Random.Range(0, FootStepSounds.Length - 1)]);
            }
                //Debug.Log("Play sound");
            yield return new WaitForSeconds(FootStepDelay);
        } while (IsWalking);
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
                _verticalVelocity = JumpForce * StatusManager.JumpMultiplier;
                float jumpSpeedCap = _baseMoveSpeed * StatusManager.SpeedMultiplier * JumpHorizontalBoost;
                Vector3 boosted = Vector3.ClampMagnitude(new Vector3(_VelocityLastFrame.x, 0f, _VelocityLastFrame.z) * JumpHorizontalBoost, jumpSpeedCap);
                _VelocityLastFrame.x = boosted.x;
                _VelocityLastFrame.z = boosted.z;
                _Motor.ForceUnground();
                AudioManager.PlayAudio(JumpSound[UnityEngine.Random.Range(0, JumpSound.Length - 1)]);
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

        if (IsDead)
        {
            float pitch = PlayerCamera.transform.localEulerAngles.x;
            if (pitch >= 180f) pitch -= 360f;
            PlayerCamera.transform.localRotation = Quaternion.Euler(pitch, 0, _deathRoll);
            return;
        }

        if (_IsCrafting || _controlDelayElapsed < _controlDelay) return;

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

        var cameraRotation = Quaternion.Euler(lookDirection.x, 0, lookDirection.y + _deathRoll);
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

        if (_controlDelayElapsed < _controlDelay)
        {
            _controlDelayElapsed += deltaTime;
            currentVelocity = Vector3.zero;
            return;
        }

        float speed = _baseMoveSpeed * StatusManager.SpeedMultiplier;
        Vector3 inputDir = transform.forward * _MovementVector.x + transform.right * _MovementVector.z;
        Vector3 prevHorizontal = new(_VelocityLastFrame.x, 0f, _VelocityLastFrame.z);
        Vector3 horizontal;

        if (_Motor.GroundingStatus.IsStableOnGround)
        {
            float lerpT = 1f - Mathf.Exp(-_responsiveness * deltaTime);
            horizontal = Vector3.Lerp(prevHorizontal, inputDir * speed, lerpT);
        }
        else
        {
            horizontal = prevHorizontal + inputDir * (speed * AirAcceleration * deltaTime);
            horizontal = Vector3.ClampMagnitude(horizontal, Mathf.Max(prevHorizontal.magnitude, speed));
        }

        float vertical;
        if (_Motor.GroundingStatus.IsStableOnGround)
        {
            _verticalVelocity = 0f;
            vertical = 0f;
        }
        else if (_MovementState == MoveState.Floating)
        {
            vertical = _verticalVelocity;
        }
        else
        {
            _verticalVelocity -= Gravity * deltaTime;
            vertical = _verticalVelocity;
        }

        currentVelocity = new Vector3(horizontal.x, vertical, horizontal.z);

        if (_PendingVelocity != Vector3.zero)
        {
            currentVelocity += new Vector3(_PendingVelocity.x, 0f, _PendingVelocity.z);

            if (_MovementState == MoveState.Floating)
                currentVelocity.y = _PendingVelocity.y; // direct override, keeps _verticalVelocity at 0
            else
                _verticalVelocity += _PendingVelocity.y;

            _PendingVelocity = Vector3.zero;
        }

        currentVelocity += _PendingImpulse;

        _VelocityLastFrame = currentVelocity;

        _PendingImpulse = Vector3.MoveTowards(_PendingImpulse, Vector3.zero, ImpulseDecay * deltaTime);
    }
    #endregion


    public void ApplyHeal(int amount) => _playerHealth.ApplyHeal(amount);

    public void ApplyDamage(int damage, Vector3 knockbackDir)
    {
        _playerHealth.ApplyDamage(damage, knockbackDir);
        AudioManager.PlayAudio(HurtSound);
    }

    public void Teleport(Vector3 worldPosition)
    {
        Teleport(worldPosition, transform.rotation);
    }

    public void Teleport(Vector3 worldPosition, Quaternion faceRotation)
    {
        _Motor.SetPosition(worldPosition);
        _Motor.SetRotation(Quaternion.Euler(0f, faceRotation.eulerAngles.y, 0f));
        PlayerCamera.transform.localRotation = Quaternion.Euler(faceRotation.eulerAngles.x, 0f, 0f);
    }

    public void ApplyForce(Vector3 force)
    {
        _PendingVelocity = force;
    }

    public void ApplyImpulse(Vector3 impulse)
    {
        _PendingImpulse = new Vector3(impulse.x, 0f, impulse.z);
        _verticalVelocity += impulse.y;
        if (_Motor.GroundingStatus.IsStableOnGround)
            _Motor.ForceUnground();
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
            _verticalVelocity = 0f;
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
