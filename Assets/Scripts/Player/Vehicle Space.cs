using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VehicleSpace : MonoBehaviour
{
    public float speed = 10f;
    public float boostMultiplier = 2.5f;  // Multiplicador de velocidad con Shift

    float roll;
    float pitch;
    Rigidbody rb;
    AudioSource engineAudio;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        engineAudio = gameObject.AddComponent<AudioSource>();
        engineAudio.loop = true;
        engineAudio.spatialBlend = 0f;
        engineAudio.volume = 0.4f;
        engineAudio.clip = AudioManager.Instance?.playerEngineSound;
        if (engineAudio.clip != null) engineAudio.Play();
    }

    void Update()
    {
        roll = Input.GetAxisRaw("Horizontal");
        pitch = Input.GetAxisRaw("Vertical");

        transform.Rotate(Vector3.back * roll * 100f * Time.deltaTime, Space.Self);
        transform.Rotate(Vector3.right * pitch * 100f * Time.deltaTime, Space.Self);

        // Calcula velocidad actual según si Shift está presionado
        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? speed * boostMultiplier : speed;

        if (Input.GetKey(KeyCode.Space))
            transform.Translate(Vector3.forward * currentSpeed * Time.deltaTime);

        // Pitch del motor sube con boost
        if (engineAudio != null)
        {
            float targetPitch = Input.GetKey(KeyCode.LeftShift) ? 1.8f : 1.4f;
            engineAudio.pitch = Mathf.Lerp(
                engineAudio.pitch,
                Mathf.Lerp(0.8f, targetPitch, rb.velocity.magnitude / 80f),
                5f * Time.deltaTime
            );
        }
    }

    void FixedUpdate()
    {
        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? speed * boostMultiplier : speed;

        if (Input.GetKey(KeyCode.W))
            rb.MovePosition(rb.position + transform.forward * currentSpeed * Time.fixedDeltaTime);
    }
}
