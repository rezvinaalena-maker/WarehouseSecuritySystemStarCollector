using System.Collections;
using UnityEngine;

public class AlarmLamp : MonoBehaviour
{
    [Header("Настройки лампы")]
    [SerializeField] private Color calmColor = Color.green;
    [SerializeField] private Color alarmColor = Color.red;
    [SerializeField] private float alarmDuration = 4f;
    [SerializeField] private float blinkInterval = 0.25f;

    private Renderer lampRenderer;
    private Light lampLight;
    private Coroutine alarmCoroutine;

    void Start()
    {
        lampRenderer = GetComponent<Renderer>();
        lampLight = GetComponentInChildren<Light>();

        SetColor(calmColor);
    }

    public void TriggerAlarm()
    {
        if (alarmCoroutine != null)
        {
            StopCoroutine(alarmCoroutine);
        }

        alarmCoroutine = StartCoroutine(AlarmRoutine());
    }

    IEnumerator AlarmRoutine()
    {
        float elapsed = 0f;
        bool isRed = true;

        while (elapsed < alarmDuration)
        {
            SetColor(isRed ? alarmColor : calmColor);
            isRed = !isRed;

            yield return new WaitForSeconds(blinkInterval);
            elapsed += blinkInterval;
        }

        SetColor(calmColor);
        alarmCoroutine = null;
    }

    private void SetColor(Color color)
    {
        if (lampRenderer != null)
            lampRenderer.material.color = color;

        if (lampLight != null)
            lampLight.color = color;
    }
}
