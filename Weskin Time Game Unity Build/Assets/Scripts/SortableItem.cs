using UnityEngine;

public class SortableItem : MonoBehaviour
{
    public ItemColor itemColor;
    public float speed = 2f;
    public float endX = 10f;

    private ClickAndDrag drag;

    public LayerMask binLayer;
    private bool wasDragging;
    

   private void Awake ()
   {
        drag = GetComponent<ClickAndDrag>();
      
   }

   private void Update()
   {
    if (!drag.isDragging)
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }

    if (transform.position.x >= endX)
    {
        Destroy(gameObject);
    }

    if (wasDragging && !drag.isDragging)
    {
        HandleDrop();
    }

    wasDragging = drag.isDragging;
   }


    private void HandleDrop()
    {
        // Check for a bin under the item
        Collider2D hit = Physics2D.OverlapPoint(transform.position, binLayer);

        if (hit != null)
        {
            SortingBin bin = hit.GetComponent<SortingBin>();
             if (bin.binColor == itemColor)
        {
            WorkingManager.Instance.AddCorrect();
        }
        else
        {
            WorkingManager.Instance.AddWrong();
        }
        }
       

        Destroy(gameObject);
    }
   
}
