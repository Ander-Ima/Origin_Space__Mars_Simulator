using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rover_Movement : MonoBehaviour
{
    public float speed = 2.0f;
    public float rotationSpeed = 100f;

    private Rigidbody rb;
    private float horizontalInput;
    private float verticalInput;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        //rb.freezeRotation = true; // evita rotaciones no deseadas por física
    }

    void FixedUpdate()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");

        // Movimiento hacia adelante / atrás
        Vector3 movement = transform.forward * verticalInput * speed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + movement);

        // Rotación derecha / izquierda
        float rotation = horizontalInput * rotationSpeed * Time.fixedDeltaTime;
        Quaternion turnRotation = Quaternion.Euler(0f, rotation, 0f);
        rb.MoveRotation(rb.rotation * turnRotation);
    }
}
