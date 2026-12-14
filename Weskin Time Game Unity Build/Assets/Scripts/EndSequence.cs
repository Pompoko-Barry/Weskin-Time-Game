using UnityEngine;
using UnityEngine.InputSystem;


public class EndSequence : MonoBehaviour
{
    public GameObject[] paragraphs;   // drag the TMP objects in, in order
    private int shownCount;

    public GameObject returnButton;

    private void OnEnable()
    {
        // Hide every paragraph
        foreach (GameObject p in paragraphs)
        {
            p.SetActive(false);
        }

        if (returnButton != null)
        {
            returnButton.SetActive(false);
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

              // That was the last one, so show the return button
         if (shownCount >= paragraphs.Length && returnButton != null)
                {
                     returnButton.SetActive(true);
                 }
        }
    }
}