using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class RoundManager : MonoBehaviour
{
    [SerializeField] private int roundDuration = 60;
    [SerializeField] private StarPlayer player;
    [SerializeField] private UnityEvent onRoundEnded;

    private int score = 0;
    private bool isRoundActive = true;

    void Start()
    {
        StartCoroutine(TimerRoutine());
    }

    IEnumerator TimerRoutine()
    {
        int timeLeft = roundDuration;

        while (timeLeft != 0)
        {
            Debug.Log("Осталось времени: " + timeLeft + " сек.");
            yield return new WaitForSeconds(1f);
            timeLeft--;
        }

        isRoundActive = false;
        Debug.Log("=== ВРЕМЯ ВЫШЛО! Итоговый счёт: " + score + " ===");
        onRoundEnded.Invoke();
    }

    public void AddScoreFromPlayer()
    {
        if (!isRoundActive || player == null) return;

        int points = player.LastCollectedPoints;
        score += points;
        Debug.Log("Кристалл собран (+" + points + ")! Текущий счёт: " + score);
    }
}
