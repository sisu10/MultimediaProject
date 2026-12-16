using UnityEngine;

public class PoleSound : MonoBehaviour
{
    [SerializeField] private AudioClip poleClip;

    private bool played = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !played)
        {
            played = true;
            AudioManager.Instance.PlaySfx(poleClip);
        }
    }
}