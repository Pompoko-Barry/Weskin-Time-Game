using System.Collections.Generic;
using SimpleTwineDialogue;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Remembers the player's progress at the start of Checkpoint Day (default: Day 4),
/// so an ending can send them back there instead of restarting the whole game.
///
/// Saved: money, Twine numbers ($trust, $pet, $child...), which bills are paid.
/// Kept anyway: the player's name.
/// Reset by starting the day fresh: energy, today's chat, work shift.
///
/// Hook an ending's "Return" button to ReturnToCheckpoint(),
/// or a "Restart" button to RestartGame().
/// </summary>
public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance { get; private set; }

    [Tooltip("The ChatView object (holds $trust and the other Twine numbers).")]
    public ChatView chatView;

    [Tooltip("Progress is saved at the START of this day. Everything before it is kept; " +
             "this day and later are played again.")]
    public int checkpointDay = 4;

    private bool hasCheckpoint;
    private float savedMoney;
    private Dictionary<string, int> savedNumbers;
    private bool[] savedBillsPaid;

    public bool HasCheckpoint => hasCheckpoint;

    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        DayManager.OnDayStarted += HandleDayStarted;
    }

    private void OnDisable()
    {
        DayManager.OnDayStarted -= HandleDayStarted;
    }

    private void HandleDayStarted(int day)
    {
        if (day == checkpointDay)
            Save();
    }

    private void Save()
    {
        if (MoneyManager.Instance != null)
            savedMoney = MoneyManager.Instance.Money;

        if (chatView != null)
            savedNumbers = chatView.GetAllNumbers();

        if (BillManager.Instance != null)
            savedBillsPaid = BillManager.Instance.GetPaidFlags();

        hasCheckpoint = true;
        Debug.Log($"CheckpointManager: progress saved at the start of day {checkpointDay}.");
    }

    /// <summary>Hook this to an ending's Return button. Goes back to the start of Checkpoint Day.</summary>
    public void ReturnToCheckpoint()
    {
        if (!hasCheckpoint)
        {
            // The game ended before the checkpoint day (e.g. Homeless on day 3): start over.
            Debug.Log("CheckpointManager: no checkpoint yet, restarting the game.");
            RestartGame();
            return;
        }

        if (MoneyManager.Instance != null)
            MoneyManager.Instance.SetMoney(savedMoney);

        if (chatView != null && savedNumbers != null)
            chatView.SetAllNumbers(savedNumbers);

        if (BillManager.Instance != null && savedBillsPaid != null)
            BillManager.Instance.SetPaidFlags(savedBillsPaid);

        // Starts the day fresh: energy refills, the day's chat is picked from the restored trust,
        // and the player is sent to their room.
        DayManager.Instance.JumpToDay(checkpointDay);
    }

    /// <summary>Reloads the whole scene: back to the intro, Day 1, nothing kept.</summary>
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}