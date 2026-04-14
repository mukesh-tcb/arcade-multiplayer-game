using System.Collections.Generic;
using KnockdownArena.Data;
using UnityEngine;

namespace KnockdownArena.PowerUps
{
    /// <summary>
    /// Spawns power-up pickups on the arena at random positions at a fixed interval.
    /// </summary>
    public class PowerUpSpawner : MonoBehaviour
    {
        [SerializeField] private MatchConfigSO config;
        [SerializeField] private PowerUpDataSO[] powerUpPool;
        [SerializeField] private Transform arenaCenter;
        [SerializeField] private float spawnRadius = 8f;
        [SerializeField] private float spawnHeight = 0.6f;

        private float _nextSpawnTime;
        private readonly List<GameObject> _activePickups = new();
        private bool _running;

        public void Begin()
        {
            _running = true;
            _nextSpawnTime = Time.time + config.powerUpSpawnInterval;
        }

        public void Stop()
        {
            _running = false;
        }

        private void Update()
        {
            if (!_running) return;

            _activePickups.RemoveAll(go => go == null);

            if (Time.time < _nextSpawnTime) return;
            if (_activePickups.Count >= config.maxActivePowerUps) return;
            if (powerUpPool == null || powerUpPool.Length == 0) return;

            _nextSpawnTime = Time.time + config.powerUpSpawnInterval;

            var data = powerUpPool[Random.Range(0, powerUpPool.Length)];
            if (data == null || data.pickupPrefab == null) return;

            Vector2 offset = Random.insideUnitCircle * spawnRadius;
            Vector3 pos = (arenaCenter != null ? arenaCenter.position : Vector3.zero)
                + new Vector3(offset.x, spawnHeight, offset.y);

            var go = Instantiate(data.pickupPrefab, pos, Quaternion.identity);
            var pickup = go.GetComponent<PowerUpPickup>();
            if (pickup != null) pickup.Configure(data);

            _activePickups.Add(go);
        }
    }
}
