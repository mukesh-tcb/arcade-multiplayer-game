using UnityEngine;

namespace KnockdownArena.Data
{
    [CreateAssetMenu(fileName = "MatchConfig", menuName = "Knockdown Arena/Match Config")]
    public class MatchConfigSO : ScriptableObject
    {
        [Header("Timing")]
        [Tooltip("Total match duration in seconds.")]
        public float matchDurationSeconds = 60f;

        [Tooltip("Countdown seconds shown before the match starts.")]
        public int preMatchCountdown = 3;

        [Header("Arena")]
        [Tooltip("Starting radius of the arena (units).")]
        public float startingArenaRadius = 10f;

        [Tooltip("Final radius when arena finishes shrinking.")]
        public float finalArenaRadius = 3f;

        [Tooltip("Seconds before shrinking begins.")]
        public float shrinkStartDelay = 15f;

        [Tooltip("Total seconds over which the arena shrinks.")]
        public float shrinkDuration = 30f;

        [Header("Power-ups")]
        [Tooltip("Seconds between power-up spawns.")]
        public float powerUpSpawnInterval = 10f;

        [Tooltip("Maximum simultaneous power-ups on the arena.")]
        public int maxActivePowerUps = 3;

        [Header("Players")]
        [Tooltip("Max players per match (host + clients + bots).")]
        public int maxPlayers = 8;

        [Tooltip("Player lives per match.")]
        public int playerLives = 1;
    }
}
