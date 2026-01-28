using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Platform : MonoBehaviour
{
   
    public static event Action<Platform> OnPlatformClicked;
    [SerializeField] private LayerMask platformLayerMask;
  
    public static bool towerPanelOpen { get; set; } = false;

    private void Update()
    {
        if (towerPanelOpen || Time.timeScale == 0f)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame || (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame) )
            {
                Vector2 worldPoint = Camera.main.ScreenToWorldPoint(/*Mouse.current.position.ReadValue()*/Touchscreen.current.primaryTouch.position.ReadValue());
                RaycastHit2D raycastHit = Physics2D.Raycast(worldPoint, Vector2.zero, Mathf.Infinity, platformLayerMask);
                
                if (raycastHit.collider != null)
                {
                    Platform platform = raycastHit.collider.GetComponent<Platform>();
                    if (platform != null)
                    {
                        OnPlatformClicked?.Invoke(platform);
                   

                    }
                }
            }
    }

    public void PlaceTower(TowerData data)
    {
        
        if (data.cost == 50)
        {
         
            Instantiate(data.prefab, (Vector2)transform.position+ Vector2.right * 0.6f + Vector2.up * 1f, Quaternion.identity, transform);
        }
        if (data.cost == 75)
        {
         
            Instantiate(data.prefab, (Vector2)transform.position + Vector2.right * 0.64f + Vector2.up * 1.25f, Quaternion.identity, transform);
        }
        if (data.cost == 100)
        {
      
            Instantiate(data.prefab, (Vector2)transform.position + Vector2.right * 0.6f + Vector2.up * 1.95f, Quaternion.identity, transform);
        }
        if (data.cost == 150)
        {

            Instantiate(data.prefab, (Vector2)transform.position + Vector2.right * 0.72f + Vector2.up * 1.49f, Quaternion.identity, transform);
        }

        //Instantiate(data.prefab,transform.position , Quaternion.identity, that);
    }
}
