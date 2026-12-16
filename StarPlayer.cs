using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class StarPlayer : MonoBehaviour
{
    private const float BaseSpeedMultiplier = 1f;
    private const float MinDirectionMagnitude = 0.01f;

    [Header("¬вод (перетащите из GameControls)")]
    [SerializeField] private InputActionReference _moveAction;
    [SerializeField] private InputActionReference _dashAction;

    [Header("ƒвижение и рывок")]
    [SerializeField] private float _moveSpeed = 6f;
    [SerializeField] private float _dashForce = 16f;
    [SerializeField] private float _dashDuration = 0.2f;
    [SerializeField] private float _dashCooldown = 2f;

    public event Action<int> CrystalCollected;

    private Rigidbody _rigidbody;
    private Vector2 _moveInput;
    private bool _canControl = true;
    private bool _isDashing = false;
    private float _nextDashTime = 0f;

    private float _currentSpeedMultiplier = BaseSpeedMultiplier;
    private Coroutine _boostCoroutine;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _rigidbody.freezeRotation = true;
    }

    private void OnEnable()
    {
        if (_moveAction != null)
        {
            _moveAction.action.Enable();
        }

        if (_dashAction != null)
        {
            _dashAction.action.Enable();
            _dashAction.action.performed += Dash;
        }
    }

    private void OnDisable()
    {
        if (_dashAction != null)
        {
            _dashAction.action.performed -= Dash;
            _dashAction.action.Disable();
        }

        if (_moveAction != null)
        {
            _moveAction.action.Disable();
        }
    }

    private void Update()
    {
        if (!_canControl || _moveAction == null)
        {
            _moveInput = Vector2.zero;
            return;
        }

        _moveInput = _moveAction.action.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        if (!_canControl || _isDashing) return;

        Vector3 direction = new Vector3(_moveInput.x, 0f, _moveInput.y);
        if (direction.sqrMagnitude > MinDirectionMagnitude)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction.normalized);
            _rigidbody.MoveRotation(targetRotation);
        }

        Vector3 velocity = direction.normalized * (_moveSpeed * _currentSpeedMultiplier);
        _rigidbody.linearVelocity = new Vector3(velocity.x, _rigidbody.linearVelocity.y, velocity.z);
    }

    private void Dash(InputAction.CallbackContext context)
    {
        if (!_canControl || _isDashing || Time.time < _nextDashTime) return;

        _nextDashTime = Time.time + _dashCooldown;
        StartCoroutine(DashRoutine());
    }

    private IEnumerator DashRoutine()
    {
        _isDashing = true;
        _rigidbody.linearVelocity = transform.forward * _dashForce;
        yield return new WaitForSeconds(_dashDuration);
        _isDashing = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!_canControl) return;

        if (other.TryGetComponent(out Crystal crystal))
        {
            if (crystal.GivesSpeedBoost)
            {
                if (_boostCoroutine != null)
                {
                    StopCoroutine(_boostCoroutine);
                }
                _boostCoroutine = StartCoroutine(SpeedBoostRoutine(crystal.BoostDuration, crystal.SpeedMultiplier));
            }

            CrystalCollected?.Invoke(crystal.Points);
            crystal.Collect();
        }
    }

    private IEnumerator SpeedBoostRoutine(float duration, float multiplier)
    {
        _currentSpeedMultiplier = multiplier;
        yield return new WaitForSeconds(duration);
        _currentSpeedMultiplier = BaseSpeedMultiplier;
        _boostCoroutine = null;
    }

    public void DisableControl()
    {
        _canControl = false;
        _rigidbody.linearVelocity = Vector3.zero;
    }
}
