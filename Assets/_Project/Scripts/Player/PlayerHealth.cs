using System;
using UnityEngine;

namespace KnockdownArena.Player
{
    /// <summary>
    /// Tracks lives and alive state. Raises an event on knockout so the match
    /// manager and UI can react.
    /// </summary>
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] private int startingLives = 1;

        public event Action<PlayerHealth> OnKnockedOut;

        public int Lives { get; private set; }
        public bool IsAlive => Lives > 0;
        public bool HasShield { get; private set; }

        private void Awake()
        {
            Lives = startingLives;
        }

        public void SetShield(bool active)
        {
            HasShield = active;
        }

        public void TakeKnockout()
        {
            if (!IsAlive) return;

            if (HasShield)
            {
                HasShield = false;
                return;
            }

            Lives--;
            if (Lives <= 0)
            {
                OnKnockedOut?.Invoke(this);
                gameObject.SetActive(false);
            }
        }
    }
}
