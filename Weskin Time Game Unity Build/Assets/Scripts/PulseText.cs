using UnityEngine;
using TMPro;

public class PulseText : MonoBehaviour
{
    public float speed = 2f;        // how fast it pulses
    public float minAlpha = 0.4f;   // dimmest point (0 = fully invisible)

    private TMP_Text text;

    private void Awake()
    {
        text = GetComponent<TMP_Text>();
    }

    private void Update()
    {
        // Sin swings between -1 and 1; this turns it into 0 to 1
        float t = (Mathf.Sin(Time.time * speed) + 1f) / 2f;

        Color c = text.color;
        c.a = Mathf.Lerp(minAlpha, 1f, t);
        text.color = c;
    }
}