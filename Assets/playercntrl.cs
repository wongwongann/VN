using UnityEngine;

public class playercntrl : MonoBehaviour
{

    public float movSpeed;
    float speedX, speedY;
    Rigidbody2D rbdy;
   
    void Start()
    {
        rbdy = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        speedX = Input.GetAxisRaw("Horizontal") * movSpeed;
        speedY = Input.GetAxisRaw("Vertical") * movSpeed;
        rbdy.linearVelocity = new Vector2(speedX, speedY);
    }
}
