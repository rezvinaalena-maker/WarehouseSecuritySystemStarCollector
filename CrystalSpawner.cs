using System.Collections;
using UnityEngine;

public class CrystalSpawner : MonoBehaviour
{
    [Header("Префабы кристаллов")]
    [SerializeField] private Crystal _normalCrystalPrefab;
    [SerializeField] private Crystal _goldenCrystalPrefab;
    [Range(0f, 1f)][SerializeField] private float _goldenChance = 0.25f;

    [Header("Настройки спавна")]
    [SerializeField] private Vector2 _areaSize = new Vector2(10f, 10f);
    [SerializeField] private float _spawnHeight = 0.7f;
    [SerializeField] private float _spawnInterval = 1.5f;
    [SerializeField] private int _maxCrystalCount = 6;

    private int _crystalCount = 0;
    private bool _isSpawning = true;

    private void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        while (_isSpawning)
        {
            if (_crystalCount < _maxCrystalCount)
            {
                SpawnOne();
            }
            yield return new WaitForSeconds(_spawnInterval);
        }
    }

    private void SpawnOne()
    {
        float randomX = Random.Range(-_areaSize.x / 2f, _areaSize.x / 2f);
        float randomZ = Random.Range(-_areaSize.y / 2f, _areaSize.y / 2f);

        Vector3 spawnPosition = transform.TransformPoint(new Vector3(randomX, _spawnHeight, randomZ));

        bool isGolden = _goldenCrystalPrefab != null && Random.value < _goldenChance;
        Crystal prefab = isGolden ? _goldenCrystalPrefab : _normalCrystalPrefab;

        Crystal spawned = Instantiate(prefab, spawnPosition, Quaternion.identity);
        _crystalCount++;

        spawned.Disappeared += DecreaseCrystalCount;
    }

    private void DecreaseCrystalCount()
    {
        _crystalCount--;
    }

    public void StopSpawning()
    {
        _isSpawning = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(new Vector3(0, _spawnHeight, 0), new Vector3(_areaSize.x, 0.2f, _areaSize.y));
    }
}
