using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SimpleAudioPlayer : MonoBehaviour
{
    [SerializeField] private AudioClip dropClip;
    [SerializeField] private AudioClip mergeClip;
    [SerializeField] private AudioClip gameOverClip;
    [SerializeField] private AudioClip clickClip;

    private AudioSource source;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
    }

    public void PlayDrop()
    {
        Play(dropClip);
    }

    public void PlayMerge()
    {
        Play(mergeClip);
    }

    public void PlayGameOver()
    {
        Play(gameOverClip);
    }

    public void PlayClick()
    {
        Play(clickClip);
    }

    private void Play(AudioClip clip)
    {
        if (clip == null)
        {
            return;
        }

        if (source == null)
        {
            source = GetComponent<AudioSource>();
        }

        source.PlayOneShot(clip);
    }
}
