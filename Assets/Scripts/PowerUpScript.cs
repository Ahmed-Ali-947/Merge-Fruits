
using UnityEngine;
using UnityEngine.UI;



public class PowerUpScript : MonoBehaviour
{
    public bool isPowerUpSelected = false;
    public bool isRemoveModeSelected=false;

    [SerializeField]Button Remove_Fruit_button;
    // Start is called before the first frame update
    void Start()
    {
        isRemoveModeSelected=false;
        isPowerUpSelected = false;
    }

    void Update()
    {
        Debug.Log(isPowerUpSelected);
        Debug.Log("remove "+isRemoveModeSelected);
        Handle_Power_Up_Functionality();
    }

    private void Handle_Power_Up_Functionality()
    {
        
        if (Input.GetMouseButtonDown(0))
        {
            
            if (isPowerUpSelected && isRemoveModeSelected)
            {
                
                RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);

                
                if (hit.collider != null)
                {
                    GameObject clickedObject = hit.collider.gameObject;
                        
                            if(clickedObject.GetComponent<Rigidbody2D>().isKinematic==false)
                            {
                                Debug.Log("hello");
                                Remove_Fruit(clickedObject);
                            } 
                }
            }
        }
    }

    public void Toggle_Remove_Fruit_Mode()
    {
        Debug.Log(123);
        isPowerUpSelected=!isPowerUpSelected;
        isRemoveModeSelected=!isRemoveModeSelected;
    }
    private void Remove_Fruit(GameObject gameObject)
    {
        Destroy(gameObject);
        Toggle_Remove_Fruit_Mode();
    }
}
