using System;
using System.Collections;
using UnityEngine;

public class Round : MonoBehaviour
{
    private const float TickInterval = 1f;

    [SerializeField] private int _roundDuration = 60;
    [SerializeField] private StarPlayer _player;
    [SerializeField] private CrystalSpawner _spawner;

    public event Action RoundEnded;

    private int _scoreCount = 0;
    private bool _isRoundActive = true;

    private void OnEnable()
    {
        if (_player != null)
        {
            _player.CrystalCollected += AddScore;
        }
    }

    private void OnDisable()
    {
        if (_player != null)
        {
            _player.CrystalCollected -= AddScore;
        }
    }

    private void Start()
    {
        StartCoroutine(TimerRoutine());
    }

    private IEnumerator TimerRoutine()
    {
        int timeLeft = _roundDuration;

        while (timeLeft > 0)
        {
            Debug.Log("Осталось времени: " + timeLeft + " сек.");
            yield return new WaitForSeconds(TickInterval);
            timeLeft--;
        }

        _isRoundActive = false;
        Debug.Log("=== ВРЕМЯ ВЫШЛО! Итоговый счёт: " + _scoreCount + " ===");

        if (_player != null) _player.DisableControl();
        if (_spawner != null) _spawner.StopSpawning();
        RoundEnded?.Invoke();
    }

    private void AddScore(int points)
    {
        if (!_isRoundActive) return;

        _scoreCount += points;
        Debug.Log("Кристалл собран (+" + points + ")! Текущий счёт: " + _scoreCount);
    }
}
