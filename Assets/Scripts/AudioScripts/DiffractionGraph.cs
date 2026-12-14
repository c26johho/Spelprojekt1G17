using System.Collections.Generic;
using UnityEngine;

/// One way the sound can reach the listener.
public struct SoundPath
{
    public Vector2 arriveFrom; // the point the listener hears it from (last corner, or the source itself)
    public float length;       // total travelled distance
    public int bends;          // number of corners the sound went around
}

/// Graph of wall corners that sound can bend around (diffraction, Davari & Verbrugge 2021).
/// Put ONE of these in the scene. It reads every BoxCollider2D, PolygonCollider2D and
/// CompositeCollider2D (e.g. a tilemap) on the wall layer when the scene starts.
[DefaultExecutionOrder(-100)]
public class DiffractionGraph : MonoBehaviour
{
    [Tooltip("The layer(s) your wall colliders are on.")]
    public LayerMask wallMask;

    [Tooltip("How far outside each wall corner the path nodes are placed.")]
    public float cornerOffset = 0.1f;

    public bool drawGizmos = true;

    readonly List<Vector2> nodes = new List<Vector2>();
    readonly List<List<(int to, float cost)>> edges = new List<List<(int to, float cost)>>();
    float[] dist;
    int[] bendCount;
    int[] prev;   // previous corner on the shortest route, -1 = the source
    bool[] done;
    ContactFilter2D wallFilter;
    readonly RaycastHit2D[] hitBuffer = new RaycastHit2D[32];

    public int NodeCount => nodes.Count;

    void Awake() => Rebuild();

    /// Call this again if walls are added, removed or moved at runtime.
    [ContextMenu("Rebuild")]
    public void Rebuild()
    {
        wallFilter = new ContactFilter2D();
        wallFilter.SetLayerMask(wallMask);
        wallFilter.useTriggers = false;

        nodes.Clear();
        var pts = new List<Vector2>();

        foreach (var box in FindObjectsByType<BoxCollider2D>(FindObjectsSortMode.None))
        {
            if (!IsWall(box)) continue;
            Transform t = box.transform;
            Vector2 h = box.size * 0.5f;
            pts.Clear();
            pts.Add(t.TransformPoint(box.offset + new Vector2(-h.x, -h.y)));
            pts.Add(t.TransformPoint(box.offset + new Vector2( h.x, -h.y)));
            pts.Add(t.TransformPoint(box.offset + new Vector2( h.x,  h.y)));
            pts.Add(t.TransformPoint(box.offset + new Vector2(-h.x,  h.y)));
            AddCorners(pts);
        }

        foreach (var poly in FindObjectsByType<PolygonCollider2D>(FindObjectsSortMode.None))
        {
            if (!IsWall(poly)) continue;
            for (int p = 0; p < poly.pathCount; p++)
            {
                pts.Clear();
                foreach (Vector2 v in poly.GetPath(p))
                    pts.Add(poly.transform.TransformPoint(v + poly.offset));
                AddCorners(pts);
            }
        }

        var local = new List<Vector2>();
        foreach (var comp in FindObjectsByType<CompositeCollider2D>(FindObjectsSortMode.None))
        {
            if (!IsWall(comp)) continue;
            for (int p = 0; p < comp.pathCount; p++)
            {
                local.Clear();
                comp.GetPath(p, local);
                pts.Clear();
                foreach (Vector2 v in local) pts.Add(comp.transform.TransformPoint(v));
                AddCorners(pts);
            }
        }

        BuildEdges();

        if (nodes.Count == 0)
            Debug.LogWarning("DiffractionGraph: found 0 wall corners. Check that Wall Mask is set to your wall layer.", this);
        else
            Debug.Log($"DiffractionGraph: {nodes.Count} wall corners.", this);
    }

    bool IsWall(Collider2D c)
    {
        if (!c.enabled || c.isTrigger) return false;
        if ((wallMask.value & (1 << c.gameObject.layer)) == 0) return false;
        // Characters and other moving things are not walls, even if they share the layer.
        if (c.attachedRigidbody != null && c.attachedRigidbody.bodyType != RigidbodyType2D.Static) return false;
        // Colliders merged into a composite are handled through the composite itself.
        return c is CompositeCollider2D || c.composite == null;
    }

