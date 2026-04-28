using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemyShipManager : MonoBehaviour
{
    [SerializeField] GameObject[] _enemyShipPrefabs;
    [SerializeField] int _maxEnemies = 2;           // Chỉnh số enemy muốn spawn ở đây
    [SerializeField] float _firstSpawnInterval = 10f;
    [SerializeField] float _minSpawnRange = 500f, _maxSpawnRange = 2000f;

    List<GameObject> _enemyShips;
    float _spawnDelay;
    Transform _transform;
    int _totalSpawned = 0;      // Đếm tổng số đã spawn
    bool _allSpawned = false;   // Đã spawn đủ chưa

    int ActiveEnemies => _enemyShips.Count(e => e.activeSelf);

    bool CanSpawnEnemyShip
    {
        get
        {
            if (_allSpawned) return false;          // Đã spawn đủ rồi thì thôi
            _spawnDelay -= Time.deltaTime;
            return _spawnDelay <= 0f && _totalSpawned < _maxEnemies;
        }
    }

    GameObject RandomPrefab => _enemyShipPrefabs[Random.Range(0, _enemyShipPrefabs.Length)];

    void Awake()
    {
        _transform = transform;
    }

    void OnEnable()
    {
        _enemyShips = new List<GameObject>();
        _spawnDelay = _firstSpawnInterval;
        _totalSpawned = 0;
        _allSpawned = false;
    }

    void Update()
    {
        if (CanSpawnEnemyShip)
        {
            SpawnEnemyShip();
        }
    }

    void SpawnEnemyShip()
    {
        var spawnPosition = Random.insideUnitSphere * Random.Range(_minSpawnRange, _maxSpawnRange);
        var enemy = Instantiate(RandomPrefab, _transform);
        enemy.GetComponent<EnemyShipController>().ShipDestroyed.AddListener(OnShipDestroyed);
        _enemyShips.Add(enemy);
        enemy.transform.position = spawnPosition;

        _totalSpawned++;

        // Nếu đã spawn đủ số lượng thì đánh dấu
        if (_totalSpawned >= _maxEnemies)
        {
            _allSpawned = true;
        }
    }

    void OnShipDestroyed(int id)
    {
        for (var i = 0; i < _enemyShips.Count; ++i)
        {
            var ship = _enemyShips[i];
            if (ship.GetInstanceID() != id) continue;
            _enemyShips.RemoveAt(i);
            ship.GetComponent<EnemyShipController>().ShipDestroyed.RemoveListener(OnShipDestroyed);
            Destroy(ship.gameObject);
            return;
        }
    }
}