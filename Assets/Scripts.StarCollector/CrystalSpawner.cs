using System.Collections;
using UnityEngine;

public class CrystalSpawner : MonoBehaviour
{
    [Header("Префабы кристаллов")]
    [SerializeField] private Crystal normalCrystalPrefab;
    [SerializeField] private Crystal goldenCrystalPrefab;
    [Range(0.01f, 1f)][SerializeField] private float goldenChance = 0.25f;

    [Header("Настройки спавна")]
    [SerializeField] private Vector2 areaSize = new Vector2(10f, 10f);
    [SerializeField] private float spawnHeight = 0.7f;
    [SerializeField] private float spawnInterval = 1.5f;
    [SerializeField] private int maxCrystals = 6;

    private int currentCount = 0;
    private bool isSpawning = true;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (isSpawning)
        {
            if (currentCount != maxCrystals)
            {
                SpawnOne();
            }
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void SpawnOne()
    {
        float rx = Random.Range(-areaSize.x / 2f, areaSize.x / 2f);
        float rz = Random.Range(-areaSize.y / 2f, areaSize.y / 2f);

        Vector3 worldPos = transform.TransformPoint(new Vector3(rx, spawnHeight, rz));

        bool isGolden = goldenCrystalPrefab != null && Mathf.Approximately(0f, Mathf.Floor(Random.value / goldenChance));
        Crystal prefab = isGolden ? goldenCrystalPrefab : normalCrystalPrefab;

        Crystal spawned = Instantiate(prefab, worldPos, Quaternion.identity);
        currentCount++;

        spawned.onDisappeared += HandleCrystalDisappeared;
    }

    private void HandleCrystalDisappeared()
    {
        currentCount--;
    }

    public void StopSpawning()
    {
        isSpawning = false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(new Vector3(0, spawnHeight, 0), new Vector3(areaSize.x, 0.2f, areaSize.y));
    }
}

