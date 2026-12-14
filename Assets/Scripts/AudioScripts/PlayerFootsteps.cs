using UnityEngine;
using UnityEngine.Audio;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Spelar fotstegsljud för gång och spring.
///
/// Med animation: lägg Animation Events som anropar
///   PlayFootstep     (i gånganimationen)
///   PlayRunFootstep  (i springanimationen)
///
/// Utan animation: kryssa i "Use Timer" så spelas stegen automatiskt
/// med jämna mellanrum när spelaren rör sig (snabbare när Shift hålls nere).
/// </summary>
public class PlayerFootsteps : MonoBehaviour
{
    [System.Serializable]
    public class SurfaceSounds
    {
        [Tooltip("Taggen på marken, t.ex. \"Grass\", \"Wood\", \"Stone\".")]
        public string groundTag;
        [Tooltip("Audio Random Container för ytan. Används före Clips om den är satt.")]
        public AudioResource randomContainer;
        public AudioClip[] clips;
    }

    [System.Serializable]
    public class StepSettings
    {
        [Tooltip("AudioSource som ljuden spelas från.")]
        public AudioSource audioSource;
        [Tooltip("Audio Random Container som används när marken inte matchar någon yta. Används före Default Clips om den är satt.")]
        public AudioResource randomContainer;
        [Tooltip("Används när marken inte matchar någon yta nedan.")]
        public AudioClip[] defaultClips;
        public SurfaceSounds[] surfaces;
        [Range(0f, 1f)] public float volume = 0.8f;
        [Range(0f, 0.5f)] public float volumeVariation = 0.1f;
        [Range(0f, 0.5f)] public float pitchVariation = 0.1f;
        [Tooltip("Sekunder mellan stegen i testläget (Use Timer).")]
        public float timerInterval = 0.5f;

        [System.NonSerialized] public int lastClipIndex = -1;
    }

    [Header("Gång")]
    [SerializeField] private StepSettings walk = new StepSettings { timerInterval = 0.5f };

    [Header("Spring")]
    [SerializeField] private StepSettings run = new StepSettings { volume = 1f, timerInterval = 0.3f };

    [Header("Testläge utan animation")]
    [Tooltip("Spela steg på en timer i stället för via Animation Events.")]
    [SerializeField] private bool useTimer = true;
    [Tooltip("Spelaren räknas som i rörelse över denna hastighet (meter per sekund).")]
    [SerializeField] private float minMoveSpeed = 0.5f;
    [Tooltip("Objektet vars rörelse mäts. Tomt = det här objektet.")]
    [SerializeField] private Transform movementRoot;

    [Header("Markkontroll")]
    [Tooltip("Spela bara ljud om spelaren står på marken.")]
    [SerializeField] private bool requireGround = true;
    [SerializeField] private float groundCheckDistance = 0.3f;
    [SerializeField] private LayerMask groundLayers = ~0;

    [Header("Blend trees")]
    [Tooltip("Ignorera events från animationer med lägre vikt än detta, så att blend trees inte spelar dubbla steg.")]
    [SerializeField, Range(0f, 1f)] private float minClipWeight = 0.5f;
    [Tooltip("Minsta tid i sekunder mellan två steg.")]
    [SerializeField] private float minTimeBetweenSteps = 0.15f;

    private float lastStepTime = -1f;
    private float stepTimer;
    private Vector3 lastPosition;

    private void Awake()
    {
        if (movementRoot == null)
            movementRoot = transform;

        // Skapa AudioSources automatiskt om inga är kopplade.
        walk.audioSource = SetupSource(walk.audioSource);
        run.audioSource = SetupSource(run.audioSource);

        lastPosition = movementRoot.position;
    }

    private AudioSource SetupSource(AudioSource source)
    {
        if (source == null)
            source = gameObject.AddComponent<AudioSource>();

        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0f; // 2D-ljud
        return source;
    }

    private void Update()
    {
        if (!useTimer)
            return;

        // Mät horisontell hastighet utifrån hur långt spelaren flyttat sig.
        Vector3 delta = movementRoot.position - lastPosition;
        lastPosition = movementRoot.position;
        delta.y = 0f;
        float speed = Time.deltaTime > 0f ? delta.magnitude / Time.deltaTime : 0f;

        if (speed < minMoveSpeed)
        {
            // Står still: nästa steg spelas direkt när spelaren börjar gå.
            stepTimer = 0f;
            return;
        }

        StepSettings current = IsRunning() ? run : walk;

        stepTimer -= Time.deltaTime;
        if (stepTimer <= 0f)
        {
            PlayStep(current);
            stepTimer = current.timerInterval;
        }
    }

