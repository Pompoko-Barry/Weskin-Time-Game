using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// A clickable object in the room. Either switches to Target State (door → Work, laptop → Laptop)
/// or, with Ends Day ticked, ends the day (bed): next day starts, energy refills, chat resets.
/// </summary>
public class DoorClick : MonoBehaviour
{
    public GameState targetState = GameState.Work;   // set per object in the Inspector

    [Tooltip("Tick this on the bed: clicking ends the day instead of changing state.")]
    public bool endsDay = false;

    public AudioClip doorSound;
    public AudioSource audioSource;

    private Collider2D myCollider;

    private void Awake()
    {
        myCollider = GetComponent<Collider2D>();

        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0f;
        }

        if (doorSound == null)
            Debug.LogWarning(name + ": no sound assigned in the Inspector.", this);
    }

    private void Update()
    {
        // Only clickable while in the room
        if (GameStateManager.Instance.CurrentState != GameState.Room) return;

        // No clicking room objects while the screen is fading
        if (ScreenFader.Instance != null && ScreenFader.Instance.IsFading) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mouseWorld = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

            if (Physics2D.OverlapPoint(mouseWorld) == myCollider)
            {
                if (audioSource != null && doorSound != null)
                    audioSource.PlayOneShot(doorSound);

                if (endsDay)
                {
                    Debug.Log("Fading: " + ScreenFader.Instance.overlay.name, ScreenFader.Instance.overlay);
                    // Fade to black, start the next day while black, fade back in.
                    if (ScreenFader.Instance != null)
                        ScreenFader.Instance.FadeAndRun(() => DayManager.Instance.EndDay());
                    else
                        DayManager.Instance.EndDay();
                }
                else
                    GameStateManager.Instance.ChangeState(targetState);
            }
        }
    }
}