using KnockdownArena.Data;
using UnityEngine;

namespace KnockdownArena.Arena
{
    /// <summary>
    /// Shrinks the arena from <see cref="MatchConfigSO.startingArenaRadius"/>
    /// to <see cref="MatchConfigSO.finalArenaRadius"/> over the configured duration.
    /// The arena is expected to be a cylinder or disc with uniform X/Z scale.
    /// </summary>
    public class ArenaShrinkSystem : MonoBehaviour
    {
        [SerializeField] private MatchConfigSO config;

        [Tooltip("Transform of the visual arena mesh. X/Z scale is updated; Y preserved.")]
        [SerializeField] private Transform arenaVisual;

        [Tooltip("Collider whose radius will be shrunk. Leave null if not using a separate collider.")]
        [SerializeField] private SphereCollider arenaCollider;

        private float _matchStartTime;
        private bool _running;

        private void Awake()
        {
            ApplyRadius(config.startingArenaRadius);
        }

        public void BeginShrinking()
        {
            _matchStartTime = Time.time;
            _running = true;
        }

        public void Stop()
        {
            _running = false;
        }

        private void Update()
        {
            if (!_running) return;

            float elapsed = Time.time - _matchStartTime;
            float t = Mathf.InverseLerp(
                config.shrinkStartDelay,
                config.shrinkStartDelay + config.shrinkDuration,
                elapsed);

            float radius = Mathf.Lerp(config.startingArenaRadius, config.finalArenaRadius, t);
            ApplyRadius(radius);
        }

        private void ApplyRadius(float radius)
        {
            if (arenaVisual != null)
            {
                var s = arenaVisual.localScale;
                s.x = radius * 2f;
                s.z = radius * 2f;
                arenaVisual.localScale = s;
            }
            if (arenaCollider != null)
            {
                arenaCollider.radius = radius;
            }
        }
    }
}
