using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControllerXFlying : MonoBehaviour
{
    public float forwardSpeed = 10f;   // constant forward speed along Z
    public float verticalSpeed = 8f;   // up/down movement speed
    private float verticalInput;

    void FixedUpdate()
    {
        // get vertical input (W/S or Up/Down)
        verticalInput = Input.GetAxis("Vertical");

        // move forward along Z
        transform.Translate(Vector3.forward * forwardSpeed * Time.deltaTime, Space.World);

        // move up/down on Y
        transform.Translate(Vector3.up * verticalSpeed * verticalInput * Time.deltaTime, Space.World);

        // lock X so it never changes
        Vector3 pos = transform.position;
        pos.x = 0;
        transform.position = pos;
    }
}