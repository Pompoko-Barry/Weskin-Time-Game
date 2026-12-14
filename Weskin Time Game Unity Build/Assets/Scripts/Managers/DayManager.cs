using System;
using TMPro;
using UnityEngine;

/// <summary>
/// Keeps track of the current day and shows it on screen ("Day 1", "Day 2", ...).
/// Call DayManager.Instance.EndDay() from the bed, and EnergyManager calls it when the player faints.
/// Other scripts listen to OnDayStarted / OnDayEnded instead of talking to each other directly.
/// If a script starts an ending while the day is ending (e.g. MissedChatEnding), no new day starts.
/// </summary>
public class DayManager : MonoBehaviour
{
    public static DayManager Instance { get; private set; }

    /// <summary>Fired with the new day's number (also fired for Day 1 at the start).</summary>
    public static event Action<int> OnDayStarted;

    /// <summary>Fired with the number of the day that just ended.</summary>
    public static event Action<int> OnDayEnded;

    [Tooltip("The TextMeshPro text that shows the day.")]
    public TMP_Text dayText;

    [Tooltip("{0} is replaced by the day number.")]
    public string dayFormat = "Day {0}";

    public int CurrentDay { get; private set; } = 1;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        UpdateText();
        OnDayStarted?.Invoke(CurrentDay);
    }

    /// <summary>Ends today, starts tomorrow, and sends the player back to their room.</summary>
    public void EndDay()
    {
        // Already in an ending: the game is over, no more days.
        if (InEnding())
            return;

        OnDayEnded?.Invoke(CurrentDay);

        // Something listening to OnDayEnded started an ending: stop here.
        if (InEnding())
            return;

        CurrentDay++;
        UpdateText();
        OnDayStarted?.Invoke(CurrentDay);

        if (GameStateManager.Instance != null)
            GameStateManager.Instance.ChangeState(GameState.Room);
    }

    /// <summary>
    /// Jumps straight to a day (used when loading a checkpoint): starts that day fresh
    /// and sends the player to their room. Does not end the current day first.
    /// </summary>
    public void JumpToDay(int day)
    {
        CurrentDay = day;
        UpdateText();
        OnDayStarted?.Invoke(CurrentDay);

        if (GameStateManager.Instance != null)
            GameStateManager.Instance.ChangeState(GameState.Room);
    }

    private bool InEnding()
    {
        var gsm = GameStateManager.Instance;
        return gsm != null && gsm.CurrentState.ToString().StartsWith("Ending");
    }

    private void UpdateText()
    {
        if (dayText != null)
            dayText.text = string.Format(dayFormat, CurrentDay);
    }
}