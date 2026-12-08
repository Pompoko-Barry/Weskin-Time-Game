using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Fades the screen to black, runs something while it's black, then fades back.
/// Used by the bed: fade out → next day starts → fade in.
/// Call: ScreenFader.Instance.FadeAndRun(() => { ...what happens while black... });
/// </summary>
public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance { get; private set; }

    [Tooltip("CanvasGroup on a full-screen black Image, on a canvas with a high Sort Order. " +
             "You can reuse the same overlay as EnergyManager's Fade Overlay.")]
    public CanvasGroup overlay;

    public float fadeOutTime = 0.8f;
    public float holdTime = 0.6f;
    public float fadeInTime = 0.8f;

    [Tooltip("Optional sound played once the screen is fully black (goes through UIAudio).")]
    public AudioClip blackSound;

    public bool IsFading { get; private set; }

    private void Awake()
    {
        Instance = this;

        if (overlay != null)
        {
            overlay.alpha = 0f;
            overlay.blocksRaycasts = false;
            overlay.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// Turns the overlay on (and its canvas, if that was left off in the editor), or off again.
    /// Lets you keep the black overlay switched off while editing other UI.
    /// </summary>
    public static void ShowOverlay(CanvasGroup group, bool show)
    {
        if (group == null)
            return;

        if (show)
        {
            // Turn on the overlay and every parent above it (e.g. Faint Canvas)
            Transform t = group.transform;
            while (t != null)
            {
                t.gameObject.SetActive(true);
                t = t.parent;
            }
        }
        else
        {
            group.gameObject.SetActive(false);
        }
    }

    /// <summary>Fade out, run 'whileBlack', wait, fade back in. Ignored if already fading.</summary>
    public void FadeAndRun(Action whileBlack)
    {
        if (IsFading)
            return;

        if (overlay == null)
        {
            whileBlack?.Invoke(); // no overlay assigned: just do it without a fade
            return;
        }

        StartCoroutine(Run(whileBlack));
    }

    private IEnumerator Run(Action whileBlack)
    {
        IsFading = true;
        overlay.alpha = 0f;
        ShowOverlay(overlay, true);
        overlay.blocksRaycasts = true; // no clicks while fading

        yield return Fade(1f, fadeOutTime);

        if (blackSound != null && UIAudio.Instance != null)
            UIAudio.Instance.Play(blackSound);

        whileBlack?.Invoke();

        yield return new WaitForSeconds(holdTime);
        yield return Fade(0f, fadeInTime);

        overlay.blocksRaycasts = false;
        ShowOverlay(overlay, false);
        IsFading = false;
    }

    private IEnumerator Fade(float target, float duration)
    {
        float start = overlay.alpha;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            overlay.alpha = Mathf.Lerp(start, target, t / duration);
            yield return null;
        }

        overlay.alpha = target;
    }
}