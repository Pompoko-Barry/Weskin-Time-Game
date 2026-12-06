using UnityEngine;
using TMPro;

public class WorkingManager : MonoBehaviour
{
    public static WorkingManager Instance { get; private set; }

    public TMP_Text counterText;

    private int correctCount;
    private int wrongCount;

    private void Awake()
    {
        Instance = this;
    }

    public void AddCorrect()
    {
       correctCount ++;
       UpdateText();
    }

    public void AddWrong()
    {
        wrongCount ++;
        UpdateText();
        Debug.Log("AddWrong called");
    }

    private void UpdateText()
    {
       counterText.text = "Correctly sorted: " + correctCount + "   Wrongly sorted: " + wrongCount;
    }
}