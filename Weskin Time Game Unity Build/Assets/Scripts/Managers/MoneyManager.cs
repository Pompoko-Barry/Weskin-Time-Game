using TMPro;
using UnityEngine;

/// <summary>
/// The player's savings, shown as TMP text (e.g. top right: "$120").
/// Other scripts call MoneyManager.Instance.Add(amount) and TrySpend(amount).
/// </summary>
public class MoneyManager : MonoBehaviour
{
    public static MoneyManager Instance { get; private set; }

    [Tooltip("The TMP text that shows the player's savings.")]
    public TMP_Text moneyText;

    [Tooltip("Money the player starts the game with.")]
    public float startingMoney = 0f;

    [Tooltip("{0} is replaced by the amount. {0:0.00} shows cents, e.g. $7.50")]
    public string moneyFormat = "${0:0.00}";

    public float Money { get; private set; }

    private void Awake()
    {
        Instance = this;
        Money = startingMoney;
    }

    private void Start()
    {
        UpdateText();
    }

    /// <summary>Adds money (use a negative number to take some away).</summary>
    public void Add(float amount)
    {
        Money += amount;
        UpdateText();
    }

    /// <summary>Sets the savings to an exact amount (used when loading a checkpoint).</summary>
    public void SetMoney(float amount)
    {
        Money = amount;
        UpdateText();
    }

    /// <summary>Spends money if the player has enough. Returns false (and spends nothing) if not.
    /// Use this for paying bills later.</summary>
    public bool TrySpend(float amount)
    {
        if (Money < amount)
            return false;

        Money -= amount;
        UpdateText();
        return true;
    }

    private void UpdateText()
    {
        if (moneyText != null)
            moneyText.text = string.Format(moneyFormat, Money);
    }
}