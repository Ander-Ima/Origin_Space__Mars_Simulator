using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class Movement_Rover_Main : MonoBehaviour
{
    public float speed = 3;
    [HideInInspector] public Vector3 dir;
    float hzInput, yInput;
    CharacterController controller;
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        GetDirectionAndMove();
    }

    void GetDirectionAndMove()
    {
        hzInput = Input.GetAxis("Horizontal");
        yInput = Input.GetAxis("Vertical");
        
        dir = transform.forward * yInput + transform.right * hzInput;

        controller.Move(dir * speed * Time.deltaTime);

    }
}
