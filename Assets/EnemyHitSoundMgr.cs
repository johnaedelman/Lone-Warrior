using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class EnemyHitSoundMgr : MonoBehaviour
{
    public static EnemyHitSoundMgr Instance;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private AudioClip deathSound;

    private void Awake()
    {
        Instance = this;
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayHitSound()
    {
        if (!audioSource.isPlaying)
        {
            audioSource.PlayOneShot(hitSound);
        }
    }

    public void PlayDeathSound()
    {
        if (!GameObject.Find("Enemy Death Sound"))
        {
            GameObject soundObject = new GameObject("Enemy Death Sound");
            AudioSource source = soundObject.AddComponent<AudioSource>();
            source.clip = deathSound;
            source.Play();
            Destroy(soundObject, deathSound.length);
        }
            
    }
}