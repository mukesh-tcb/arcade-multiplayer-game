using UnityEngine;

namespace KnockdownArena.Data
{
    [CreateAssetMenu(fileName = "CharacterData", menuName = "Knockdown Arena/Character Data")]
    public class CharacterDataSO : ScriptableObject
    {
        [Header("Identity")]
        public string characterName = "Default";
        public Sprite icon;
        public GameObject modelPrefab;

        [Header("Movement")]
        [Tooltip("Movement speed in units/second.")]
        public float moveSpeed = 6f;

        [Tooltip("Turn rate in degrees/second.")]
        public float turnSpeed = 720f;

        [Header("Dash")]
        [Tooltip("Dash force applied as an impulse.")]
        public float dashForce = 25f;

        [Tooltip("Cooldown between dashes (seconds).")]
        public float dashCooldown = 1.5f;

        [Tooltip("Duration the dash impulse persists (seconds).")]
        public float dashDuration = 0.2f;

        [Header("Physics")]
        [Tooltip("Base mass — affects knockback received.")]
        public float mass = 1f;

        [Tooltip("Knockback multiplier applied to opponents on collision.")]
        public float knockbackForce = 10f;
    }
}
