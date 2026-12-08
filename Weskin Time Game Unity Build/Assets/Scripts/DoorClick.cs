using UnityEngine;
using UnityEngine.InputSystem;

public class DoorClick : MonoBehaviour
{
    public GameState targetState = GameState.Work;   // set per object in the Inspector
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

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mouseWorld = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

            if (Physics2D.OverlapPoint(mouseWorld) == myCollider)
            {
                if (audioSource != null && doorSound != null)
                    audioSource.PlayOneShot(doorSound);

                GameStateManager.Instance.ChangeState(targetState);
            }
        }
    }
}