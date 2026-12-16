using System;
using System.Collections;
using UnityEngine;

public class SecurityCamera : MonoBehaviour
{
    private const float AngleTolerance = 0.1f;

    [Header("Настройки патрулирования")]
    [SerializeField] private float _patrolAngle = 45f;
    [SerializeField] private float _rotationSpeed = 40f;
    [SerializeField] private float _pauseDuration = 1f;
    [SerializeField] private KeyCode _toggleKey = KeyCode.F;

    public event Action PlayerSpotted;

    private Quaternion _leftRotation;
    private Quaternion _rightRotation;
    private Coroutine _patrolCoroutine;
    private bool _isActive = true;

    private void Start()
    {
        Quaternion startRotation = transform.localRotation;
        _leftRotation = startRotation * Quaternion.Euler(0f, -_patrolAngle, 0f);
        _rightRotation = startRotation * Quaternion.Euler(0f, _patrolAngle, 0f);

        SetCameraActive(true);
    }

    private void Update()
    {
        if (Input.GetKeyDown(_toggleKey))
        {
            SetCameraActive(!_isActive);
        }
    }

    private void SetCameraActive(bool isActive)
    {
        _isActive = isActive;

        if (_isActive)
        {
            if (_patrolCoroutine == null)
            {
                _patrolCoroutine = StartCoroutine(PatrolRoutine());
            }
        }
        else
        {
            if (_patrolCoroutine != null)
            {
                StopCoroutine(_patrolCoroutine);
                _patrolCoroutine = null;
            }
        }
    }

    private IEnumerator PatrolRoutine()
    {
        while (_isActive)
        {
            yield return RotateTo(_rightRotation);
            yield return new WaitForSeconds(_pauseDuration);

            yield return RotateTo(_leftRotation);
            yield return new WaitForSeconds(_pauseDuration);
        }
    }

    private IEnumerator RotateTo(Quaternion targetRotation)
    {
        while (Quaternion.Angle(transform.localRotation, targetRotation) > AngleTolerance)
        {
            transform.localRotation = Quaternion.RotateTowards(
                transform.localRotation,
                targetRotation,
                _rotationSpeed * Time.deltaTime
            );
            yield return null;
        }

        transform.localRotation = targetRotation;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!_isActive) return;

        if (other.CompareTag("Player"))
        {
            PlayerSpotted?.Invoke();
        }
    }
}