    private bool IsRunning()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null &&
               (Keyboard.current.leftShiftKey.isPressed || Keyboard.current.rightShiftKey.isPressed);
#else
        return Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
#endif
    }

    /// <summary>Animation Event för gånganimationen. Function: PlayFootstep</summary>
    public void PlayFootstep(AnimationEvent animationEvent)
    {
        if (useTimer || !EventHasEnoughWeight(animationEvent))
            return;
        PlayStep(walk);
    }

    /// <summary>Animation Event för springanimationen. Function: PlayRunFootstep</summary>
    public void PlayRunFootstep(AnimationEvent animationEvent)
    {
        if (useTimer || !EventHasEnoughWeight(animationEvent))
            return;
        PlayStep(run);
    }

    private bool EventHasEnoughWeight(AnimationEvent animationEvent)
    {
        // Hoppa över events från svagt viktade klipp i en blend tree.
        return animationEvent == null || animationEvent.animatorClipInfo.weight >= minClipWeight;
    }

    private void PlayStep(StepSettings settings)
    {
        if (Time.time - lastStepTime < minTimeBetweenSteps)
            return;

        RaycastHit hit;
        bool grounded = Physics.Raycast(
            movementRoot.position + Vector3.up * 0.1f,
            Vector3.down,
            out hit,
            groundCheckDistance + 0.1f,
            groundLayers,
            QueryTriggerInteraction.Ignore);

        if (requireGround && !grounded)
            return;

        AudioSource source = settings.audioSource;
        SurfaceSounds surface = FindSurface(settings, grounded ? hit.collider : null);

        // 1. Audio Random Container: den sköter själv slump, volym- och pitchvariation.
        AudioResource container = surface != null && surface.randomContainer != null
            ? surface.randomContainer
            : (surface == null || surface.clips == null || surface.clips.Length == 0 ? settings.randomContainer : null);

        if (container != null)
        {
            if (source.resource != container)
                source.resource = container;
            source.volume = settings.volume;
            source.pitch = 1f;
            source.Play();
            lastStepTime = Time.time;
            return;
        }

        // 2. Vanliga AudioClips med scriptets egen slump och variation.
        AudioClip[] clips = surface != null && surface.clips != null && surface.clips.Length > 0
            ? surface.clips
            : settings.defaultClips;
        if (clips == null || clips.Length == 0)
            return;

        AudioClip clip = PickClip(settings, clips);
        if (clip == null)
            return;

        source.pitch = 1f + Random.Range(-settings.pitchVariation, settings.pitchVariation);
        float v = Mathf.Clamp01(settings.volume + Random.Range(-settings.volumeVariation, settings.volumeVariation));
        source.PlayOneShot(clip, v);

        lastStepTime = Time.time;
    }

    // Hittar ytan som matchar markens tagg, eller null om ingen matchar.
    private SurfaceSounds FindSurface(StepSettings settings, Collider ground)
    {
        if (ground == null || settings.surfaces == null)
            return null;

        foreach (SurfaceSounds surface in settings.surfaces)
        {
            if (!string.IsNullOrEmpty(surface.groundTag) && ground.CompareTag(surface.groundTag))
                return surface;
        }
        return null;
    }

    // Väljer ett slumpat klipp, men undviker att spela samma klipp två gånger i rad.
    private AudioClip PickClip(StepSettings settings, AudioClip[] clips)
    {
        if (clips.Length == 1)
            return clips[0];

        int index = Random.Range(0, clips.Length);
        if (index == settings.lastClipIndex)
            index = (index + 1) % clips.Length;

        settings.lastClipIndex = index;
        return clips[index];
    }

    private void OnDrawGizmosSelected()
    {
        Transform root = movementRoot != null ? movementRoot : transform;
        Gizmos.color = Color.yellow;
        Vector3 start = root.position + Vector3.up * 0.1f;
        Gizmos.DrawLine(start, start + Vector3.down * (groundCheckDistance + 0.1f));
    }
}
