using SimpleTwineDialogue;
using UnityEngine;

/// <summary>
/// If the player never opens Wesker's chat on a given day, that day ending starts an ending.
/// Default: skipping the Day 7 chat gives the MeOnly ending.
/// Put this on any always-active object (e.g. next to DayManager) and drag in ChatView.
/// </summary>
public class MissedChatEnding : MonoBehaviour
{
    [Tooltip("The ChatView object (the one under WholeSystemStuff).")]
    public ChatView chatView;

    [Tooltip("The day whose chat must be opened.")]
    public int day = 7;

    [Tooltip("The ending to play if that day's chat was never opened.")]
    public GameState ending = GameState.Ending_MeOnly;

    private void OnEnable()
    {
        DayManager.OnDayEnded += HandleDayEnded;
    }

    private void OnDisable()
    {
        DayManager.OnDayEnded -= HandleDayEnded;
    }

    private void HandleDayEnded(int endedDay)
    {
        if (endedDay != day)
            return;

        if (chatView == null)
        {
            Debug.LogWarning("MissedChatEnding: the Chat View slot is empty.", this);
            return;
        }

        // The player opened the chat that day: the story continues as normal.
        if (chatView.TodaysChatStarted)
            return;

        // An unpaid bill takes priority: BillManager plays the Homeless ending instead.
        if (BillManager.Instance != null && BillManager.Instance.HasOverdueBill(endedDay))
            return;

        Debug.Log($"MissedChatEnding: day {day} chat was never opened, starting {ending}.");
        GameStateManager.Instance.ChangeState(ending);
    }
}