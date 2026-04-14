using KnockdownArena.Data;
using UnityEngine;

namespace KnockdownArena.Player
{
    /// <summary>
    /// Translates input into movement and dash impulses on the rigidbody.
    /// </summary>
    [RequireComponent(typeof(PlayerPhysics))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private CharacterDataSO characterData;
        [SerializeField] private MonoBehaviour inputProviderBehaviour;

        private IInputProvider _input;
        private PlayerPhysics _physics;
        private float _speedMultiplier = 1f;
        private float _dashCooldownRemaining;
        private float _dashActiveRemaining;
        private bool _isDashing;

        public bool IsDashing => _isDashing;

        private void Awake()
        {
            _physics = GetComponent<PlayerPhysics>();
            _input = inputProviderBehaviour as IInputProvider;
            if (_input == null)
            {
                Debug.LogError($"{name}: assigned input provider does not implement IInputProvider.");
            }
        }

        public void SetSpeedMultiplier(float multiplier)
        {
            _speedMultiplier = Mathf.Max(0.1f, multiplier);
        }

        public void ResetMultipliers()
        {
            _speedMultiplier = 1f;
        }

        private void FixedUpdate()
        {
            if (_input == null) return;

            _dashCooldownRemaining = Mathf.Max(0f, _dashCooldownRemaining - Time.fixedDeltaTime);

            Vector2 raw = _input.MoveInput;
            Vector3 moveDir = new Vector3(raw.x, 0f, raw.y);

            // Facing
            if (moveDir.sqrMagnitude > 0.01f)
            {
                Quaternion target = Quaternion.LookRotation(moveDir, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation, target,
                    characterData.turnSpeed * Time.fixedDeltaTime);
            }

            // Dash impulse
            if (_input.DashPressed && _dashCooldownRemaining <= 0f && moveDir.sqrMagnitude > 0.01f)
            {
                _physics.Rigidbody.AddForce(moveDir.normalized * characterData.dashForce, ForceMode.Impulse);
                _dashCooldownRemaining = characterData.dashCooldown;
                _dashActiveRemaining = characterData.dashDuration;
                _isDashing = true;
            }

            if (_dashActiveRemaining > 0f)
            {
                _dashActiveRemaining -= Time.fixedDeltaTime;
                if (_dashActiveRemaining <= 0f) _isDashing = false;
            }

            // Base movement (applied even during dash so momentum steers)
            Vector3 desiredVelocity = moveDir * (characterData.moveSpeed * _speedMultiplier);
            Vector3 current = _physics.Rigidbody.linearVelocity;
            Vector3 delta = new Vector3(desiredVelocity.x - current.x, 0f, desiredVelocity.z - current.z);
            _physics.Rigidbody.AddForce(delta * 8f, ForceMode.Acceleration);
        }
    }
}
