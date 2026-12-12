using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class SecurityCamera : MonoBehaviour
{
    [Header("Настройки патрулирования")]
    [SerializeField] private float patrolAngle = 45f;
    [SerializeField] private float rotationSpeed = 40f;
    [SerializeField] private float pauseDuration = 1f;

    [Header("Событие обнаружения")]
    [SerializeField] private UnityEvent onPlayerSpotted;

    private Quaternion leftRotation;
    private Quaternion rightRotation;

    void Start()
    {
        Quaternion startRotation = transform.localRotation;
        leftRotation = startRotation * Quaternion.Euler(0f, -patrolAngle, 0f);
        rightRotation = startRotation * Quaternion.Euler(0f, patrolAngle, 0f);

        StartCoroutine(PatrolRoutine());
    }

    IEnumerator PatrolRoutine()
    {
        while (true)
        {
            yield return RotateTo(rightRotation);
            yield return new WaitForSeconds(pauseDuration);

            yield return RotateTo(leftRotation);
            yield return new WaitForSeconds(pauseDuration);
        }
    }

    IEnumerator RotateTo(Quaternion targetRotation)
    {
        while (Quaternion.Angle(transform.localRotation, targetRotation) > 0.1f)
        {
            transform.localRotation = Quaternion.RotateTowards(
                transform.localRotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
            yield return null;
        }
        transform.localRotation = targetRotation;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            onPlayerSpotted.Invoke();
        }
    }
}
