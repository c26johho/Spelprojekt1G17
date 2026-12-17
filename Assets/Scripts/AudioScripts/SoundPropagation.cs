using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

/// Put this on any object that makes a sound. It creates two child AudioSources:
///  - "Path Audio":         clean sound along the best route to the player.
///                          Clear line of sight: plays from this object.
///                          Blocked: plays from the direction the best route leaves the player.
///  - "Through-Wall Audio": muffled sound on this object, only audible when walls are in the way.
public class SoundPropagation : MonoBehaviour
{
    public enum RouteMode
    {
        RayBounces,    // rays in all directions from the player, bouncing off walls
        CornerRoutes,  // shortest route around wall corners (DiffractionGraph)
    }

    /// A group of variations (like a Random Container): one random clip, volume and pitch per play.
    [System.Serializable]
    public class SoundSet
    {
        public string name = "Footsteps";
        public AudioClip[] clips;
        [Range(0f, 1f)] public float volumeMin = 0.8f;
        [Range(0f, 1f)] public float volumeMax = 1f;
        [Range(0.5f, 2f)] public float pitchMin = 0.92f;
        [Range(0.5f, 2f)] public float pitchMax = 1.08f;
        [Tooltip("Never play the same clip twice in a row.")]
        public bool avoidRepeat = true;
        [System.NonSerialized] public int lastIndex = -1;
    }

    [Header("Sounds")]
    public List<SoundSet> sounds = new List<SoundSet> { new SoundSet() };
    public AudioMixerGroup output;
    [Range(0f, 1f)] public float volume = 1f;

    [Header("Automatic footsteps")]
    [Tooltip("Play a step every Step Distance while this object moves. Turn off if you trigger steps from animation events instead.")]
    public bool autoFootsteps = true;
    [Tooltip("Name of the sound set used for automatic footsteps.")]
    public string footstepSound = "Footsteps";
    [Tooltip("World units moved per footstep.")]
    public float stepDistance = 0.8f;

    [Header("References")]
    [Tooltip("The player. Sound routes are computed to this position.")]
    public Transform listener;
    [Tooltip("Leave empty to use the DiffractionGraph in the scene (needed in both modes: it holds the wall layer).")]
    public DiffractionGraph graph;

    [Header("Route finding")]
    public RouteMode mode = RouteMode.RayBounces;
    [Tooltip("Distance (in world units, along the route) at which the sound fades to silence.")]
    public float hearingRange = 30f;

    [Header("Ray bounces")]
    public int rayCount = 360;
    public int maxBounces = 3;
    [Tooltip("Volume kept per wall bounce.")]
    [Range(0f, 1f)] public float bounceLoss = 0.7f;
    [Tooltip("How close a ray must pass this object to count as reaching it. Grows with distance automatically.")]
    public float hitRadius = 0.5f;
    [Tooltip("Rays this close to the best one in volume are averaged, which stops the direction jittering.")]
    [Range(0.5f, 1f)] public float averageThreshold = 0.95f;

    [Header("Corner routes")]
    [Tooltip("Volume kept for each corner the sound bends around.")]
    [Range(0f, 1f)] public float bendLoss = 0.8f;

    [Header("Through walls")]
    [Tooltip("Volume kept per wall passed through.")]
    [Range(0f, 1f)] public float wallTransmission = 0.35f;
    [Tooltip("Low-pass cutoff (Hz) when there is one wall in the way.")]
    public float muffledCutoff = 900f;
    [Tooltip("Cutoff multiplier for each extra wall.")]
    [Range(0f, 1f)] public float cutoffPerExtraWall = 0.6f;

