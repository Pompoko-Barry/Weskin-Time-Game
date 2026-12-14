using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

/// <summary>
/// Bills the player must pay before the end of their due day.
/// - Pay from the laptop: hook the Pay Bill button to PayNextBill(). Pays the earliest unpaid bill.
/// - Paying costs money and some energy (emotional damage).
/// - If a bill is still unpaid when its due day ends → Homeless ending.
/// </summary>
public class BillManager : MonoBehaviour
{
    [System.Serializable]
    public class Bill
    {
        public string name = "Rent";
        public int dueDay = 3;
        public int amount = 50;
        [HideInInspector] public bool paid;
    }

    public static BillManager Instance { get; private set; }

    [Header("Bills")]
    public List<Bill> bills = new List<Bill>
    {
        new Bill { name = "Rent", dueDay = 3, amount = 50 },
        new Bill { name = "Rent", dueDay = 7, amount = 100 }
    };

    [Tooltip("Energy lost when paying a bill.")]
    public float payEnergyCost = 10f;

    [Tooltip("Ending played when a bill is unpaid at the end of its due day.")]
    public GameState failEnding = GameState.Ending_Homeless;

    [Header("Laptop UI")]
    [Tooltip("TMP text on the laptop panel that shows the next bill.")]
    public TMP_Text laptopBillText;

    [Tooltip("TMP text on the laptop panel for messages like 'Not enough money'. Optional.")]
    public TMP_Text laptopMessageText;

    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        DayManager.OnDayEnded += HandleDayEnded;
        DayManager.OnDayStarted += HandleDayStarted;
        GameStateManager.OnGameStateChanged += HandleState;
    }

    private void OnDisable()
    {
        DayManager.OnDayEnded -= HandleDayEnded;
        DayManager.OnDayStarted -= HandleDayStarted;
        GameStateManager.OnGameStateChanged -= HandleState;
    }

    // ───────────── questions other scripts can ask ─────────────

    /// <summary>The earliest bill not yet paid, or null if all are paid.</summary>
    public Bill NextUnpaidBill()
    {
        return bills.Where(b => !b.paid).OrderBy(b => b.dueDay).FirstOrDefault();
    }

    /// <summary>True if some unpaid bill was due on or before this day.</summary>
    public bool HasOverdueBill(int day)
    {
        return bills.Any(b => !b.paid && b.dueDay <= day);
    }

    /// <summary>Which bills are paid, in list order. Used by CheckpointManager.</summary>
    public bool[] GetPaidFlags()
    {
        return bills.Select(b => b.paid).ToArray();
    }

    /// <summary>Restores which bills are paid. Used by CheckpointManager.</summary>
    public void SetPaidFlags(bool[] flags)
    {
        for (int i = 0; i < bills.Count && i < flags.Length; i++)
            bills[i].paid = flags[i];

        UpdateLaptopText();
    }

    // ───────────── paying ─────────────

    /// <summary>Hook this to the Pay Bill button on the laptop panel.</summary>
    public void PayNextBill()
    {
        var bill = NextUnpaidBill();
        if (bill == null)
        {
            ShowMessage("No bills left to pay.");
            return;
        }

        var energy = EnergyManager.Instance;
        if (energy != null && energy.IsFainting)
            return;

        var money = MoneyManager.Instance;
        if (money == null || !money.TrySpend(bill.amount))
        {
            ShowMessage("Not enough money. You need $" + bill.amount + ".");
            return;
        }

        bill.paid = true;
        ShowMessage(bill.name + " paid. -$" + bill.amount);
        UpdateLaptopText();

        if (energy != null)
            energy.Spend(payEnergyCost);
    }

    // ───────────── days ─────────────

    private void HandleDayEnded(int endedDay)
    {
        if (HasOverdueBill(endedDay))
        {
            Debug.Log($"BillManager: a bill due by day {endedDay} was not paid. Starting {failEnding}.");
            GameStateManager.Instance.ChangeState(failEnding);
        }
    }

    private void HandleDayStarted(int day)
    {
        ShowMessage("");
        UpdateLaptopText();
    }

    private void HandleState(GameState state)
    {
        if (state == GameState.Laptop)
        {
            ShowMessage("");
            UpdateLaptopText();
        }
    }

    // ───────────── text ─────────────

    private void UpdateLaptopText()
    {
        if (laptopBillText == null)
            return;

        var bill = NextUnpaidBill();
        if (bill == null)
        {
            laptopBillText.text = "All bills paid.";
            return;
        }

        int today = DayManager.Instance != null ? DayManager.Instance.CurrentDay : 1;
        int daysLeft = bill.dueDay - today;
        string when = daysLeft <= 0 ? "due TODAY" : "due Day " + bill.dueDay + " (" + daysLeft + " days left)";

        laptopBillText.text = "Next bill: " + bill.name + " - $" + bill.amount + ", " + when;
    }

    private void ShowMessage(string message)
    {
        if (laptopMessageText != null)
            laptopMessageText.text = message;
    }
}