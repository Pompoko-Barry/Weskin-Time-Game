using UnityEngine;
using TMPro;

/// <summary>
/// Runs the sorting shift and pays the player.
/// - Entering Work: fresh shift (counts reset, belt cleared, spawner restarts slowly).
/// - End Shift button → EndShift(): stops the shift, pays, shows the pay panel.
/// - Clicking the pay panel → ClosePayPanel(): hides it and goes back to the room.
/// - Leaving Work any other way (e.g. fainting): the shift is still paid, without the panel.
/// </summary>
public class WorkingManager : MonoBehaviour
{
    public static WorkingManager Instance { get; private set; }

    [Header("Shift")]
    public TMP_Text counterText;

    [Tooltip("The ItemSpawner on the belt.")]
    public ItemSpawner spawner;

    [Header("Pay")]
    [Tooltip("Money earned for each correctly sorted item.")]
    public int payPerCorrect = 5;

    [Tooltip("Money docked for each wrongly sorted item.")]
    public int penaltyPerWrong = 3;

    [Tooltip("If unticked, a bad shift pays $0 instead of taking money away.")]
    public bool allowNegativePay = false;

    [Header("Pay panel")]
    [Tooltip("The panel shown after End Shift.")]
    public GameObject payPanel;

    [Tooltip("The TMP text on the pay panel.")]
    public TMP_Text payText;

    private int correctCount;
    private int wrongCount;

    /// <summary>True while items are spawning and the player is working.</summary>
    public bool IsShiftRunning { get; private set; }

    public int CorrectCount => correctCount;
    public int WrongCount => wrongCount;

    private void Awake()
    {
        Instance = this;

        if (payPanel != null)
            payPanel.SetActive(false);
    }

    private void OnEnable()
    {
        GameStateManager.OnGameStateChanged += HandleState;
    }

    private void OnDisable()
    {
        GameStateManager.OnGameStateChanged -= HandleState;
    }

    private void HandleState(GameState state)
    {
        if (state == GameState.Work)
        {
            StartShift();
        }
        else
        {
            // Left work without pressing End Shift (e.g. fainted): still pay, no panel.
            if (IsShiftRunning)
                PayShift();

            StopSpawning();
            if (payPanel != null)
                payPanel.SetActive(false);
        }
    }

    // ───────────── shift ─────────────

    public void StartShift()
    {
        correctCount = 0;
        wrongCount = 0;
        UpdateText();

        ClearItems();

        if (payPanel != null)
            payPanel.SetActive(false);

        if (spawner != null)
            spawner.StartShift();

        IsShiftRunning = true;
    }

    /// <summary>Hook this to the End Shift button.</summary>
    public void EndShift()
    {
        if (!IsShiftRunning)
            return;

        int earned = PayShift();
        StopSpawning();
        ShowPayPanel(earned);
    }

    /// <summary>Hook this to the pay panel's button (clicking the panel).</summary>
    public void ClosePayPanel()
    {
        if (payPanel != null)
            payPanel.SetActive(false);

        GameStateManager.Instance.ChangeState(GameState.Room);
    }

    private void StopSpawning()
    {
        if (spawner != null)
            spawner.StopShift();

        ClearItems();
    }

    // ───────────── sorting ─────────────

    public void AddCorrect()
    {
        if (!IsShiftRunning) return;
        correctCount++;
        UpdateText();
    }

    public void AddWrong()
    {
        if (!IsShiftRunning) return;
        wrongCount++;
        UpdateText();
    }

    private void UpdateText()
    {
        if (counterText != null)
            counterText.text = "Correctly sorted: " + correctCount + "   Wrongly sorted: " + wrongCount;
    }

    // ───────────── pay ─────────────

    private int CalculatePay()
    {
        int earned = correctCount * payPerCorrect - wrongCount * penaltyPerWrong;
        if (!allowNegativePay)
            earned = Mathf.Max(0, earned);
        return earned;
    }

    /// <summary>Ends the shift and adds this shift's pay to the player's savings.</summary>
    private int PayShift()
    {
        IsShiftRunning = false;

        int earned = CalculatePay();
        if (MoneyManager.Instance != null)
            MoneyManager.Instance.Add(earned);

        return earned;
    }

    private void ShowPayPanel(int earned)
    {
        if (payPanel == null)
            return;

        int correctPay = correctCount * payPerCorrect;
        int wrongDock = wrongCount * penaltyPerWrong;

        if (payText != null)
        {
            payText.text =
                "Shift complete\n\n" +
                "Sorted correctly: " + correctCount + " x $" + payPerCorrect + " = $" + correctPay + "\n" +
                "Mis-sorted: " + wrongCount + " x $" + penaltyPerWrong + " = -$" + wrongDock + "\n\n" +
                "Earned this shift: $" + earned + "\n\n" +
                "(click to continue)";
        }

        payPanel.SetActive(true);
    }

    // Removes every item still on the belt or in the player's hand
    private void ClearItems()
    {
        foreach (SortableItem item in FindObjectsByType<SortableItem>(FindObjectsSortMode.None))
            Destroy(item.gameObject);
    }
}