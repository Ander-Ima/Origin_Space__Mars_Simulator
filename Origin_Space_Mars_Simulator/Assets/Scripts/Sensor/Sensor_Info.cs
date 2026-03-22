using UnityEngine;
using TMPro;

public class RoverHUD : MonoBehaviour
{
    public Rigidbody roverRb;
    public RoverSensors sensors;
    public TextMeshProUGUI hudText;

    void Update()
    {
        float speed = roverRb.velocity.magnitude;
        float slope = sensors.slopeAngle;
        bool grounded = sensors.isGrounded;

        string status = grounded ? "EN SUELO" : "EN AIRE";

        hudText.text =
            "Velocidad: " + speed.ToString("F2") + " m/s\n" +
            "Pendiente: " + slope.ToString("F2") + "°\n" +
            "Estado: " + status;
    }
}