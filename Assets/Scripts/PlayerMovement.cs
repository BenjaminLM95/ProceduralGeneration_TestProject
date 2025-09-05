using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    
    // Update is called once per frame
    void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 moveDirection = new Vector3(moveX, 0f, moveZ); 

        if(moveDirection.magnitude > 1f) 
        {
            moveDirection.Normalize(); 
        }

        transform.Translate(moveDirection * speed * Time.deltaTime); 

    }
}
