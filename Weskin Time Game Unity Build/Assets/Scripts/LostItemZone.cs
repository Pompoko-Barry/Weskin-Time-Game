using UnityEngine;

/// <summary>
/// An invisible area at the end of the belt. Any work item that touches it counts as a
/// missed item (docked from pay via WorkingManager) and is removed.
/// Put this on an empty GameObject with a Box Collider 2D sized to cover the belt's end.
/// No Rigidbody needed: it checks for overlapping items itself every frame.
/// </summary> 

[RequireComponent(typeof(BoxCollider2D))]
public class LostItemZone : MonoBehaviour
{
    private BoxCollider2D zone;

    private void Awake()
    {
        zone = GetComponent<BoxCollider2D>();
        zone.isTrigger = true; // never blocks or catches clicks on anything
    }

    private void Update()
    {
        var work = WorkingManager.Instance;
        if (work == null || !work.IsShiftRunning)
            return;

        Bounds b = zone.bounds;
        Collider2D[] hits = Physics2D.OverlapBoxAll(b.center, b.size, 0f);

        foreach (Collider2D hit in hits)
        {
            if (hit == zone)
                continue;

            SortableItem item = hit.GetComponent<SortableItem>();
            if (item == null)
                continue; // not a work item (belt, bins, etc.)

            work.AddMissed();
            Destroy(item.gameObject);
        }
    }

    // Shows the zone as a red box in the Scene view so you can place it (invisible in game).
    private void OnDrawGizmos()
    {
        var box = GetComponent<BoxCollider2D>();
        if (box == null) return;

        Gizmos.color = new Color(1f, 0f, 0f, 0.3f);
        Gizmos.DrawCube(box.bounds.center, box.bounds.size);
    }
}