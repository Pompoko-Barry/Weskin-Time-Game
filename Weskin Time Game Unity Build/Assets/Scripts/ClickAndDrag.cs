using UnityEngine;
using UnityEngine.InputSystem;

public class ClickAndDrag : MonoBehaviour
{
    private Vector3 offset;     //why is it being named "offset", does this account for slight diff in click location?
    private float zCoord;

   private void OnMouseDown()
   {
    // Store the object's depth relative to the camera
    zCoord = Camera.main.WorldToScreenPoint(transform.position).z;

    // Calculate the offset so that the object does not snap to its center
    offset = transform.position - GetMouseWorldPos();
   } 

   private void OnMouseDrag ()
   {
    // Move the object wit the cursor while maintaining the grab offset 
    transform.position = GetMouseWorldPos() + offset;

   }

   private Vector3 GetMouseWorldPos()
    {
        // Read screen position from the new Input System
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        
        // Apply the object's Z-depth so ScreenToWorldPoint knows how far away it is
        Vector3 screenPoint = new Vector3(mouseScreenPos.x, mouseScreenPos.y, zCoord);
        
        return Camera.main.ScreenToWorldPoint(screenPoint);
    }
}
