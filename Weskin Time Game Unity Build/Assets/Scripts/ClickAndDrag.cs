using UnityEngine;
using UnityEngine.InputSystem;

public class ClickAndDrag : MonoBehaviour
{
    private Vector3 offset;     //why is it being named "offset", does this account for slight diff in click location?
    private float zCoord;

    public bool isDragging { get; private set;}

    public AudioClip pickupSound;

   private void Update()
   {
        if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                if (Physics2D.OverlapPoint(GetMouseWorldPos()) == GetComponent<Collider2D>())
                 {
                  isDragging = true;
                  offset = transform.position - GetMouseWorldPos();

                  UIAudio.Instance.Play(pickupSound);
                 }
            }

        if (isDragging && Mouse.current.leftButton.isPressed)
        {    
            // Debug.Log("OnMouseDrag is being fired");

            // Move the object wit the cursor while maintaining the grab offset 
            transform.position = GetMouseWorldPos() + offset;
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            isDragging = false;
        }
   }

  

   private Vector3 GetMouseWorldPos()
    {
        

        // Read screen position from the new Input System
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);
        worldPos.z = transform.position.z;
        return worldPos;
    }
}
