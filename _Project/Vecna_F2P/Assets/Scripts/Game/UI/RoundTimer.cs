using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class RoundTimer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _timerText;
    [SerializeField] private Color _normalColor = Color.white;
    [SerializeField] private Color _suddenDeathColor = new(1f, 0.35f, 0.35f, 1f);

    private GameManager _gameManager;

    private void Awake()
    {
        ResolveDependencies();

        if (_timerText != null)
            _timerText.enabled = false;
    }

    private void Update()
    {
        if (!ResolveDependencies())
        {
            if (_timerText != null)
                _timerText.enabled = false;

            return;
        }

        if (!_gameManager.IsRoundTimerRunning && !_gameManager.IsSuddenDeathPhase)
        {
            _timerText.enabled = false;
            return;
        }

        _timerText.enabled = true;

        if (_gameManager.IsSuddenDeathPhase)
        {
            _timerText.color = _suddenDeathColor;
            _timerText.text = "00:00";
            return;
        }

        int lTotalSeconds = Mathf.Max(0, Mathf.CeilToInt(_gameManager.RemainingRoundTimeSeconds) - 1);
        int lMinutes = lTotalSeconds / 60;
        int lSeconds = lTotalSeconds % 60;

        _timerText.color = _normalColor;
        _timerText.text = $"{lMinutes:00}:{lSeconds:00}";
    }

    private bool ResolveDependencies()
    {
        if (_timerText == null)
            _timerText = GetComponent<TextMeshProUGUI>();

        if (_gameManager == null)
            _gameManager = GameManager.Instance;

        return _timerText != null && _gameManager != null;
    }
}
