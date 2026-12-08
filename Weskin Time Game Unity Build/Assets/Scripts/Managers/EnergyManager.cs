using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The player's energy. Drains every second at work and per chat reply (ChatView calls Spend).
/// At 0 the screen flickers to black, a thump plays, and the next day starts.
/// Refills at the start of every day.
/// </summary>
public class EnergyManager : MonoBehaviour
{
    public static EnergyManager Instance { get; private set; }

    [Header("Energy")]
    public float maxEnergy = 100f;

    [Tooltip("Energy lost per second while in the Work state.")]
    public float drainPerSecondAtWork = 1f;

    [Header("UI")]
    [Tooltip("A UI Image with Image Type = Filled (Horizontal). Its fill shows the energy left.")]
    public Image energyFill;

    [Header("Fainting")]
    [Tooltip("CanvasGroup on a full-screen black Image, on a canvas with the highest Sort Order.")]
    public CanvasGroup fadeOverlay;

    [Tooltip("Played once the screen is fully black (goes through UIAudio).")]
    public AudioClip thumpSound;

    [Tooltip("How many times the screen dims and recovers before going black.")]
    public int flickers = 2;

    [Tooltip("Seconds for each fade step.")]
    public float fadeStepTime = 0.6f;

    [Tooltip("Seconds the screen stays black after the thump.")]
    public float blackHoldTime = 1.5f;

    public float CurrentEnergy { get; private set; }
    public bool IsFainting { get; private set; }

    private void Awake()
    {
        Instance = this;
        CurrentEnergy = maxEnergy;

        if (fadeOverlay != null)
        {
            fadeOverlay.alpha = 0f;
            fadeOverlay.blocksRaycasts = false;
            fadeOverlay.gameObject.SetActive(false);
        }
    }

    private void OnEnable()
    {
        DayManager.OnDayStarted += Refill;
    }

    private void OnDisable()
    {
        DayManager.OnDayStarted -= Refill;
    }

    private void Start()
    {
        UpdateBar();
    }

    private void Update()
    {
        // Drain only while actually working (not while the pay panel is showing).
        var gsm = GameStateManager.Instance;
        var work = WorkingManager.Instance;
        if (gsm != null && gsm.CurrentState == GameState.Work &&
            work != null && work.IsShiftRunning)
            Spend(drainPerSecondAtWork * Time.deltaTime);
    }

    /// <summary>Removes energy. Starts the faint if it reaches 0.</summary>
    public void Spend(float amount)
    {
        if (IsFainting || amount <= 0f)
            return;

        CurrentEnergy = Mathf.Max(0f, CurrentEnergy - amount);
        UpdateBar();

        if (CurrentEnergy <= 0f)
            StartCoroutine(Faint());
    }

    private void Refill(int day)
    {
        CurrentEnergy = maxEnergy;
        UpdateBar();
    }

    private void UpdateBar()
    {
        if (energyFill != null)
            energyFill.fillAmount = CurrentEnergy / maxEnergy;
    }

    private IEnumerator Faint()
    {
        IsFainting = true;

        if (fadeOverlay != null)
        {
            fadeOverlay.alpha = 0f;
            ScreenFader.ShowOverlay(fadeOverlay, true);
            fadeOverlay.blocksRaycasts = true; // no more button clicks while fainting

            // Flicker: dim, recover a bit, dim again... then black.
            for (int i = 0; i < flickers; i++)
            {
                yield return Fade(0.85f);
                yield return Fade(0.3f);
            }
            yield return Fade(1f);
        }

        if (thumpSound != null && UIAudio.Instance != null)
            UIAudio.Instance.Play(thumpSound);

        yield return new WaitForSeconds(blackHoldTime);

        // Ends the day: refills energy (OnDayStarted), ends the chat, goes back to the room.
        if (DayManager.Instance != null)
            DayManager.Instance.EndDay();

        if (fadeOverlay != null)
        {
            yield return Fade(0f);
            fadeOverlay.blocksRaycasts = false;
            ScreenFader.ShowOverlay(fadeOverlay, false);
        }

        IsFainting = false;
    }

    private IEnumerator Fade(float target)
    {
        float start = fadeOverlay.alpha;
        float t = 0f;

        while (t < fadeStepTime)
        {
            t += Time.deltaTime;
            fadeOverlay.alpha = Mathf.Lerp(start, target, t / fadeStepTime);
            yield return null;
        }

        fadeOverlay.alpha = target;
    }
}