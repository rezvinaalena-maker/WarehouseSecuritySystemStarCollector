using System.Collections;
using UnityEngine;

public class AlarmLamp : MonoBehaviour
{
    [Header("Связь с камерой")]
    [SerializeField] private SecurityCamera _camera;

    [Header("Настройки лампы")]
    [SerializeField] private Color _calmColor = Color.green;
    [SerializeField] private Color _alarmColor = Color.red;
    [SerializeField] private float _alarmDuration = 4f;
    [SerializeField] private float _blinkInterval = 0.25f;

    private Renderer _lampRenderer;
    private Light _lampLight;
    private Coroutine _alarmCoroutine;

    private void OnEnable()
    {
        if (_camera != null)
        {
            _camera.PlayerSpotted += TriggerAlarm;
        }
    }

    private void OnDisable()
    {
        if (_camera != null)
        {
            _camera.PlayerSpotted -= TriggerAlarm;
        }
    }

    private void Start()
    {
        _lampRenderer = GetComponent<Renderer>();
        _lampLight = GetComponentInChildren<Light>();

        SetColor(_calmColor);
    }

    private void TriggerAlarm()
    {
        if (_alarmCoroutine != null)
        {
            StopCoroutine(_alarmCoroutine);
        }

        _alarmCoroutine = StartCoroutine(AlarmRoutine());
    }

    private IEnumerator AlarmRoutine()
    {
        float elapsedTime = 0f;
        bool isAlarmColor = true;

        while (elapsedTime < _alarmDuration)
        {
            SetColor(isAlarmColor ? _alarmColor : _calmColor);
            isAlarmColor = !isAlarmColor;

            yield return new WaitForSeconds(_blinkInterval);
            elapsedTime += _blinkInterval;
        }

        SetColor(_calmColor);
        _alarmCoroutine = null;
    }

    private void SetColor(Color color)
    {
        if (_lampRenderer != null)
        {
            _lampRenderer.material.color = color;
        }

        if (_lampLight != null)
        {
            _lampLight.color = color;
        }
    }
}
