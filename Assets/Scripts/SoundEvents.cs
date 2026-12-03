using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class FindEvent : MonoBehaviour
{
    [Tooltip("If enabled, the sound only plays the first time the player enters")]
    public bool soloUnaVez = true;

    [Tooltip("If enabled, the sound stops playing when the player exits the area")]
    public bool detenerAlSalir = false;

    private AudioSource audioSource;
    private bool yaSono;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
        }
        yaSono = false;
    }

    private bool IsPlayerCollider(Collider other)
    {
        return other.CompareTag("Player") || other.GetComponentInParent<PlayerMovement>() != null;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!IsPlayerCollider(other)) return;
        if (soloUnaVez && yaSono) return;

        if (audioSource != null)
        {
            audioSource.Play();
            yaSono = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!detenerAlSalir) return;
        if (!IsPlayerCollider(other)) return;

        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }
}