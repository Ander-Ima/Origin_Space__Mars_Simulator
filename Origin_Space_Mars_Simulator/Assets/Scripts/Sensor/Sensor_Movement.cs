using UnityEngine;

public class RoverSensors : MonoBehaviour
{
    public float rayDistance = 2f;
    public LayerMask groundLayer;

    public float slopeAngle;
    public bool isGrounded;

    void Update()
    {
        RaycastHit hit;

        if (Physics.Raycast(transform.position, Vector3.down, out hit, rayDistance, groundLayer))
        {
            isGrounded = true;

            //Angulo
            slopeAngle = Vector3.Angle(hit.normal, Vector3.up);

            Debug.DrawRay(transform.position, Vector3.down * rayDistance, Color.green);
        }
        else
        {
            isGrounded = false;
            Debug.DrawRay(transform.position, Vector3.down * rayDistance, Color.red);
        }
    }
}