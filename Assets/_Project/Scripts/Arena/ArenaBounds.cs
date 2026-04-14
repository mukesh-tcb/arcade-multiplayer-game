using KnockdownArena.Player;
using UnityEngine;

namespace KnockdownArena.Arena
{
    /// <summary>
    /// Detects players falling below the arena floor plane and triggers a knockout.
    /// Attach to an empty GameObject; the Y threshold is the fall-off height.
    /// </summary>
    public class ArenaBounds : MonoBehaviour
    {
        [Tooltip("Players below this Y value are knocked out.")]
        [SerializeField] private float knockoutYThreshold = -5f;

        [Tooltip("How often (seconds) to scan for out-of-bounds players.")]
        [SerializeField] private float scanInterval = 0.1f;

        private float _nextScan;

        private void Update()
        {
            if (Time.time < _nextScan) return;
            _nextScan = Time.time + scanInterval;

            foreach (var p in PlayerRegistry.GetAll())
            {
                if (p == null || !p.IsAlive) continue;
                if (p.transform.position.y < knockoutYThreshold)
                {
                    p.TakeKnockout();
                }
            }
        }
    }
}
