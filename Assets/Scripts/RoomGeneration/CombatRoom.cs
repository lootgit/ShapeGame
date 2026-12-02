using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CombatRoom : MonoBehaviour
{
    [Header("Spawn Positions")]
    [SerializeField] private Transform[] _spawnPositions = new Transform[20];

    [Header("Spawn Chance")]
    [Range(0f, 100f)]
    [SerializeField] private float _spawnChance = 75f;

    [Header("Enemy Prefabs")]
    [SerializeField] private List<GameObject> _enemyPrefabs = new List<GameObject>();

    [Header("Spawn Amount")]
    [SerializeField] private int _minSpawnAmount = 3;
    [SerializeField] private int _maxSpawnAmount = 8;

    [Header("Spawn Delay")]
    [SerializeField] private float _minSpawnDelay = 0.5f;
    [SerializeField] private float _maxSpawnDelay = 2f;

    [Header("Room Doors")]
    [SerializeField] private RoomDoor[] _roomDoors;

    private readonly List<GameObject> _spawnedEnemies = new List<GameObject>();

    private bool _hasSpawned;
    private bool _roomCleared;
    private bool _isSpawning;

    private void Awake()
    {
        if (_roomDoors == null || _roomDoors.Length == 0)
            _roomDoors = GetComponentsInChildren<RoomDoor>(true);
    }

    private void OnTriggerEnter(Collider other)
    {
        EntityData entity = other.GetComponentInParent<EntityData>();

        if (entity == null || entity._isEnemy)
            return;

        EnterRoom();
    }

    public void EnterRoom()
    {
        if (_hasSpawned || _roomCleared)
            return;

        GameManager.Instance?.RegisterCombatRoom(this);

        Debug.Log($"{name}: Player entered combat room.");

        StartCoroutine(SpawnEnemies());
    }

    private IEnumerator SpawnEnemies()
    {
        if (_enemyPrefabs.Count == 0)
        {
            Debug.LogError($"{name}: No enemy prefabs assigned!");
            yield break;
        }

        List<int> validPositions = new List<int>();
        List<int> availablePositions = new List<int>();

        for (int i = 0; i < _spawnPositions.Length; i++)
        {
            if (_spawnPositions[i] == null)
                continue;

            validPositions.Add(i);

            if (Random.Range(0f, 100f) < _spawnChance)
                availablePositions.Add(i);
        }

        if (validPositions.Count == 0)
        {
            Debug.LogError($"{name}: No spawn positions assigned!");
            yield break;
        }

        int minAmount = Mathf.Clamp(_minSpawnAmount, 1, validPositions.Count);
        int maxAmount = Mathf.Clamp(_maxSpawnAmount, minAmount, validPositions.Count);
        int spawnAmount = Random.Range(minAmount, maxAmount + 1);

        if (availablePositions.Count < spawnAmount)
        {
            foreach (int position in validPositions)
            {
                if (availablePositions.Contains(position))
                    continue;

                availablePositions.Add(position);

                if (availablePositions.Count >= spawnAmount)
                    break;
            }
        }

        SetDoorsLocked(true);

        _isSpawning = true;
        _hasSpawned = true;

        for (int i = 0; i < spawnAmount; i++)
        {
            int randomIndex = Random.Range(0, availablePositions.Count);
            int positionIndex = availablePositions[randomIndex];
            availablePositions.RemoveAt(randomIndex);

            GameObject prefab = _enemyPrefabs[Random.Range(0, _enemyPrefabs.Count)];

            GameObject enemy = Instantiate(prefab, _spawnPositions[positionIndex].position, _spawnPositions[positionIndex].rotation, transform);

            _spawnedEnemies.Add(enemy);
            GameManager.Instance?.UpdateEnemyCount(_spawnedEnemies.Count);

            if (i < spawnAmount - 1)
                yield return new WaitForSeconds(Random.Range(_minSpawnDelay, _maxSpawnDelay));
        }

        _isSpawning = false;

        GameManager.Instance?.UpdateEnemyCount(_spawnedEnemies.Count);

        Debug.Log($"{name}: Spawned {_spawnedEnemies.Count} enemies. Doors locked.");
    }

    private void Update()
    {
        if (!_hasSpawned || _roomCleared || _isSpawning)
            return;

        int previousCount = _spawnedEnemies.Count;

        _spawnedEnemies.RemoveAll(enemy =>
            enemy == null || !enemy.activeInHierarchy
        );

        int killedCount = previousCount - _spawnedEnemies.Count;

        if (killedCount > 0)
        {
            GameManager.Instance?.RegisterEnemyKill(killedCount);
            GameManager.Instance?.UpdateEnemyCount(_spawnedEnemies.Count);
        }

        if (_spawnedEnemies.Count == 0)
            ClearRoom();
    }

    private void ClearRoom()
    {
        if (_roomCleared)
            return;

        _roomCleared = true;
        SetDoorsLocked(false);

        GameManager.Instance?.RegisterCombatRoomCleared(this);

        Debug.Log($"{name}: Combat room cleared! Doors unlocked.");
    }

    private void SetDoorsLocked(bool locked)
    {
        foreach (RoomDoor door in _roomDoors)
        {
            if (door != null)
                door.SetLocked(locked);
        }
    }
}