using KnockdownArena.Data;
using UnityEngine;

namespace KnockdownArena.Player
{
    /// <summary>
    /// Handles the rigidbody, mass, and knockback for a player.
    /// Separate from PlayerController so movement/dash logic stays readable.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerPhysics : MonoBehaviour
    {
        [SerializeField] private CharacterDataSO characterData;

        private Rigidbody _rb;
        private float _massMultiplier = 1f;
        private float _knockbackMultiplier = 1f;

        public Rigidbody Rigidbody => _rb;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.mass = characterData.mass;
            _rb.linearDamping = 1.5f;
            _rb.angularDamping = 5f;
            _rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            _rb.interpolation = RigidbodyInterpolation.Interpolate;
            _rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        }

        public void SetMassMultiplier(float multiplier)
        {
            _massMultiplier = Mathf.Max(0.1f, multiplier);
            _rb.mass = characterData.mass * _massMultiplier;
        }

        public void SetKnockbackMultiplier(float multiplier)
        {
            _knockbackMultiplier = multiplier;
        }

        public void ResetMultipliers()
        {
            SetMassMultiplier(1f);
            _knockbackMultiplier = 1f;
        }

        public void ApplyKnockback(Vector3 direction, float force)
        {
            direction.y = 0f;
            _rb.AddForce(direction.normalized * force * _knockbackMultiplier, ForceMode.Impulse);
        }

        private void OnCollisionEnter(Collision collision)
        {
            // Dash-on-dash collisions: both players push each other.
            // Base mechanic: if I'm moving faster than opponent, I knock them back.
            if (!collision.rigidbody) return;

            var otherPhysics = collision.gameObject.GetComponent<PlayerPhysics>();
            if (otherPhysics == null) return;

            Vector3 knockDir = (collision.transform.position - transform.position);
            float relSpeed = _rb.linearVelocity.magnitude;

            // Only apply extra knockback if we're the faster one (dashing player).
            if (relSpeed > collision.relativeVelocity.magnitude * 0.5f)
            {
                otherPhysics.ApplyKnockback(knockDir, characterData.knockbackForce);
            }
        }
    }
}
