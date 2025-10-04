using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private float speed = 20;
    private float turnSpeed = 50;
    private float horizontalInput;
    private float verticalInput;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // input directions from user
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");

        // constant move foward
        transform.Translate(Vector3.forward * Time.deltaTime * speed);

        transform.Rotate(Vector3.right * Time.deltaTime * turnSpeed * verticalInput);
        transform.Rotate(0, 0, Time.deltaTime * turnSpeed * horizontalInput);
    }
}
