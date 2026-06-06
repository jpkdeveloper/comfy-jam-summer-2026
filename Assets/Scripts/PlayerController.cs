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
public class PlayerController : MonoBehaviour, ICharacterController, IEntity
{
    // Gets call when the player die
    public static UnityAction OnPlayerDeath;
    public bool IsDead = false;
    public Transform Transform => transform;


    private PlayerInput _InputComponent;
    private KinematicCharacterMotor _Motor;
    //private PlayerHud _Hud;
    //private Setting _Setting;

    // Swtich out the camera with cinemachine

    public GameObject PlayerCamera;
    public GameObject ProjectilePrefab;
    public Animator WeaponAnimator;
    public MeshRenderer ArrowMesh;
    //public CinemachineImpulseSource CameraShakeSource;

    public float MaxHealth = 10.0f;
    public float Health = 10.0f;

    private Vector3 _MovementVector = Vector3.zero;
    private Vector2 _LookVector = Vector3.zero;

    private Vector3 _PendingVelocity = Vector3.zero;
    private Vector3 _JumpForce = Vector3.zero;


    private Vector3 _VelocityLastFrame = Vector3.zero;
    private Vector3 _ForceLastFrame = Vector3.zero;
    private Vector3 _JumpAcceleration = Vector3.zero;

    private float AirTime = 0f;

    public float AirAcceleration = 1.0f;
    public float Deceleration = 0.5f;
    public float FallAcceleration = 18.0f;
    public float Gravity = 180.0f;

    public float Speed = 200.0f;
    public float JumpForce = 30.0f;

    public float DashForce = 100.0f;
    public float DashCoolDownTime = 0.25f;
    private bool _IsDashOnCD = false;

    private bool _IsJumping = false;

    private Vector2 _MouseSensitivity = new Vector2(10.0f, 10.0f);

    public float MeleeDamage = 10.0f;
    public float MeleeRange = 100.0f;
    public float MeleeDetectionRadius = 5.0f;

    public float CameraTiltAngle = 0.25f;
    public float CameraTiltSpeed = 20.0f;
    private float _LastCameraTilt;


    public float AttackCoolDownTime = 0.5f;

    private bool _IsAttackOnCD = false;
    private bool _IsAttackButtonDown = false;

    public float MaxAttackChargeTime = 1.0f;
    private float _CurrentChargeTimer;
    private bool _IsChargingAttack = false;

