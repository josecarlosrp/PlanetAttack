using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Sonidos del jugador")]
    public AudioClip shootSound;
    public AudioClip missileSound;
    public AudioClip playerEngineSound;

    [Header("Sonidos de enemigos")]
    public AudioClip droneSound;        // Sonido de motor del drone (loop)
    public AudioClip turretShootSound;

    [Header("Efectos")]
    public AudioClip explosionSound;
    public AudioClip ammoPickupSound;

    [Header("Configuración")]
    [Range(0f, 1f)] public float sfxVolume = 1f;

    AudioSource audioSource;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
            Destroy(gameObject);
    }

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlaySound(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;
        audioSource.PlayOneShot(clip, volume * sfxVolume);
    }

    // Reproduce sonido en una posición del mundo (para explosiones lejanas)
    public void PlaySoundAt(AudioClip clip, Vector3 position, float volume = 1f)
    {
        if (clip == null) return;
        AudioSource.PlayClipAtPoint(clip, position, volume * sfxVolume);
    }
}