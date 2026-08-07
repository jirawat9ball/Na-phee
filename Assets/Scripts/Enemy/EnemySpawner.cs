using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]
    public struct StageConfig
    {
        public string stageName;
        public float spawnDelay;
        public float speedMultiplier;
    }

    [Header("Stage Settings")]
    public List<StageConfig> stages = new List<StageConfig>()
    {
        new StageConfig { stageName = "Stage 1", spawnDelay = 30f, speedMultiplier = 1.0f },
        new StageConfig { stageName = "Stage 2", spawnDelay = 20f, speedMultiplier = 1.25f },
        new StageConfig { stageName = "Stage 3+", spawnDelay = 15f, speedMultiplier = 1.5f }
    };

    public int currentStageIndex = 0;

    [Header("Timer Settings")]
    public bool autoStartTimer = true;

    [Header("Spawn Location Settings")]
    public Transform[] spawnPoints;

    [Header("Enemy Reference")]
    public GameObject enemyPrefab;
    public GameObject existingEnemyInstance;

    [Header("Events")]
    public UnityEvent onSpawnTimerStart;
    public UnityEvent onEnemySpawned;

    public float RemainingTime { get; private set; }
    public bool IsTimerRunning { get; private set; }
    public bool HasSpawned { get; private set; }

    private GameObject _activeEnemyInstance;

    private void Start()
    {
        if (existingEnemyInstance != null)
        {
            existingEnemyInstance.SetActive(false);
        }

        if (autoStartTimer)
        {
            StartSpawnTimer();
        }
    }

    public StageConfig GetCurrentStageConfig()
    {
        if (stages == null || stages.Count == 0)
        {
            return new StageConfig { stageName = "Default", spawnDelay = 30f, speedMultiplier = 1.0f };
        }
        int clampedIndex = Mathf.Clamp(currentStageIndex, 0, stages.Count - 1);
        return stages[clampedIndex];
    }

    public void StartSpawnTimer()
    {
        if (IsTimerRunning) return;

        HasSpawned = false;
        StageConfig currentConfig = GetCurrentStageConfig();
        RemainingTime = currentConfig.spawnDelay;
        IsTimerRunning = true;

        onSpawnTimerStart?.Invoke();
        StartCoroutine(SpawnTimerRoutine());
    }

    private IEnumerator SpawnTimerRoutine()
    {
        while (RemainingTime > 0f)
        {
            if (GameManager.Instance == null || GameManager.Instance.CurrentState == GameManager.GameState.Playing)
            {
                RemainingTime -= Time.deltaTime;
            }
            yield return null;
        }

        RemainingTime = 0f;
        IsTimerRunning = false;
        SpawnEnemy();
    }

    private void SpawnEnemy()
    {
        if (HasSpawned) return;

        Vector3 spawnPosition = transform.position;
        if (spawnPoints != null && spawnPoints.Length > 0)
        {
            int randomIndex = Random.Range(0, spawnPoints.Length);
            if (spawnPoints[randomIndex] != null)
            {
                spawnPosition = spawnPoints[randomIndex].position;
            }
        }

        StageConfig currentConfig = GetCurrentStageConfig();

        if (enemyPrefab != null)
        {
            if (_activeEnemyInstance == null)
            {
                _activeEnemyInstance = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
            }
            else
            {
                _activeEnemyInstance.transform.position = spawnPosition;
                _activeEnemyInstance.SetActive(true);
            }
        }
        else if (existingEnemyInstance != null)
        {
            _activeEnemyInstance = existingEnemyInstance;
            _activeEnemyInstance.transform.position = spawnPosition;
            _activeEnemyInstance.SetActive(true);
        }
        else
        {
            return;
        }

        EnemyAI enemyAI = _activeEnemyInstance.GetComponent<EnemyAI>();
        if (enemyAI != null)
        {
            enemyAI.InitSpawn(spawnPosition, currentConfig.speedMultiplier);
            enemyAI.onReturnedToSpawn.RemoveListener(OnEnemyReturnedToSpawn);
            enemyAI.onReturnedToSpawn.AddListener(OnEnemyReturnedToSpawn);
        }

        HasSpawned = true;
        onEnemySpawned?.Invoke();
    }

    private void OnEnemyReturnedToSpawn()
    {
        currentStageIndex++;
        StartSpawnTimer();
    }
}
