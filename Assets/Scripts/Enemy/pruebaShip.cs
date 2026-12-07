using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pruebaShip : MonoBehaviour
{
    public float torque = 500f;
    public float thrust = 1000f;
    private Rigidbody rb;
    public Transform player;

    //public EmitProjectile weapon;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        transform.LookAt(player);

        Vector3 tragetLocation = player.position - transform.position;
        float distance = tragetLocation.magnitude;
        rb.AddRelativeForce(Vector3.forward * Mathf.Clamp((distance - 20) / 50, 0f, 1f) * thrust);
    }
}
