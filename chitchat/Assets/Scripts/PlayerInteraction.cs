using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{

    public float interactionDistance = 2f;



    void Update()
    {
        //Create a local raycast variable to hold object that are hit.
        RaycastHit hit;

        if (Physics.Raycast(transform.position, transform.forward, out hit, interactionDistance))
        {
            //This area represents the raycast constantly scanning for objects
            //
            //
            //

             
            //When E is pressed, the object that is being looked at will be displayed in the debug window.
            if (Input.GetKeyDown(KeyCode.E))
            {
                Debug.Log(hit.collider.gameObject.name);
            }
        }
    }
}