    [Header("Stereo")]
    [Tooltip("Spread when the sound is right next to the player. High = wide, heard in both ears.")]
    [Range(0f, 180f)] public float spreadNear = 150f;
    [Tooltip("Spread when the sound is far away. Low = clearly from one direction. 0 = hard left/right.")]
    [Range(0f, 180f)] public float spreadFar = 30f;
    [Tooltip("Distance (world units, along the route) at which Spread Far is reached.")]
    public float spreadFarDistance = 10f;
    [Tooltip("Use the spatializer plugin set in Project Settings > Audio (e.g. Steam Audio) for HRTF, which adds the delay between the ears.")]
    public bool useSpatializer = false;

    [Header("Speaker")]
    [Tooltip("How far from the player the clean-sound speaker floats. Only affects where you see it, not how it sounds.")]
    public float speakerRadius = 1.5f;

    [Header("Smoothing")]
    [Tooltip("How fast the clean sound moves when the route changes. Lower = smoother.")]
    public float smoothing = 8f;

    [Header("Debug")]
    public bool drawGizmos = true;
    [Tooltip("Read only: true when the player can see this object directly.")]
    public bool lineOfSight;
    [Tooltip("Read only: bounces or corners on the chosen route (0 = direct).")]
    public int stepsOnRoute;
    [Tooltip("Read only: rays that reached this object this frame (ray mode).")]
    public int raysReaching;
    [Tooltip("Read only: walls between the player and this object.")]
    public int wallsBetween;

    AudioSource pathSource, wallSource;
    AudioLowPassFilter lowPass;
    Transform ears;
    private FollowingCamera followingCamera;
    private bool followingCameraExists;
    ContactFilter2D wallFilter;
    readonly List<SoundPath> paths = new List<SoundPath>();
    readonly RaycastHit2D[] rayHits = new RaycastHit2D[16];

    // Per-ray results (ray mode)
    float[] rayVolume, rayLength;
    int[] rayBounces;
    readonly List<Vector2> rayPoints = new List<Vector2>();
    readonly List<Vector2> bestPoints = new List<Vector2>();

    Vector2 smoothDir = Vector2.up;  // direction from the player to the clean sound
    float smoothDist;                // route length to the clean sound
    Vector2 speakerPosition;         // floating speaker, in world space
    float smoothGain;
    bool hasPos;

    void Awake()
    {
        if (graph == null) graph = FindFirstObjectByType<DiffractionGraph>();
        pathSource = CreateSource("Path Audio");
        wallSource = CreateSource("Through-Wall Audio");
        lowPass = wallSource.gameObject.AddComponent<AudioLowPassFilter>();
        lowPass.cutoffFrequency = muffledCutoff;
    }

    void Start()
    {
        var listenerComponent = FindFirstObjectByType<AudioListener>();
        if (listenerComponent != null)
        {
            ears = listenerComponent.transform;
            
        }
        else Debug.LogWarning("SoundPropagation: no AudioListener in the scene.", this);

        if (graph == null) Debug.LogWarning("SoundPropagation: no DiffractionGraph in the scene. Import prefab SoundGraph into Scene", this);
        else
        {
            wallFilter = new ContactFilter2D();
            wallFilter.SetLayerMask(graph.wallMask);
            wallFilter.useTriggers = false;
        }

        if (listener == null)
        {
            listener = GameObject.Find("Main Camera").transform;
            if (listener == null)
            {
                Debug.LogWarning("No player found in Scene. Import prefab '---Player---'", this);
            }
        }

        lastStepPosition = transform.position;
    }

