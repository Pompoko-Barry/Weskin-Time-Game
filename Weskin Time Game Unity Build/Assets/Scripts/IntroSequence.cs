using UnityEngine;
using UnityEngine.InputSystem;

public class IntroSequence : MonoBehaviour
{
    public GameObject[] paragraphs;   // drag the TMP objects in, in order
    private int shownCount;

    private void OnEnable()
    {
        // Hide every paragraph
        foreach (GameObject p in paragraphs)
        {
            p.SetActive(false);
        }

        // Show the first one
        if (paragraphs.Length > 0)
        {
            paragraphs[0].SetActive(true);
        }
        shownCount = 1;
    }

    private void Update()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
        {
            return;
        }

        if (shownCount < paragraphs.Length)
        {
            // Reveal the next paragraph (earlier ones stay visible)
            paragraphs[shownCount].SetActive(true);
            shownCount++;
        }
        else
        {
            // All paragraphs shown, so start the game
            GameStateManager.Instance.ChangeState(GameState.Room);
        }
    }
}