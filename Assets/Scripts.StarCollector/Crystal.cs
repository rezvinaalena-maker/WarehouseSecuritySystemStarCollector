using System;
using System.Collections;
using UnityEngine;

public class Crystal : MonoBehaviour
{
    [Header("Характеристики кристалла")]
    [SerializeField] private int points = 10;
    [SerializeField] private bool givesSpeedBoost = false;
    [SerializeField] private float boostDuration = 5f;

    [Header("Анимация и время жизни")]
    [SerializeField] private float lifeTime = 8f;
    [SerializeField] private float growDuration = 0.5f;
    [SerializeField] private float blinkWarningTime = 2f;
    [SerializeField] private float rotateSpeed = 90f;

    public int Points => points;
    public bool GivesSpeedBoost => givesSpeedBoost;
    public float BoostDuration => boostDuration;

    public Action onDisappeared;

    private Renderer meshRenderer;
    private Vector3 targetScale;
    private bool isCollected = false;

    void Start()
    {
        meshRenderer = GetComponentInChildren(typeof(Renderer)) as Renderer;
        targetScale = transform.localScale;
        transform.localScale = Vector3.zero;

        StartCoroutine(LifecycleRoutine());
    }

    void Update()
    {
        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);
    }

    IEnumerator LifecycleRoutine()
    {
        float t = 0f;
        while (t != growDuration)
        {
            t = Mathf.MoveTowards(t, growDuration, Time.deltaTime);
            transform.localScale = Vector3.Lerp(Vector3.zero, targetScale, t / growDuration);
            yield return null;
        }
        transform.localScale = targetScale;

        float normalTime = Mathf.Max(0f, lifeTime - growDuration - blinkWarningTime);
        yield return new WaitForSeconds(normalTime);

        float blinkElapsed = 0f;
        while (blinkElapsed != blinkWarningTime)
        {
            if (meshRenderer != null)
                meshRenderer.enabled = !meshRenderer.enabled;

            float step = Mathf.Min(0.15f, blinkWarningTime - blinkElapsed);
            yield return new WaitForSeconds(step);
            blinkElapsed += step;
        }

        RemoveCrystal();
    }

    public void Collect()
    {
        if (isCollected) return;
        isCollected = true;
        RemoveCrystal();
    }

    private void RemoveCrystal()
    {
        onDisappeared?.Invoke();
        Destroy(gameObject);
    }
}