    AudioSource CreateSource(string name)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        var s = go.AddComponent<AudioSource>();
        s.outputAudioMixerGroup = output;
        s.loop = false;
        s.playOnAwake = false;
        s.volume = 0f;
        s.spatialBlend = 1f;   // 3D, so Unity pans it left/right
        s.dopplerLevel = 0f;   // the clean source can jump; doppler would make it wobble
        // Flat rolloff: distance falloff is computed by this script, not by Unity.
        s.rolloffMode = AudioRolloffMode.Custom;
        s.SetCustomCurve(AudioSourceCurveType.CustomRolloff, AnimationCurve.Constant(0f, 1f, 1f));
        s.maxDistance = 1000f;
        return s;
    }

    /// Plays one random variation from the named sound set on both the clean and muffled source.
    /// Call it from code, or from an animation event on this object (function: Play, string: set name).
    public void Play(string setName)
    {
        foreach (var set in sounds)
            if (set.name == setName) { PlaySet(set); return; }
        Debug.LogWarning($"SoundPropagation: no sound set named '{setName}'.", this);
    }

    /// For animation events: plays the footstep sound set.
    public void Footstep() => Play(footstepSound);

    void PlaySet(SoundSet set)
    {
        if (set.clips == null || set.clips.Length == 0) return;

        int i = Random.Range(0, set.clips.Length);
        if (set.avoidRepeat && set.clips.Length > 1 && i == set.lastIndex)
            i = (i + Random.Range(1, set.clips.Length)) % set.clips.Length;
        set.lastIndex = i;

        AudioClip clip = set.clips[i];
        if (clip == null) return;
        float v = Random.Range(set.volumeMin, set.volumeMax);
        float p = Random.Range(set.pitchMin, set.pitchMax);

        // Same clip, volume and pitch on both, so clean and muffled are the same step.
        pathSource.pitch = wallSource.pitch = p;
        pathSource.PlayOneShot(clip, v);
        wallSource.PlayOneShot(clip, v);
    }

    Vector2 lastStepPosition;
    float distanceSinceStep;

    void UpdateFootsteps()
    {
        Vector2 pos = transform.position;
        distanceSinceStep += Vector2.Distance(pos, lastStepPosition);
        lastStepPosition = pos;

        if (distanceSinceStep >= stepDistance)
        {
            distanceSinceStep = 0f;
            Play(footstepSound);
        }
    }

    void Update()
    {
        if (listener == null || ears == null || graph == null) return;
        if (followingCameraExists)
        {
            Debug.Log(ears.position + " Ears position");
            ears.position = followingCamera.transform.position;
        }
        // Applied every frame so they can be tweaked live in the Inspector.
        pathSource.spatialize = wallSource.spatialize = useSpatializer;

        Vector2 L = listener.position;
        Vector2 S = transform.position;
        float k = 1f - Mathf.Exp(-smoothing * Time.deltaTime);

        UpdatePathSource(L, S, k);
        UpdateWallSource(L, S, k);

        // After the routes are updated, so a new step already comes from the right place.
        if (autoFootsteps) UpdateFootsteps();
    }

    // ---------------------------------------------------------------- clean sound

    void UpdatePathSource(Vector2 L, Vector2 S, float k)
    {
        SoundPath? route = null;
        float targetGain = 0f;
        bestPoints.Clear();
        raysReaching = 0;

        lineOfSight = graph.Visible(L, S);
        if (lineOfSight)
        {
            // Clear line: that is always the best route, no need to search.
            float d = Vector2.Distance(L, S);
            if (d < hearingRange)
            {
                route = new SoundPath { arriveFrom = S, length = d, bends = 0 };
                targetGain = 1f - d / hearingRange;
                bestPoints.Add(L);
                bestPoints.Add(S);
            }
        }
        else if (mode == RouteMode.RayBounces)
        {
            if (FindRayRoute(L, S, out SoundPath r, out float gain)) { route = r; targetGain = gain; }
        }
        else
        {
            if (FindCornerRoute(L, S, out SoundPath r, out float gain)) { route = r; targetGain = gain; }
        }

        Vector2 targetDir = smoothDir;
        float targetDist = smoothDist;
        if (route.HasValue)
        {
            SoundPath r = route.Value;
            stepsOnRoute = r.bends;
            // Heard from the direction the route leaves the player.
            Vector2 d = r.arriveFrom - L;
            if (d.sqrMagnitude > 1e-8f) targetDir = d.normalized;
            targetDist = r.length;
        }
        else stepsOnRoute = 0;

        if (!hasPos) { smoothDir = targetDir; smoothDist = targetDist; hasPos = true; }
        // Rotate along the circle around the player instead of cutting through it.
        smoothDir = ((Vector2)Vector3.Slerp(smoothDir, targetDir, k)).normalized;
        if (smoothDir == Vector2.zero) smoothDir = targetDir;
        smoothDist = Mathf.Lerp(smoothDist, targetDist, k);
        smoothGain = Mathf.Lerp(smoothGain, targetGain, k);

        // The speaker floats at a fixed distance around the player, pointing at the sound.
        speakerPosition = L + smoothDir * speakerRadius;
        pathSource.transform.position = PlaceAroundEars(smoothDir * speakerRadius);
        pathSource.volume = smoothGain * volume;
        pathSource.spread = SpreadAt(smoothDist); // distance along the route
    }

    bool FindCornerRoute(Vector2 L, Vector2 S, out SoundPath best, out float gain)
    {
        best = default;
        gain = 0f;
        graph.FindPaths(S, L, hearingRange, paths);
        foreach (var p in paths)
        {
            float v = Mathf.Max(1f - p.length / hearingRange, 0f) * Mathf.Pow(bendLoss, p.bends);
            if (v > gain) { gain = v; best = p; }
        }
        if (gain > 0f)
        {
            bestPoints.Add(L);
            bestPoints.Add(best.arriveFrom);
        }
        return gain > 0f;
    }

    /// Rays in all directions from the player, bouncing off walls. A ray "reaches" this
    /// object if it passes close to it. The loudest one (shortest, fewest bounces) wins;
    /// rays almost as loud are averaged with it so the direction doesn't jitter.
    bool FindRayRoute(Vector2 L, Vector2 S, out SoundPath result, out float gain)
    {
        result = default;
        gain = 0f;

        if (rayVolume == null || rayVolume.Length != rayCount)
        {
            rayVolume = new float[rayCount];
            rayLength = new float[rayCount];
            rayBounces = new int[rayCount];
        }

        float step = 2f * Mathf.PI / rayCount;
        int best = -1;

        for (int i = 0; i < rayCount; i++)
        {
            Vector2 first = new Vector2(Mathf.Cos(i * step), Mathf.Sin(i * step));
            rayVolume[i] = TraceRay(L, first, S, step, out rayLength[i], out rayBounces[i]);
            if (rayVolume[i] > 0f) raysReaching++;
            if (rayVolume[i] > gain)
            {
                gain = rayVolume[i];
                best = i;
                bestPoints.Clear();
                bestPoints.AddRange(rayPoints);
            }
        }

        if (best < 0) return false;

        // Average the directions of every ray nearly as loud as the best one.
        Vector2 dirSum = Vector2.zero;
        for (int i = 0; i < rayCount; i++)
        {
            if (rayVolume[i] < gain * averageThreshold) continue;
            Vector2 d = new Vector2(Mathf.Cos(i * step), Mathf.Sin(i * step));
            dirSum += d * rayVolume[i];
        }
        Vector2 dir = dirSum.sqrMagnitude > 1e-8f
            ? dirSum.normalized
            : new Vector2(Mathf.Cos(best * step), Mathf.Sin(best * step));

        result = new SoundPath { arriveFrom = L + dir, length = rayLength[best], bends = rayBounces[best] };
        return true;
    }

    /// Follows one ray with bounces. Returns its volume at the source (0 = never reached it).
    float TraceRay(Vector2 L, Vector2 dir, Vector2 S, float angleStep, out float length, out int bounces)
    {
        length = 0f;
        bounces = 0;
        rayPoints.Clear();
        rayPoints.Add(L);

        Vector2 o = L, d = dir;
        float travelled = 0f;

        for (int b = 0; b <= maxBounces; b++)
        {
            float remaining = hearingRange - travelled;
            if (remaining <= 0f) break;

            bool hit = CastWall(o, d, remaining, S, out RaycastHit2D h);
            float seg = hit ? h.distance : remaining;

            // Does this stretch of the ray pass close to the source?
            // The "ear" grows with distance so far-away sources aren't missed between rays.
            float t = Mathf.Clamp(Vector2.Dot(S - o, d), 0f, seg);
            float r = Mathf.Max(hitRadius, (travelled + t) * angleStep);
            if ((o + d * t - S).sqrMagnitude <= r * r)
            {
                length = travelled + t;
                bounces = b;
                rayPoints.Add(S);
                return Mathf.Max(1f - length / hearingRange, 0f) * Mathf.Pow(bounceLoss, b);
            }

            if (!hit) break;
            travelled += h.distance;
            rayPoints.Add(h.point);
            o = h.point + h.normal * 0.01f;
            d = Vector2.Reflect(d, h.normal);
        }
        return 0f;
    }

    /// Nearest wall hit along a ray. Colliders containing the ray start or the source
    /// (e.g. the player's or enemy's own collider) are ignored.
    bool CastWall(Vector2 o, Vector2 d, float dist, Vector2 S, out RaycastHit2D nearest)
    {
        nearest = default;
        int n = Physics2D.Raycast(o, d, wallFilter, rayHits, dist);
        float best = float.PositiveInfinity;
        for (int i = 0; i < n; i++)
        {
            Collider2D c = rayHits[i].collider;
            if (rayHits[i].distance >= best) continue;
            if (c.OverlapPoint(o) || c.OverlapPoint(S)) continue;
            best = rayHits[i].distance;
            nearest = rayHits[i];
        }
        return best < float.PositiveInfinity;
    }

    // ---------------------------------------------------------------- muffled sound

    void UpdateWallSource(Vector2 L, Vector2 S, float k)
    {
        int walls = graph.CountBlockers(L, S);
        wallsBetween = walls;

        float target = 0f;
        if (walls > 0)
            target = Mathf.Max(1f - Vector2.Distance(L, S) / hearingRange, 0f) * Mathf.Pow(wallTransmission, walls);

        wallSource.volume = Mathf.Lerp(wallSource.volume, target * volume, k);
        lowPass.cutoffFrequency = muffledCutoff * Mathf.Pow(cutoffPerExtraWall, Mathf.Max(walls - 1, 0));
        wallSource.transform.position = PlaceAroundEars(S - L);
        wallSource.spread = SpreadAt(Vector2.Distance(L, S));
    }

    /// Wide when close, narrow (more directional) when far.
    float SpreadAt(float distance) =>
        Mathf.Lerp(spreadNear, spreadFar, Mathf.Clamp01(distance / Mathf.Max(spreadFarDistance, 0.01f)));

    /// Screen right = the listener's right ear.
    /// Plain panning: screen up stays screen up, so the speaker visibly floats around the player.
    /// With an HRTF spatializer, screen up becomes "in front of" the listener instead of "above the head".
    Vector3 PlaceAroundEars(Vector2 offsetFromPlayer) =>
        ears.position + ears.right * offsetFromPlayer.x
                      + (useSpatializer ? ears.forward : ears.up) * offsetFromPlayer.y;

    // ---------------------------------------------------------------- debug

    void OnDrawGizmos()
    {
        if (!drawGizmos || !Application.isPlaying) return;

        Gizmos.color = Color.yellow;   // the chosen route, with its bounces
        for (int i = 0; i + 1 < bestPoints.Count; i++)
            Gizmos.DrawLine(bestPoints[i], bestPoints[i + 1]);

        if (listener != null)
        {
            Gizmos.color = Color.cyan; // the floating speaker around the player
            Gizmos.DrawLine(listener.position, speakerPosition);
            Gizmos.DrawWireSphere(speakerPosition, 0.3f);
        }
    }
}
