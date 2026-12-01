using UnityEngine;
using UnityEngine.InputSystem;

// Spawns a particle burst and plays a sound wherever the player clicks or taps.
// RequireComponent makes Unity add an AudioSource automatically when this
// script is added, and stops anyone from removing it by accident.
[RequireComponent(typeof(AudioSource))]
public class ParticlesAtClick : MonoBehaviour
{
    //private Camera _mainCamera;

    public ParticleSystem clickParticlesPrefab;

    public float distanceFromCamera = 5f;

    public AudioClip clickSound;

    private AudioSource audioSource;

    private void Awake()
    {
       // _mainCamera = Camera.main;

        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f; // 2D sound: same volume no matter where this object is

        // Warnings in the Console point straight at a missing setup step.
        if (clickSound == null)
            Debug.LogWarning("ParticlesAtClick: no Click Sound assigned in the Inspector.", this);
        if (FindAnyObjectByType<AudioListener>() == null)
            Debug.LogWarning("ParticlesAtClick: no Audio Listener in the scene (add one to the Main Camera).", this);
    }

    void Update()
    {
        // This Pointer variable will handle both mouse clicks and screen taps (for mobile)
        var pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasPressedThisFrame)
            return;

        // Play the sound first, so a problem with the particles can't block it.
        if (clickSound != null)
            audioSource.PlayOneShot(clickSound);

        if (clickParticlesPrefab == null)
            return;

        // Screen position + a distance in front of the camera = a point in the visible world
        Vector3 screenPos = pointer.position.ReadValue();
        screenPos.z = distanceFromCamera;
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(screenPos);

        // A new copy of the prefab for every click
        ParticleSystem burst = Instantiate(clickParticlesPrefab, worldPos, Quaternion.identity);
        burst.Play();

        // Remove the copy once its particles have finished, so they don't pile up
        var main = burst.main;
        Destroy(burst.gameObject, main.duration + main.startLifetime.constantMax);
    }
}