    private bool _CanTakeDamage = true;
    public float IFrame = 0.05f;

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
    }

    private void OnDestroy()
    {
        UnbindInput();
        //PlayerHud.OnGamePause -= OnPauseGame;
        //PlayerHud.OnGameUnpause -= OnUnpauseGame;
    }

    // Update is called once per frame
    private void Update()
    {
        if (!_Motor.GroundingStatus.IsStableOnGround)
            AirTime += Time.deltaTime;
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

        //actionMap["Attack"].performed += StartChargingAttack;
        //actionMap["Attack"].canceled += Attack;

        //actionMap["Dash"].performed += Dash;
        //actionMap["MeleeAttack"].performed += MeleeAttack;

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

        //actionMap["Attack"].performed -= StartChargingAttack;
        //actionMap["Attack"].canceled -= Attack;

        //actionMap["Dash"].performed -= Dash;
        //actionMap["MeleeAttack"].performed -= MeleeAttack;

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

    //private void StartChargingAttack(InputAction.CallbackContext ctx)
    //{
    //    _IsAttackButtonDown = true;
    //    if (_IsAttackOnCD)
    //    {
    //        StartCoroutine(AttackButtonDown());
    //        return;
    //    }

    //    StartChargingAttack();
    //}

    //private void StartChargingAttack()
    //{
    //    if (_IsAttackOnCD || _IsChargingAttack)
    //        return;

    //    _IsChargingAttack = true;
    //    WeaponAnimator.SetBool("Shooting", false);
    //    WeaponAnimator.SetBool("Drawing", true);

    //    StartCoroutine(ChargeAttack());
    //}

    //private void Attack(InputAction.CallbackContext ctx)
    //{
    //    _IsAttackButtonDown = false;
    //    if (_IsAttackOnCD || !_IsChargingAttack)
    //        return;

    //    _IsChargingAttack = false;
    //    WeaponAnimator.SetBool("Shooting", true);
    //    WeaponAnimator.SetBool("Drawing", false);
    //    //print("SHOOT");

    //    GameObject newProjectile;
    //    if (GameManager.Instance != null && GameManager.Instance.CurrentLevel)
    //    {
    //        newProjectile = Instantiate(
    //            ProjectilePrefab,
    //            PlayerCamera.transform.position,
    //            PlayerCamera.transform.rotation,
    //            GameManager.Instance.CurrentLevel.transform);
    //    }
    //    else
    //    {
    //        newProjectile = Instantiate(
    //            ProjectilePrefab,
    //            PlayerCamera.transform.position,
    //            PlayerCamera.transform.rotation);

    //    }


    //    if (newProjectile.TryGetComponent<Projectile>(out Projectile projectileRef))
    //    {
    //        projectileRef.ActiveProjectile(3.0f * GetChargeAttackPercentage(), 50.0f * GetChargeAttackPercentage(), gameObject);
    //    }

    //    StartCoroutine(AttackCoolDown());
    //}

    //private IEnumerator ChargeAttack()
    //{
    //    float defualtRevelAmount = 0.5f;
    //    float defaultAlphaClipping = 0.3f;

    //    WeaponAnimator.SetFloat("DrawPercentage", 0);
    //    _Hud.ActivateWeaponChargeBar(true);
    //    ArrowMesh.material.SetFloat("_RevealAmount", 0.5f);
    //    _CurrentChargeTimer = 0;
    //    do
    //    {
    //        yield return new WaitForEndOfFrame();
    //        _CurrentChargeTimer += Time.deltaTime;
    //        var percentage = GetChargeAttackPercentage();

    //        ArrowMesh.material.SetFloat("_RevealAmount", Mathf.Lerp(defualtRevelAmount, 1.0f, percentage));
    //        ArrowMesh.material.SetFloat("_AlphaClipping", Mathf.Lerp(defaultAlphaClipping, 0.0f, percentage));


    //       WeaponAnimator.SetFloat("DrawPercentage", percentage);
    //        _Hud.UpdateWeaponChargeBar(percentage);
    //    }
    //    while (_IsChargingAttack);

    //    ArrowMesh.material.SetFloat("_AlphaClipping", defaultAlphaClipping);
    //    ArrowMesh.material.SetFloat("_RevealAmount", 0);
    //    _Hud.ActivateWeaponChargeBar(false);
    //    _Hud.UpdateWeaponChargeBar(0);
    //    WeaponAnimator.SetFloat("DrawPercentage", 0);
    //}

    //private IEnumerator AttackCoolDown()
    //{
    //    print("Starting CD");
    //    _IsAttackOnCD = true;
    //    yield return new WaitForSeconds(AttackCoolDownTime);
    //    _IsAttackOnCD = false;
    //    ArrowMesh.material.SetFloat("_RevealAmount", 0.5f);
    //    print("Finish CD");
    //}

    //private IEnumerator AttackButtonDown()
    //{
    //    while(_IsAttackButtonDown && !_IsChargingAttack)
    //    {
    //        StartChargingAttack();
    //        yield return new WaitForEndOfFrame();
    //    }
    //}

    //public float GetChargeAttackPercentage()
    //{
    //    return Mathf.Clamp(_CurrentChargeTimer, 0, MaxAttackChargeTime) / MaxAttackChargeTime;
    //}


    //private void MeleeAttack(InputAction.CallbackContext ctx)
    //{
    //    var result = Physics.SphereCastAll(PlayerCamera.transform.position, MeleeDetectionRadius, PlayerCamera.transform.forward, MeleeRange);
    //    foreach (var hit in result)
    //    {
    //        var hitObject = hit.collider.gameObject;
    //        if (hitObject != gameObject && hitObject.TryGetComponent<IEntity>(out IEntity entityRef))
    //        {
    //            Vector3 entityDir = (transform.position - entityRef.Transform.position).normalized;
    //            entityRef.ApplyDamage(MeleeDamage, entityDir * 5, IEntity.DamageType.Melee);
    //        }
    //    }
    //}

    //private void Dash(InputAction.CallbackContext ctx)
    //{

    //    if (_IsDashOnCD)
    //        return;

    //    var moveVector = new Vector3(_MovementVector.x, 0, _MovementVector.y);

    //    Vector3 dashDirection;

    //    if (_MovementVector == Vector3.zero)
    //    {
    //        dashDirection = transform.forward;
    //    }
    //    else
    //    {
    //        var vel = _VelocityLastFrame;
    //        vel.y = 0;
    //        dashDirection = vel.normalized;
    //    }

    //    _PendingVelocity = dashDirection * DashForce;
    //    _IsDashOnCD = true;
    //    StartCoroutine(DashCoolDown());
    //}

    //private IEnumerator DashCoolDown()
    //{
    //    yield return new WaitForSeconds(DashCoolDownTime);
    //    _IsDashOnCD = false;
    //}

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

    public bool IsColliderValidForCollisions(Collider coll)
    {
        //throw new System.NotImplementedException();
        return true;
    }

    public void OnDiscreteCollisionDetected(Collider hitCollider)
    {
        //throw new System.NotImplementedException();
    }

    public void OnGroundHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport)
    {
        //throw new System.NotImplementedException();
        AirTime = 0;
    }

    public void OnMovementHit(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, ref HitStabilityReport hitStabilityReport)
    {
        //throw new System.NotImplementedException();
    }

    public void PostGroundingUpdate(float deltaTime)
    {
        //throw new System.NotImplementedException();
    }

    public void ProcessHitStabilityReport(Collider hitCollider, Vector3 hitNormal, Vector3 hitPoint, Vector3 atCharacterPosition, Quaternion atCharacterRotation, ref HitStabilityReport hitStabilityReport)
    {
        //throw new System.NotImplementedException();
    }

    public void UpdateRotation(ref Quaternion currentRotation, float deltaTime)
    {

        if (IsDead)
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
        var moveDirection = _VelocityLastFrame;
        moveDirection.y = 0;
        moveDirection.Normalize();
        var cameraTilt = Vector3.Cross(transform.forward, moveDirection).y;
        var newCameraTilt = Mathf.Lerp(_LastCameraTilt, cameraTilt, CameraTiltSpeed * deltaTime);
        //print(newCameraTilt);
        var targetCameraTiltAngle = -(newCameraTilt) * CameraTiltAngle;
        var cameraRotation = Quaternion.Euler(lookDirection.x, 0, targetCameraTiltAngle);
        PlayerCamera.transform.localRotation = cameraRotation;
        _LastCameraTilt = newCameraTilt;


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


        currentVelocity = Vector3.Lerp(_VelocityLastFrame, Vector3.zero, 0.99f);

        // Apply input movement
        if (_Motor.GroundingStatus.IsStableOnGround)
        {
            _PendingVelocity += transform.forward * _MovementVector.x * Speed * deltaTime;
            _PendingVelocity += transform.right * _MovementVector.z * Speed * deltaTime;
        }
        else
        {
            _PendingVelocity += transform.forward * _MovementVector.x * Speed * AirAcceleration * deltaTime;
            _PendingVelocity += transform.right * _MovementVector.z * Speed * AirAcceleration * deltaTime;
        }

        // Apply gravity
        _PendingVelocity += new Vector3(0, -(Gravity), 0) * deltaTime;

        currentVelocity = Vector3.Lerp(_VelocityLastFrame, Vector3.zero, 0.9f);



        // I dont know how this work but it feels ok so i am not touching it

        //18
        _JumpForce = Vector3.Lerp(_JumpForce, (new Vector3(0, -(FallAcceleration), 0) * AirTime), Deceleration);
        _PendingVelocity += _JumpForce;

        if (_PendingVelocity != Vector3.zero)
        {
            currentVelocity += _PendingVelocity;
            _PendingVelocity = Vector3.zero;
        }

        _VelocityLastFrame = currentVelocity;
    }

    public void ApplyVelocity(Vector3 velocity)
    {
        _PendingVelocity = velocity;
    }

    #endregion


    public void ApplyDamage(float damage, Vector3 KnockbackDir, IEntity.DamageType damageType = IEntity.DamageType.None)
    {
        if (!_CanTakeDamage)
            return;
        
        
        //CameraShakeSource.GenerateImpulse();
        StartCoroutine(IFrameCD());
        Health -= damage;
        //_Hud.UpdateHealthValue(Health, MaxHealth);
        //_Hud.ApplyDamageFlash();
        //print("Hurt");
        if (Health <= 0)
        {
            //print("dead");
            Die();
        }
    }

    public IEnumerator IFrameCD()
    {
        _CanTakeDamage = false;
        yield return new WaitForSeconds(IFrame);
        _CanTakeDamage = true;
    }

    public void Die()
    {
        IsDead = true;
        UnbindInput();
        //_Hud.ActivateGameoverScreen();
    }

    public void Teleport(Vector3 worldPosition)
    {
        _Motor.SetPosition(worldPosition);
    }

    public void Teleport(Vector3 worldPosition, Quaternion faceRotation)
    {
        _Motor.SetPosition(worldPosition);
        _Motor.SetRotation(faceRotation);
    }
}
