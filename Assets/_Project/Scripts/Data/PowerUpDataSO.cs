using UnityEngine;

namespace KnockdownArena.Data
{
    [CreateAssetMenu(fileName = "PowerUpData", menuName = "Knockdown Arena/Power-Up Data")]
    public class PowerUpDataSO : ScriptableObject
    {
        [Header("Identity")]
        public PowerUpType type;
        public string displayName;
        public Color pickupColor = Color.yellow;
        public GameObject pickupPrefab;

        [Header("Effect")]
        [Tooltip("How long the power-up lasts after pickup (seconds).")]
        public float durationSeconds = 8f;

        [Tooltip("Mass multiplier — used by Heavy power-up.")]
        public float massMultiplier = 2f;

        [Tooltip("Speed multiplier — used by Speed power-up.")]
        public float speedMultiplier = 1.5f;

        [Tooltip("Knockback multiplier — used by Heavy and Shockwave.")]
        public float knockbackMultiplier = 1.5f;

        [Tooltip("Shockwave radius in units — used by Shockwave.")]
        public float shockwaveRadius = 5f;
    }
}
