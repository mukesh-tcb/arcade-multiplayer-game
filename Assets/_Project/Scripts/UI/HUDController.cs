using KnockdownArena.Core;
using KnockdownArena.Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KnockdownArena.UI
{
    /// <summary>
    /// Displays match timer, alive count, and end screen.
    /// Hook up the UI text and panels in the inspector.
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        [SerializeField] private MatchManager matchManager;

        [Header("Text")]
        [SerializeField] private TMP_Text timerText;
        [SerializeField] private TMP_Text aliveCountText;
        [SerializeField] private TMP_Text countdownText;

        [Header("Panels")]
        [SerializeField] private GameObject countdownPanel;
        [SerializeField] private GameObject hudPanel;
        [SerializeField] private GameObject endPanel;
        [SerializeField] private TMP_Text endResultText;
        [SerializeField] private Button restartButton;

        private void OnEnable()
        {
            if (matchManager != null)
            {
                matchManager.OnStateChanged += HandleStateChanged;
                matchManager.OnMatchEnded += HandleMatchEnded;
            }
            if (restartButton != null) restartButton.onClick.AddListener(ReloadScene);
        }

        private void OnDisable()
        {
            if (matchManager != null)
            {
                matchManager.OnStateChanged -= HandleStateChanged;
                matchManager.OnMatchEnded -= HandleMatchEnded;
            }
            if (restartButton != null) restartButton.onClick.RemoveListener(ReloadScene);
        }

        private void Update()
        {
            if (matchManager == null) return;

            switch (matchManager.State)
            {
                case MatchState.Countdown:
                    int cd = Mathf.CeilToInt(matchManager.CountdownRemaining);
                    if (countdownText != null) countdownText.text = cd > 0 ? cd.ToString() : "GO!";
                    break;

                case MatchState.Playing:
                    if (timerText != null)
                    {
                        int secs = Mathf.CeilToInt(matchManager.MatchTimeRemaining);
                        timerText.text = $"{secs:00}s";
                    }
                    if (aliveCountText != null)
                    {
                        aliveCountText.text = $"{CountAlive()} alive";
                    }
                    break;
            }
        }

        private int CountAlive()
        {
            int n = 0;
            foreach (var p in PlayerRegistry.GetAll())
            {
                if (p != null && p.IsAlive) n++;
            }
            return n;
        }

        private void HandleStateChanged(MatchState state)
        {
            if (countdownPanel != null) countdownPanel.SetActive(state == MatchState.Countdown);
            if (hudPanel != null) hudPanel.SetActive(state == MatchState.Playing);
            if (endPanel != null) endPanel.SetActive(state == MatchState.Ended);
        }

        private void HandleMatchEnded(PlayerHealth winner)
        {
            if (endResultText == null) return;
            endResultText.text = winner == null
                ? "DRAW"
                : (winner.CompareTag("Player") ? "YOU WIN!" : "DEFEAT");
        }

        private void ReloadScene()
        {
            var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            UnityEngine.SceneManagement.SceneManager.LoadScene(scene.buildIndex);
        }
    }
}
