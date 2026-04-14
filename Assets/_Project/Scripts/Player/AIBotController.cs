using System.Collections.Generic;
using UnityEngine;

namespace KnockdownArena.Player
{
    /// <summary>
    /// Simple AI for offline prototype: finds nearest opponent, moves toward them,
    /// dashes when in range. Implements IInputProvider so PlayerController can
    /// consume bot decisions the same way as human input.
    /// </summary>
    public class AIBotController : MonoBehaviour, IInputProvider
    {
        [Header("Behavior")]
        [Tooltip("Distance at which the bot will trigger a dash toward the target.")]
        [SerializeField] private float dashTriggerDistance = 3.5f;

        [Tooltip("Re-evaluate target every N seconds.")]
        [SerializeField] private float retargetInterval = 0.75f;

        [Tooltip("Random wander applied while far from a target (0 = chase straight).")]
        [SerializeField] private float wanderAmount = 0.2f;

        private Transform _currentTarget;
        private float _retargetTimer;
        private bool _dashLatched;
        private Vector2 _moveInput;

        public Vector2 MoveInput => _moveInput;
        public bool DashPressed => ConsumeDashLatch();

        private bool ConsumeDashLatch()
        {
            if (!_dashLatched) return false;
            _dashLatched = false;
            return true;
        }

        private void Update()
        {
            _retargetTimer -= Time.deltaTime;
            if (_retargetTimer <= 0f || _currentTarget == null || !_currentTarget.gameObject.activeInHierarchy)
            {
                _currentTarget = FindNearestOpponent();
                _retargetTimer = retargetInterval;
            }

            if (_currentTarget == null)
            {
                _moveInput = Vector2.zero;
                return;
            }

            Vector3 toTarget = _currentTarget.position - transform.position;
            toTarget.y = 0f;

            Vector2 dir = new Vector2(toTarget.x, toTarget.z).normalized;
            if (wanderAmount > 0f)
            {
                Vector2 jitter = new Vector2(
                    Mathf.PerlinNoise(Time.time * 0.5f, transform.GetInstanceID()) - 0.5f,
                    Mathf.PerlinNoise(transform.GetInstanceID(), Time.time * 0.5f) - 0.5f);
                dir = (dir + jitter * wanderAmount).normalized;
            }
            _moveInput = dir;

            if (toTarget.magnitude <= dashTriggerDistance && !_dashLatched)
            {
                _dashLatched = true;
            }
        }

        private Transform FindNearestOpponent()
        {
            var all = PlayerRegistry.GetAll();
            Transform best = null;
            float bestDist = float.MaxValue;

            foreach (var p in all)
            {
                if (p == null || p.gameObject == gameObject) continue;
                if (!p.gameObject.activeInHierarchy) continue;

                float dist = (p.transform.position - transform.position).sqrMagnitude;
                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = p.transform;
                }
            }
            return best;
        }
    }

    /// <summary>
    /// Minimal registry to let bots find opponents. Players register/unregister on enable/disable.
    /// </summary>
    public static class PlayerRegistry
    {
        private static readonly List<PlayerHealth> _players = new();

        public static IReadOnlyList<PlayerHealth> GetAll() => _players;

        public static void Register(PlayerHealth p)
        {
            if (!_players.Contains(p)) _players.Add(p);
        }

        public static void Unregister(PlayerHealth p)
        {
            _players.Remove(p);
        }

        public static void Clear() => _players.Clear();
    }
}
