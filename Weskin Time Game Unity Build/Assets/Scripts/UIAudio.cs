using UnityEngine;

public class UIAudio : MonoBehaviour
{
    public static UIAudio Instance { get; private set; }
    private AudioSource source;

    private void Awake()
    {
        Instance = this;
        source = GetComponent<AudioSource>();
    }

    public void Play(AudioClip clip)
    {
        source.PlayOneShot(clip);
    }
}