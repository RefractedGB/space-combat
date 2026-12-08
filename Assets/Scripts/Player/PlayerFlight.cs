using System;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEditor.Search;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerFlight : MonoBehaviour
{
    public InputAction Pitch, Roll, Yaw, Thruster;
    private Vector3 rotationVector;
    private Rigidbody rb;
    [SerializeField] private float thrustMultiplier, pitchMultiplier, rollMultiplier, yawMultiplier;

    void OnEnable()
    {
        Pitch.Enable();
        Roll.Enable();
        Yaw.Enable();
        Thruster.Enable();
    }

    void OnDisable()
    {
        Pitch.Disable();
        Roll.Disable();
        Yaw.Disable();
        Thruster.Disable();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        // Call flight controls and thrust, if asked
        Manouvre();
        if(Thruster.ReadValue<float>() != 0)
        {
            Thrust();
        }
    }

    void Thrust()
    {
        //Immediately change the velocity of the player to their new forward direction, taking into account the amount a trigger is pulled
        rb.linearVelocity = transform.forward * (thrustMultiplier * Thruster.ReadValue<float>());
    }

    void Manouvre()
    {
        //Read values from control scheme
        var pitchValue = Pitch.ReadValue<float>();
        var rollValue = -Roll.ReadValue<float>();
        var yawValue = Yaw.ReadValue<float>();

        //Apply values to a vector 3
        rotationVector = new Vector3(pitchValue * pitchMultiplier, yawValue * yawMultiplier, rollValue * rollMultiplier);

        Quaternion actualRotation = Quaternion.Euler(rotationVector * Time.fixedDeltaTime); //Turn the vector3 into a quaternion usable by MoveRotation
        rb.MoveRotation(rb.rotation * actualRotation); //Rotate the player
    }
}