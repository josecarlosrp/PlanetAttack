using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowCam : MonoBehaviour
{
    public Transform target = null;
    public Transform rig = null;

    public float distance = 10f;
    public float rotationSpeed = 10f;

    Vector3 camaraPosition;
    Vector3 smoothPosition;
    float smoothTime = 0.125f;
    float angle;

    private int camType = 0;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if(Input.GetKeyDown("c"))
        {
            camType += 1;
            if(camType >= 2)
            {
                camType = 0;
            }
        }
    }

    void FixedUpdate()
    {
        if (camType == 0) BackCam();
        else ForwardCam();
    }

    void ForwardCam()
    {
        transform.position = rig.position; 
        transform.rotation = rig.rotation;
    }

    void BackCam()
    {
        camaraPosition = target.position - (target.forward * distance) + target.up * distance * 0.25f;
        smoothPosition = Vector3.Lerp(transform.position, camaraPosition, smoothTime);
        transform.position = smoothPosition;

        angle = Mathf.Abs(Quaternion.Angle(transform.rotation, target.rotation));
        transform.rotation = Quaternion.RotateTowards(transform.rotation, target.rotation, (rotationSpeed + angle) * Time.deltaTime);
    }

}
