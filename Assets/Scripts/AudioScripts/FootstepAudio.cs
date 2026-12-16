using UnityEngine;

/// <summary>
/// Plays a random footstep sound when an Animation Event named "Step" fires.
/// Put this on the same GameObject as the Animator (player or enemy).
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class FootstepAudio : MonoBehaviour
{
    [Header("Random Container")]
    [Tooltip("Clips to pick from at random on each step.")]
    [SerializeField] private AudioClip[] stepClips;

    [Tooltip("Never play the same clip twice in a row (needs 2+ clips).")]
    [SerializeField] private bool avoidRepeat = true;

    [Header("Variation")]
    [SerializeField, Range(0f, 1f)] private float volumeMin = 0.8f;
    [SerializeField, Range(0f, 1f)] private float volumeMax = 1f;
    [SerializeField, Range(0.1f, 3f)] private float pitchMin = 0.9f;
    [SerializeField, Range(0.1f, 3f)] private float pitchMax = 1.1f;

    [Header("Source")]
    [Tooltip("Leave empty to use the AudioSource on this GameObject.")]
    [SerializeField] private AudioSource audioSource;

    private int lastIndex = -1;

    private void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    // Called by the Animation Event. The function name must be exactly "Step".
    // Blend trees can fire the same event from several clips at once,
    // so events from clips with a low blend weight are skipped.
    public void Step(AnimationEvent evt)
    {
        if (evt != null && evt.animatorClipInfo.clip != null && evt.animatorClipInfo.weight < 0.5f)
            return;
        PlayStep();
    }

    // Call this from code if you ever want a step sound without an event.
    public void PlayStep()
    {
        if (stepClips == null || stepClips.Length == 0 || audioSource == null)
            return;

        int index = Random.Range(0, stepClips.Length);
        if (avoidRepeat && stepClips.Length > 1 && index == lastIndex)
            index = (index + Random.Range(1, stepClips.Length)) % stepClips.Length;
        lastIndex = index;

        AudioClip clip = stepClips[index];
        if (clip == null)
            return;

        audioSource.pitch = Random.Range(pitchMin, pitchMax);
        audioSource.PlayOneShot(clip, Random.Range(volumeMin, volumeMax));
    }
}
