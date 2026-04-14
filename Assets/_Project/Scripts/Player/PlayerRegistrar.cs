using UnityEngine;

namespace KnockdownArena.Player
{
    /// <summary>
    /// Auto-registers PlayerHealth with the PlayerRegistry so bots can find opponents.
    /// Attach to the same GameObject as PlayerHealth.
    /// </summary>
    [RequireComponent(typeof(PlayerHealth))]
    public class PlayerRegistrar : MonoBehaviour
    {
        private PlayerHealth _health;

        private void Awake() => _health = GetComponent<PlayerHealth>();
        private void OnEnable() => PlayerRegistry.Register(_health);
        private void OnDisable() => PlayerRegistry.Unregister(_health);
    }
}
