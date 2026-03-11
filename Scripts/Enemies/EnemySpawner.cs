using System.Collections;
using UnityEngine;
using System.Collections.Generic;

[System.Serializable]

public class EnemySpawner : MonoBehaviour
{
    public static EnemySpawner Instance { get; private set; }

    [SerializeField] private GameObject _grass;

    [SerializeField] private float _recoverySpawnTime = 5f;
    [SerializeField] private float _minRecoveySpawnTime = 2f;

    [SerializeField] private float _baseIncreaseEnemy = 2f;
    [SerializeField] private float _increaseEnemy = 2f;
    [SerializeField] private int _maxEnemyPerWave = 30;
    [SerializeField] private int _wavesPerIncreaseEnemy = 2;

    [SerializeField] private float _baseChanceEliteEnemy = 1f;
    [SerializeField] private float _increaseChanceEliteEnemy = 1f;
    [SerializeField] private int _wawesPerIncreaseChanceElite = 2;
    [SerializeField] private float _maxChanceEliteEnemy = 10f;

    [SerializeField] private float _minDistSpawnEnemyFromPlayer = 10f;
    [SerializeField] private float _spawnRadius = 15f;

    private List<GameObject> _enemies = new List<GameObject>();

    public EnemiesSO _defaultEnemies;
    public EnemiesSO _eliteEnemies;

    private float _currentEnemySpawn;

    private float _currentChanceEliteEnemy;

    private int _currentWave;

    private float _currentRecoverySpawnTime;

    private void Start()
    {
        Instance = this;

        _currentEnemySpawn = _increaseEnemy;
        _currentRecoverySpawnTime = _recoverySpawnTime;
        _currentChanceEliteEnemy = _baseChanceEliteEnemy;
        _currentWave = 1;

        StartCoroutine(WaweSpawnCycle());
    }

    public void StartNewFloor()
    {
        StopAllCoroutines();
        foreach (var enemy in _enemies)
        {
            if (enemy != null)
            {
                Destroy(enemy);
            }
        }

        _enemies.Clear();
        _currentWave = 1;
        _currentEnemySpawn = _baseIncreaseEnemy + _baseIncreaseEnemy * (_currentWave / 2);

        _currentRecoverySpawnTime = Mathf.Max(_minRecoveySpawnTime, _recoverySpawnTime 
            * Mathf.Pow(0.97f, _currentWave));

        StartCoroutine(WaweSpawnCycle());
    }

    IEnumerator WaweSpawnCycle()
    {
        while (Player.Instance.IsAlive())
        {
            yield return new WaitForSeconds(_currentRecoverySpawnTime);
            SpawnWawe();

            _currentWave++;

            _currentEnemySpawn = Mathf.Min(_maxEnemyPerWave, 
                _baseIncreaseEnemy + _increaseEnemy * (_currentWave / _wavesPerIncreaseEnemy));

            _currentRecoverySpawnTime = Mathf.Max(_minRecoveySpawnTime, 
                _recoverySpawnTime * Mathf.Pow(0.97f, _currentWave));

            _currentChanceEliteEnemy = Mathf.Min(_maxChanceEliteEnemy,
                _baseChanceEliteEnemy + _increaseChanceEliteEnemy * (_currentWave / _wawesPerIncreaseChanceElite));
        }
    }

    private void SpawnWawe()
    {
        for (int i = 0; i < _currentEnemySpawn; i++)
        {
            SpawnRandomEnemy();
        }
    }

    private void SpawnRandomEnemy()
    {
        GameObject enemy;

        if (UnityEngine.Random.Range(0.01f, 100f) <= _currentChanceEliteEnemy)
        {
            enemy = SelectRandomEnemyByWeight(_eliteEnemies);
        }
        else
        {
            enemy = SelectRandomEnemyByWeight(_defaultEnemies);
        }

        Vector3 enemyPosition = FindValidPosForEnemy();

        if (enemy != null)
        {
            GameObject Enemy = Instantiate(enemy, enemyPosition, Quaternion.identity);
            _enemies.Add(Enemy);
        }
    }

    public GameObject SelectRandomEnemyByWeight(EnemiesSO typeEnemies)
    {
        float totalWeight = 0f;
        foreach (EnemyTypes enemyType in typeEnemies.enemies)
        {
            totalWeight += enemyType.spawnWeight;
        }

        float randomValue = Random.Range(0f, totalWeight);
        float currentWeight = 0f;

        foreach (EnemyTypes enemyType in typeEnemies.enemies)
        {
            currentWeight += enemyType.spawnWeight;

            if (randomValue <= currentWeight)
            {
                return enemyType.prefab;
            }
        }

        return typeEnemies.enemies[0].prefab;
    }

    private Vector3 FindValidPosForEnemy()
    {
        Vector3 spawnPosition;
        int attemps = 0;
        int maxAttemps = 200;

        do
        {
            Vector2 randomCirclePos = Random.insideUnitCircle * _spawnRadius;

            spawnPosition = Player.Instance.transform.position 
                + new Vector3(randomCirclePos.x, randomCirclePos.y, 0);

            Collider2D[] colliders = Physics2D.OverlapCircleAll(spawnPosition, 1f);
            attemps++;
            if (Vector3.Distance(spawnPosition, Player.Instance.transform.position) 
                >= _minDistSpawnEnemyFromPlayer && colliders.Length == 1)
            {
                break;
            }
        }
        while (attemps <= maxAttemps);

        return spawnPosition;
    }
}
