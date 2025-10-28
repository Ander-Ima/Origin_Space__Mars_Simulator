using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class Rover_Movement : MonoBehaviour
{
    public float speed = 2.0f;
    private Rigidbody rb;
    private float horizontalInput;
    private float verticalInput;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");

        Vector3 movement = transform.right * horizontalInput + transform.forward * verticalInput;
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
    }
}