    void AddCorners(List<Vector2> outline)
    {
        int n = outline.Count;
        for (int i = 0; i < n; i++)
        {
            Vector2 prev = outline[(i - 1 + n) % n];
            Vector2 p = outline[i];
            Vector2 next = outline[(i + 1) % n];

            // Points away from the wall at a convex corner, whatever the winding order.
            Vector2 outward = (p - prev).normalized - (next - p).normalized;
            if (outward.sqrMagnitude < 1e-4f) continue; // straight edge, not a corner

            Vector2 node = p + outward.normalized * cornerOffset;
            // Skips inward corners and corners buried inside another wall.
            if (Physics2D.OverlapPoint(node, wallMask)) continue;
            nodes.Add(node);
        }
    }

    void BuildEdges()
    {
        int n = nodes.Count;
        edges.Clear();
        for (int i = 0; i < n; i++) edges.Add(new List<(int to, float cost)>());

        for (int i = 0; i < n; i++)
            for (int j = i + 1; j < n; j++)
                if (Visible(nodes[i], nodes[j]))
                {
                    float d = Vector2.Distance(nodes[i], nodes[j]);
                    edges[i].Add((j, d));
                    edges[j].Add((i, d));
                }

        dist = new float[n];
        bendCount = new int[n];
        prev = new int[n];
        done = new bool[n];
    }

    public bool Visible(Vector2 a, Vector2 b) => CountBlockers(a, b) == 0;

    /// Number of wall colliders between a and b. Colliders that contain a or b
    /// (e.g. the player's or the enemy's own collider) are ignored.
    public int CountBlockers(Vector2 a, Vector2 b)
    {
        int hits = Physics2D.Linecast(a, b, wallFilter, hitBuffer);
        int count = 0;
        for (int i = 0; i < hits; i++)
        {
            Collider2D c = hitBuffer[i].collider;
            if (c.OverlapPoint(a) || c.OverlapPoint(b)) continue;
            count++;
        }
        return count;
    }

    /// Fills `results` with every route from src to lis shorter than maxLength,
    /// one per last corner (plus the direct line if there is one).
    public void FindPaths(Vector2 src, Vector2 lis, float maxLength, List<SoundPath> results)
    {
        results.Clear();

        float direct = Vector2.Distance(src, lis);
        if (direct < maxLength && Visible(src, lis))
            results.Add(new SoundPath { arriveFrom = src, length = direct, bends = 0 });

        int n = nodes.Count;
        for (int i = 0; i < n; i++)
        {
            done[i] = false;
            bendCount[i] = 1;
            prev[i] = -1;
            float d = Vector2.Distance(src, nodes[i]);
            dist[i] = d < maxLength && Visible(src, nodes[i]) ? d : float.PositiveInfinity;
        }

        while (true)
        {
            int u = -1;
            float du = float.PositiveInfinity;
            for (int i = 0; i < n; i++)
                if (!done[i] && dist[i] < du) { du = dist[i]; u = i; }
            if (u < 0 || du >= maxLength) break; // everything left is out of hearing range
            done[u] = true;

            float toListener = Vector2.Distance(nodes[u], lis);
            if (du + toListener < maxLength && Visible(nodes[u], lis))
            {
                // A corner only bends sound into its shadow (paper, fig. 1): if the listener can
                // already see the point before this corner, the route is just a pointless detour.
                Vector2 before = prev[u] < 0 ? src : nodes[prev[u]];
                if (!Visible(before, lis))
                    results.Add(new SoundPath { arriveFrom = nodes[u], length = du + toListener, bends = bendCount[u] });
            }

            foreach (var (v, c) in edges[u])
            {
                float nd = du + c;
                if (!done[v] && nd < dist[v])
                {
                    dist[v] = nd;
                    bendCount[v] = bendCount[u] + 1;
                    prev[v] = u;
                }
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (!drawGizmos) return;
        Gizmos.color = new Color(1f, 0f, 1f, 0.25f);
        for (int i = 0; i < edges.Count; i++)
            foreach (var (j, _) in edges[i])
                if (j > i) Gizmos.DrawLine(nodes[i], nodes[j]);
        Gizmos.color = Color.magenta;
        foreach (var p in nodes) Gizmos.DrawSphere(p, 0.08f);
    }
}
