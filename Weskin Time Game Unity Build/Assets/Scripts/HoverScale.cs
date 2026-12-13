using UnityEngine;
using UnityEngine.EventSystems;

public class HoverScale : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
{
    // Game objects nneed to have Collider2D
    // Need to add physics 2D raycaster on the camera
    // Also needs to have an EventSystem

    public float hoverMultiplier = 1.1f; // 1.1 = gets 10% bigger

    public Vector3 originalScale;


    private void Awake()
    {
        originalScale = transform.localScale; // To remember the original or starting size

    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.localScale = originalScale * hoverMultiplier;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.localScale = originalScale;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        transform.localScale = originalScale;
    }
}
