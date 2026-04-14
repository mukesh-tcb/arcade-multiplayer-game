using System;
using System.Collections;
using System.Collections.Generic;
using KnockdownArena.Arena;
using KnockdownArena.Data;
using KnockdownArena.Player;
using KnockdownArena.PowerUps;
using UnityEngine;

namespace KnockdownArena.Core
{
    /// <summary>
    /// Runs the offline match loop: countdown → play → end.
    /// Spawns local player + AI bots, starts arena shrink, manages power-up spawner,
    /// ends the match when only one player remains or the timer expires.
    /// </summary>
    public class MatchManager : MonoBehaviour
    {
        [Header("Config")]
        [SerializeField] private MatchConfigSO config;
        [SerializeField] private CharacterDataSO defaultCharacter;

        [Header("Scene References")]
        [SerializeField] private ArenaShrinkSystem arenaShrink;
        [SerializeField] private PowerUpSpawner powerUpSpawner;
        [SerializeField] private Transform[] spawnPoints;

        [Header("Prefabs")]
        [SerializeField] private GameObject playerPrefab;
        [SerializeField] private GameObject aiBotPrefab;

        [Header("Bots")]
        [SerializeField, Range(0, 7)] private int botCount = 3;

        public event Action<MatchState> OnStateChanged;
        public event Action<PlayerHealth> OnMatchEnded; // winner (or null on timeout draw)

        public MatchState State { get; private set; } = MatchState.Idle;
        public float CountdownRemaining { get; private set; }
        public float MatchTimeRemaining { get; private set; }

        private readonly List<PlayerHealth> _participants = new();

        private void Start()
        {
            StartCoroutine(RunMatch());
        }

        private IEnumerator RunMatch()
        {
            SpawnParticipants();
            SetState(MatchState.Countdown);

            CountdownRemaining = config.preMatchCountdown;
            while (CountdownRemaining > 0f)
            {
                CountdownRemaining -= Time.deltaTime;
                yield return null;
            }

            SetState(MatchState.Playing);
            MatchTimeRemaining = config.matchDurationSeconds;

            if (arenaShrink != null) arenaShrink.BeginShrinking();
            if (powerUpSpawner != null) powerUpSpawner.Begin();

            while (MatchTimeRemaining > 0f && AliveCount() > 1)
            {
                MatchTimeRemaining -= Time.deltaTime;
                yield return null;
            }

            if (arenaShrink != null) arenaShrink.Stop();
            if (powerUpSpawner != null) powerUpSpawner.Stop();

            PlayerHealth winner = GetLastSurvivor();
            SetState(MatchState.Ended);
            OnMatchEnded?.Invoke(winner);
        }

        private void SpawnParticipants()
        {
            PlayerRegistry.Clear();
            _participants.Clear();

            int total = Mathf.Min(1 + botCount, spawnPoints.Length);

            // Spawn player at index 0
            if (playerPrefab != null && spawnPoints.Length > 0)
            {
                var localPlayer = Instantiate(playerPrefab, spawnPoints[0].position, spawnPoints[0].rotation);
                Register(localPlayer);
            }

            // Spawn bots at subsequent indexes
            for (int i = 1; i < total; i++)
            {
                if (aiBotPrefab == null) break;
                var bot = Instantiate(aiBotPrefab, spawnPoints[i].position, spawnPoints[i].rotation);
                Register(bot);
            }
        }

        private void Register(GameObject go)
        {
            var h = go.GetComponent<PlayerHealth>();
            if (h == null) return;
            _participants.Add(h);
            h.OnKnockedOut += OnPlayerKnockedOut;
        }

        private void OnPlayerKnockedOut(PlayerHealth p)
        {
            p.OnKnockedOut -= OnPlayerKnockedOut;
        }

        private int AliveCount()
        {
            int alive = 0;
            foreach (var p in _participants) if (p != null && p.IsAlive) alive++;
            return alive;
        }

        private PlayerHealth GetLastSurvivor()
        {
            PlayerHealth last = null;
            foreach (var p in _participants)
            {
                if (p != null && p.IsAlive)
                {
                    if (last != null) return null; // more than one alive → timeout draw
                    last = p;
                }
            }
            return last;
        }

        private void SetState(MatchState newState)
        {
            State = newState;
            OnStateChanged?.Invoke(newState);
        }
    }
}
