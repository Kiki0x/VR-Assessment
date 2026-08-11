using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI remainingText;

    private void OnEnable()
    {
        GameEventManager.OnTimerUpdated += UpdateTimerUI;
        GameEventManager.OnObjectsRemainingChanged += UpdateRemainingUI;
    }

    private void OnDisable()
    {
        GameEventManager.OnTimerUpdated -= UpdateTimerUI;
        GameEventManager.OnObjectsRemainingChanged -= UpdateRemainingUI;
    }

    private void UpdateTimerUI(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60F);
        int seconds = Mathf.FloorToInt(time - minutes * 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    private void UpdateRemainingUI(int count)
    {
        remainingText.text = $"Objects Remaining: {count}";
    }
}