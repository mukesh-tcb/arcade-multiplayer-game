using System.Collections;
using KnockdownArena.Data;
using KnockdownArena.Player;
using UnityEngine;

namespace KnockdownArena.PowerUps
{
    /// <summary>
    /// Sits on the arena floor; applies its effect to the first player that touches it.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class PowerUpPickup : MonoBehaviour
    {
        [SerializeField] private PowerUpDataSO data;
        [SerializeField] private Renderer visualRenderer;

        private bool _consumed;

        public void Configure(PowerUpDataSO newData)
        {
            data = newData;
            if (visualRenderer != null && data != null)
            {
                var mat = visualRenderer.material;
                mat.color = data.pickupColor;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_consumed || data == null) return;

            var player = other.GetComponentInParent<PlayerHealth>();
            if (player == null || !player.IsAlive) return;

            _consumed = true;
            ApplyTo(player);

            if (visualRenderer != null) visualRenderer.enabled = false;
            foreach (var col in GetComponents<Collider>()) col.enabled = false;

            Destroy(gameObject, data.durationSeconds + 0.1f);
        }

        private void ApplyTo(PlayerHealth player)
        {
            var physics = player.GetComponent<PlayerPhysics>();
            var controller = player.GetComponent<PlayerController>();

            switch (data.type)
            {
                case PowerUpType.Heavy:
                    if (physics != null)
                    {
                        physics.SetMassMultiplier(data.massMultiplier);
                        physics.SetKnockbackMultiplier(data.knockbackMultiplier);
                    }
                    StartCoroutine(ExpireHeavy(physics));
                    break;

                case PowerUpType.Speed:
                    if (controller != null) controller.SetSpeedMultiplier(data.speedMultiplier);
                    StartCoroutine(ExpireSpeed(controller));
                    break;

                case PowerUpType.Shield:
                    player.SetShield(true);
                    StartCoroutine(ExpireShield(player));
                    break;

                case PowerUpType.Shockwave:
                    ApplyShockwave(player);
                    break;
            }
        }

        private IEnumerator ExpireHeavy(PlayerPhysics physics)
        {
            yield return new WaitForSeconds(data.durationSeconds);
            if (physics != null) physics.ResetMultipliers();
        }

        private IEnumerator ExpireSpeed(PlayerController controller)
        {
            yield return new WaitForSeconds(data.durationSeconds);
            if (controller != null) controller.ResetMultipliers();
        }

        private IEnumerator ExpireShield(PlayerHealth player)
        {
            yield return new WaitForSeconds(data.durationSeconds);
            if (player != null && player.HasShield) player.SetShield(false);
        }

        private void ApplyShockwave(PlayerHealth source)
        {
            Collider[] hits = Physics.OverlapSphere(source.transform.position, data.shockwaveRadius);
            foreach (var hit in hits)
            {
                if (hit.transform == source.transform) continue;
                var otherPhysics = hit.GetComponentInParent<PlayerPhysics>();
                if (otherPhysics == null) continue;

                Vector3 away = hit.transform.position - source.transform.position;
                otherPhysics.ApplyKnockback(away, data.knockbackMultiplier * 15f);
            }
        }
    }
}
