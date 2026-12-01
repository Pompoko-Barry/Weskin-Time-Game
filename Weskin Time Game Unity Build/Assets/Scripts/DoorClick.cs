using UnityEngine;
using UnityEngine.InputSystem;

public class DoorClick : MonoBehaviour
{
    public AudioClip doorSound;

    public AudioSource audioSource;
    private Collider2D myCollider;

    private void Awake()
    {
       // audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f; // 2D sound: same volume no matter where this object is

        // Warnings in the Console point straight at a missing setup step.
        if (doorSound == null)
            Debug.LogWarning("DoorClick: no Click Sound assigned in the Inspector.", this);
        if (FindAnyObjectByType<AudioListener>() == null)
            Debug.LogWarning("DoorClick: no Audio Listener in the scene.", this);

        myCollider = GetComponent<Collider2D>();
    
    }

  

    private void Update()
    {
        // If CurrentState is NOT Room, return
        if (GameStateManager.Instance.CurrentState != GameState.Room) return;



        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mouseWorld = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

            if (Physics2D.OverlapPoint(mouseWorld) == myCollider)
            {
                audioSource.PlayOneShot(doorSound);
                GameStateManager.Instance.ChangeState(GameState.Work);
            }
        }
        
    }
}