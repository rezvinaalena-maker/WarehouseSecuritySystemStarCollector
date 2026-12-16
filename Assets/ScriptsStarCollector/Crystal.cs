using System;
using System.Collections;
using UnityEngine;

public class Crystal : MonoBehaviour
{
    private const float BlinkStep = 0.15f;

    [Header("Характеристики кристалла")]
    [SerializeField] private int _points = 10;
    [SerializeField] private bool _givesSpeedBoost = false;
    [SerializeField] private float _boostDuration = 5f;
    [SerializeField] private float _speedMultiplier = 1.6f;

    [Header("Анимация и время жизни")]
    [SerializeField] private float _lifeTime = 8f;
    [SerializeField] private float _growDuration = 0.5f;
    [SerializeField] private float _blinkWarningTime = 2f;
    [SerializeField] private float _rotateSpeed = 90f;

    public int Points => _points;
    public bool GivesSpeedBoost => _givesSpeedBoost;
    public float BoostDuration => _boostDuration;
    public float SpeedMultiplier => _speedMultiplier;

    public event Action Disappeared;

    private Renderer _meshRenderer;
    private Vector3 _targetScale;
    private bool _isCollected = false;

    private void Start()
    {
        _meshRenderer = GetComponentInChildren<Renderer>();
        _targetScale = transform.localScale;
        transform.localScale = Vector3.zero;

        StartCoroutine(LifecycleRoutine());
    }

    private void Update()
    {
        transform.Rotate(Vector3.up, _rotateSpeed * Time.deltaTime);
    }

    private IEnumerator LifecycleRoutine()
    {
        float elapsedTime = 0f;
        while (elapsedTime < _growDuration)
        {
            elapsedTime += Time.deltaTime;
            transform.localScale = Vector3.Lerp(Vector3.zero, _targetScale, elapsedTime / _growDuration);
            yield return null;
        }
        transform.localScale = _targetScale;

        float normalTime = Mathf.Max(0f, _lifeTime - _growDuration - _blinkWarningTime);
        yield return new WaitForSeconds(normalTime);

        float blinkElapsedTime = 0f;
        while (blinkElapsedTime < _blinkWarningTime)
        {
            if (_meshRenderer != null)
            {
                _meshRenderer.enabled = !_meshRenderer.enabled;
            }

            yield return new WaitForSeconds(BlinkStep);
            blinkElapsedTime += BlinkStep;
        }

        RemoveCrystal();
    }

    public void Collect()
    {
        if (_isCollected) return;
        _isCollected = true;
        RemoveCrystal();
    }

    private void RemoveCrystal()
    {
        Disappeared?.Invoke();
        Destroy(gameObject);
    }
}
