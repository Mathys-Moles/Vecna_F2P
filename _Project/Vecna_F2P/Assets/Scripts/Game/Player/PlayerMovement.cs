using System.Collections;
using Com.IsartDigital.F2P.Managers;
using PurrNet;
using UnityEngine;

public class PlayerMovement : NetworkBehaviour
{
    public enum MovementLockMode
    {
        Normal,
        RotationOnly,
        Locked
    }

    [SerializeField] private bool _RotationStop;

    private Player _Player;
    private Vector3 _Velocity;
    private Vector3 _LastInput;
    private float _Inertia = 0;
    private float _TimeHeld = 0;
    private bool _IsHeld = false;
    private bool _HasDirectionalInput = false;
    private bool _Aligned = true;
    private MovementLockMode _MovementLockMode = MovementLockMode.Normal;
    private Vector3 _ExternalVelocity = Vector3.zero;
    private float _KnockbackStopSpeed = 0f;
    private Camera _Camera;
    private Coroutine _TemporaryLockRoutine;

    private float MaxSpeed => _Player.Profile.MovingSpeed;
    private float RotationSpeed => _Player.Profile.RotationSpeed;

    public bool lookMouse { get; set; }

    private void Awake()
        => _Player = GetComponent<Player>();

    private void OnEnable()
    {
        InputManager.OnDirectionalInput += OnInput;
        _Camera = Camera.main;
    }

    private void Update()
    {
        //Position
        Move();

        //Rotation
        if (_LastInput != Vector3.zero)
        {
            transform.GetChild(0).rotation = Quaternion.RotateTowards(transform.GetChild(0).rotation, Quaternion.LookRotation(_LastInput, Vector3.up), RotationSpeed * Time.deltaTime);
            _LastInput = Vector3.zero;
        }
    }

    private void Move()
    {
        ApplyExternalVelocity();

        if (_MovementLockMode != MovementLockMode.Normal) return;

        if (_Velocity != Vector3.zero)
        {
            ApplyVelocity();
            _Velocity = Vector3.zero;
        }
    }

    private void ApplyExternalVelocity()
    {
        if (_ExternalVelocity.sqrMagnitude <= 0.0001f)
            return;

        transform.position += _ExternalVelocity * Time.deltaTime;
        _ExternalVelocity = Vector3.MoveTowards(_ExternalVelocity, Vector3.zero, _KnockbackStopSpeed * Time.deltaTime);
    }

    private void ApplyVelocity()
        => transform.Translate(_Velocity * Time.deltaTime);
    private void ApplyInputForce()
        => _Velocity = _LastInput * MaxSpeed;

    public void OnInput(Vector2 pInput)
    {
        if (_MovementLockMode == MovementLockMode.Locked)
            return;

        _LastInput = new Vector3(pInput.x, 0, pInput.y);
        _HasDirectionalInput = true;

        ApplyInputForce();
    }

    public void SetMovementLockMode(MovementLockMode mode)
    {
        if (_TemporaryLockRoutine != null)
        {
            StopCoroutine(_TemporaryLockRoutine);
            _TemporaryLockRoutine = null;
        }

        _MovementLockMode = mode;
    }

    public void SetTemporaryMovementLockMode(MovementLockMode mode, float pDuration)
    {
        if (pDuration <= 0f)
        {
            SetMovementLockMode(mode);
            return;
        }

        if (_TemporaryLockRoutine != null)
            StopCoroutine(_TemporaryLockRoutine);

        _MovementLockMode = mode;
        _TemporaryLockRoutine = StartCoroutine(TemporaryMovementLockRoutine(mode, pDuration));
    }

    public void ApplyKnockback(Vector3 pDirection, float pDistance, float pDuration)
    {
        if (pDuration <= 0f || pDistance <= 0f || pDirection.sqrMagnitude < 0.0001f)
            return;

        Vector3 lDirection = pDirection.normalized;
        lDirection.y = 0f;

        float lSpeed = pDistance / pDuration;
        _ExternalVelocity = lDirection * lSpeed;
        _KnockbackStopSpeed = lSpeed / pDuration;
    }

    private IEnumerator TemporaryMovementLockRoutine(MovementLockMode pMode, float pDuration)
    {
        yield return new WaitForSeconds(pDuration);

        if (_MovementLockMode == pMode)
            _MovementLockMode = MovementLockMode.Normal;

        _TemporaryLockRoutine = null;
    }

    private void OnDisable()
    {
        InputManager.OnDirectionalInput -= OnInput;
    }
}
