using UnityEngine;
using UnityEngine.InputSystem;

namespace KnockdownArena.Player
{
    /// <summary>
    /// Abstraction over input sources. Human players use PlayerInput (new Input System);
    /// AI bots plug their own logic via AIBotController writing to this interface.
    /// </summary>
    public interface IInputProvider
    {
        Vector2 MoveInput { get; }
        bool DashPressed { get; }
    }

    public class PlayerInputProvider : MonoBehaviour, IInputProvider
    {
        [SerializeField] private PlayerInput playerInput;

        private InputAction _moveAction;
        private InputAction _dashAction;
        private Vector2 _moveInput;
        private bool _dashPressed;

        public Vector2 MoveInput => _moveInput;
        public bool DashPressed => _dashPressed;

        private void Awake()
        {
            if (playerInput == null)
            {
                playerInput = GetComponent<PlayerInput>();
            }

            _moveAction = playerInput.actions["Move"];
            _dashAction = playerInput.actions["Dash"];
        }

        private void OnEnable()
        {
            _dashAction.performed += OnDashPerformed;
        }

        private void OnDisable()
        {
            _dashAction.performed -= OnDashPerformed;
        }

        private void Update()
        {
            _moveInput = _moveAction.ReadValue<Vector2>();
        }

        private void LateUpdate()
        {
            // Reset dash press after consumers have had a chance to read it this frame.
            _dashPressed = false;
        }

        private void OnDashPerformed(InputAction.CallbackContext _)
        {
            _dashPressed = true;
        }
    }
}
