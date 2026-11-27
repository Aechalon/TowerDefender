using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using Pathfinding;
using UnityEditor;
#endif

// Holds a few routes from the mob spawn to the castle, baked in the editor from the
// scanned A* graph. At runtime mobs just follow these waypoints (see MobMovement),
// so no path requests are made while playing. A* is only touched while baking (editor),
// so with Path Data assigned the A* object can be EditorOnly or removed after baking.
// Keep this component on its own GameObject, not on the A* object.
public class MobPathManager : MonoBehaviour
{
    [System.Serializable]
    public class MobPath
    {
        public Vector3[] Points;
    }

   
    public static MobPathManager Instance { get; private set; }

    [Header("Endpoints")]
    public Transform SpawnPoint;
    public Transform Destination;

    [Header("Generation")]
    [Range(2, 5)] public int NumberOfPaths = 3;
    [Tooltip("Nodes within this distance of an earlier route cost more, pushing the next route elsewhere")]
    public float SpreadRadius = 3f;
    [Tooltip("Extra cost multiplier added to nodes near earlier routes")]
    public float SpreadPenalty = 4f;
    [Tooltip("How far a simplified route may cut across the original node chain")]
    public float SimplifyTolerance = .5f;

    [Header("Farthest Path")]
    [Tooltip("Also bake a detour through the walkable node farthest from the spawn-castle line")]
    public bool GenerateFarthestPath = true;
    [Tooltip("Chance (0-1) that a spawned mob takes the farthest path instead of a normal one")]
    [Range(0, 1)] public float FarthestPathChance = .25f;

    // Zones made before NoPathZone existed; the inspector converts them to NoPathZone components
    [SerializeField, HideInInspector] private List<Transform> ExcludedAreas = new List<Transform>();

    [Header("Storage")]
    [Tooltip("Asset the baked paths are saved into and read from. Leave empty to keep them on this component.")]
    public MobPathData PathData;

    [Header("Gizmos")]
    public bool ShowPaths = true;

    [SerializeField] private List<MobPath> _paths = new List<MobPath>();
    [SerializeField] private MobPath _farthestPath = new MobPath();

    // Where paths live: the asset when assigned, otherwise this component
    private List<MobPath> Paths => PathData != null ? PathData.Paths : _paths;
    private MobPath FarthestRoute
    {
        get => PathData != null ? PathData.FarthestPath : _farthestPath;
        set { if (PathData != null) PathData.FarthestPath = value; else _farthestPath = value; }
    }

    public int PathCount => Paths.Count;
    public bool HasFarthestPath => FarthestRoute != null && FarthestRoute.Points != null && FarthestRoute.Points.Length > 0;

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // Some mobs (FarthestPathChance) take the long detour, the rest pick a normal route
    public Vector3[] GetRandomPath()
    {
        List<MobPath> paths = Paths;
        if (HasFarthestPath && (paths.Count == 0 || Random.value < FarthestPathChance))
            return FarthestRoute.Points;
        if (paths.Count == 0) return null;
        return paths[Random.Range(0, paths.Count)].Points;
    }

    private void Reset()
    {
        Castle castle = FindFirstObjectByType<Castle>();
        if (castle != null) Destination = castle.transform;
        LevelSpawner spawner = FindFirstObjectByType<LevelSpawner>();
        if (spawner != null) SpawnPoint = spawner.SpawnPoint;
    }

    private void OnDrawGizmos()
    {
        if (!ShowPaths) return;
        List<MobPath> paths = Paths;
        for (int p = 0; p < paths.Count; p++)
        {
            Vector3[] points = paths[p].Points;
            if (points == null || points.Length == 0) continue;

            Gizmos.color = Color.HSVToRGB((float)p / paths.Count, .8f, 1f);
            for (int i = 0; i < points.Length; i++)
            {
                Gizmos.DrawSphere(points[i], .2f);
                if (i > 0) Gizmos.DrawLine(points[i - 1], points[i]);
            }
        }

        if (HasFarthestPath)
        {
            Vector3[] points = FarthestRoute.Points;
            Gizmos.color = Color.white;
            for (int i = 0; i < points.Length; i++)
            {
                Gizmos.DrawWireSphere(points[i], .25f);
                if (i > 0) Gizmos.DrawLine(points[i - 1], points[i]);
            }
        }
    }

#if UNITY_EDITOR
    [ContextMenu("Generate Paths")]
    public void GeneratePaths()
    {
        if (SpawnPoint == null || Destination == null)
        {
            Debug.LogError("MobPathManager: assign SpawnPoint and Destination first.", this);
            return;
        }

        // The A* object may be disabled (it's only needed for baking), so include inactive ones
        AstarPath astar = GetComponent<AstarPath>();
        if (astar == null) astar = FindFirstObjectByType<AstarPath>(FindObjectsInactive.Include);
        if (astar == null)
        {
            Debug.LogError("MobPathManager: no AstarPath found in the scene.", this);
            return;
        }

        // Switch it on just for the bake, then put it back the way it was
        GameObject astarObject = astar.gameObject;
        bool wasActive = astarObject.activeSelf;
        bool wasEnabled = astar.enabled;
        try
        {
            astarObject.SetActive(true);
            astar.enabled = true;
            BakeFrom(astar);
        }
        finally
        {
            astar.enabled = wasEnabled;
            astarObject.SetActive(wasActive);
        }
    }

    private void BakeFrom(AstarPath astar)
    {
        astar.Scan();

        // Flatten the graph into arrays so the search doesn't touch A* internals.
        // Nodes inside a No-Path Zone are left out, so no route (or detour target) can use them.
        NoPathZone[] zones = SceneZones();
        List<GraphNode> nodes = new List<GraphNode>();
        int excluded = 0;
        foreach (NavGraph graph in astar.data.graphs)
            if (graph != null)
                graph.GetNodes(node =>
                {
                    if (!node.Walkable) return;
                    if (IsExcluded(zones, (Vector3)node.position)) { excluded++; return; }
                    nodes.Add(node);
                });
        if (nodes.Count == 0)
        {
            Debug.LogError("MobPathManager: the A* graph has no walkable nodes outside the No-Path Zones.", this);
            return;
        }
        if (excluded > 0)
            Debug.Log($"MobPathManager: skipped {excluded} node(s) inside {zones.Length} No-Path Zone(s).", this);

        Dictionary<GraphNode, int> indexOf = new Dictionary<GraphNode, int>(nodes.Count);
        Vector3[] positions = new Vector3[nodes.Count];
        for (int i = 0; i < nodes.Count; i++)
        {
            indexOf[nodes[i]] = i;
            positions[i] = (Vector3)nodes[i].position;
        }
        List<int>[] neighbours = new List<int>[nodes.Count];
        for (int i = 0; i < nodes.Count; i++)
        {
            List<int> list = new List<int>();
            nodes[i].GetConnections(other =>
            {
                if (indexOf.TryGetValue(other, out int j)) list.Add(j);
            });
            neighbours[i] = list;
        }

        int start = Nearest(positions, SpawnPoint.position);
        int goal = Nearest(positions, Destination.position);
        float[] extraCost = new float[nodes.Count];
        List<List<int>> found = new List<List<int>>();

        // Each finished route makes nearby nodes pricier, so the next search picks another way.
        // Near-duplicates are dropped and the loop gives up after a few attempts.
        for (int attempt = 0; attempt < NumberOfPaths * 3 && found.Count < NumberOfPaths; attempt++)
        {
            List<int> route = FindRoute(start, goal, positions, neighbours, extraCost);
            if (route == null)
            {
                Debug.LogError("MobPathManager: no route between SpawnPoint and Destination on the A* graph.", this);
                return;
            }

            if (!IsDuplicate(route, found))
                found.Add(route);
            PenaliseAround(route, positions, neighbours, extraCost);
        }

        RecordStorage("Generate Mob Paths");
        Paths.Clear();
        foreach (List<int> route in found)
            Paths.Add(new MobPath { Points = Simplify(route, positions) });

        FarthestRoute = new MobPath();
        if (GenerateFarthestPath)
        {
            List<int> far = FindFarthestRoute(start, goal, positions, neighbours, found);
            if (far != null)
                FarthestRoute.Points = Simplify(far, positions);
            else
                Debug.LogWarning("MobPathManager: could not build a farthest path.", this);
        }
        SaveStorage();

        string where = PathData != null ? $" into {AssetDatabase.GetAssetPath(PathData)}" : "";
        Debug.Log($"MobPathManager: generated {Paths.Count} path(s){(HasFarthestPath ? " + farthest path" : "")}{where}.", this);
    }

    [ContextMenu("Clear Paths")]
    public void ClearPaths()
    {
        RecordStorage("Clear Mob Paths");
        Paths.Clear();
        FarthestRoute = new MobPath();
        SaveStorage();
    }

    // Every active NoPathZone in this manager's scene, wherever it sits in the hierarchy
    private NoPathZone[] SceneZones()
    {
        List<NoPathZone> zones = new List<NoPathZone>();
        foreach (NoPathZone zone in FindObjectsByType<NoPathZone>(FindObjectsSortMode.None))
            if (zone.gameObject.scene == gameObject.scene)
                zones.Add(zone);
        return zones.ToArray();
    }

    private static bool IsExcluded(NoPathZone[] zones, Vector3 point)
    {
        foreach (NoPathZone zone in zones)
            if (zone.Contains(point))
                return true;
        return false;
    }

    // Adds a child zone and selects it for moving/scaling into place
    public void AddExcludedArea()
    {
        GameObject zone = new GameObject($"NoPathZone {SceneZones().Length + 1}", typeof(NoPathZone));
        Undo.RegisterCreatedObjectUndo(zone, "Add No-Path Zone");
        zone.transform.SetParent(transform, false);
        // Start near the castle, where walled-off gaps usually are
        zone.transform.position = Destination != null ? Destination.position : transform.position;
        zone.transform.localScale = new Vector3(4, 4, 4);
        Selection.activeGameObject = zone;
    }

    // Zones made with the first version of the button were plain transforms in a list;
    // give them the NoPathZone component so they (and their duplicates) are found like the rest
    public void UpgradeLegacyZones()
    {
        if (ExcludedAreas.Count == 0) return;
        foreach (Transform area in ExcludedAreas)
            if (area != null && !area.TryGetComponent(out NoPathZone _))
                Undo.AddComponent<NoPathZone>(area.gameObject);
        Undo.RecordObject(this, "Upgrade No-Path Zones");
        ExcludedAreas.Clear();
        EditorUtility.SetDirty(this);
    }

    // Creates a MobPathData asset, copies the paths already on this component into it and assigns it
    public void CreatePathAsset()
    {
        string path = EditorUtility.SaveFilePanelInProject("Save Mob Paths", $"MobPaths_{gameObject.scene.name}", "asset",
            "Choose where to save the baked mob paths");
        if (string.IsNullOrEmpty(path)) return;

        MobPathData data = ScriptableObject.CreateInstance<MobPathData>();
        foreach (MobPath p in _paths)
            data.Paths.Add(new MobPath { Points = (Vector3[])p.Points?.Clone() });
        data.FarthestPath = new MobPath { Points = (Vector3[])_farthestPath?.Points?.Clone() };
        AssetDatabase.CreateAsset(data, path);
        AssetDatabase.SaveAssets();

        Undo.RecordObject(this, "Assign Mob Path Data");
        PathData = data;
        // The asset is now the source of truth; drop the scene copy so it can't go stale
        _paths.Clear();
        _farthestPath = new MobPath();
        EditorUtility.SetDirty(this);
        Debug.Log($"MobPathManager: saved {data.Paths.Count} path(s) to {path}.", this);
    }

    private void RecordStorage(string undoName)
    {
        if (PathData != null) Undo.RecordObject(PathData, undoName);
        else Undo.RecordObject(this, undoName);
    }

    private void SaveStorage()
    {
        if (PathData != null)
        {
            EditorUtility.SetDirty(PathData);
            AssetDatabase.SaveAssetIfDirty(PathData);
        }
        else EditorUtility.SetDirty(this);
    }

    // Spawn -> the walkable spot farthest (by walking distance) from every baked route -> castle.
    // This sends the detour down the corridor the normal routes ignore. Candidates must be
    // reachable from the spawn and lie between spawn and castle along their axis, so mobs
    // aren't sent behind the spawn or past the castle.
    private List<int> FindFarthestRoute(int start, int goal, Vector3[] positions, List<int>[] neighbours, List<List<int>> routes)
    {
        Vector3 a = positions[start];
        Vector3 ab = positions[goal] - a;
        if (ab.sqrMagnitude < .0001f) return null;

        List<int> routeNodes = new List<int>();
        foreach (List<int> route in routes) routeNodes.AddRange(route);
        float[] fromRoutes = WalkingDistance(routeNodes, positions, neighbours, float.MaxValue);
        float[] fromStart = WalkingDistance(new List<int> { start }, positions, neighbours, float.MaxValue);

        bool[] allowed = new bool[positions.Length];
        for (int i = 0; i < positions.Length; i++)
        {
            float t = Vector3.Dot(positions[i] - a, ab) / ab.sqrMagnitude;
            allowed[i] = t >= 0 && t <= 1 && fromStart[i] < float.MaxValue && fromRoutes[i] < float.MaxValue;
        }

        int via = Farthest(fromRoutes, allowed);
        if (via < 0 || fromRoutes[via] <= SpreadRadius)
        {
            Debug.Log("MobPathManager: every corridor is already covered, no farthest path needed.", this);
            return null;
        }

        float[] extraCost = new float[positions.Length];
        List<int> toVia = FindRoute(start, via, positions, neighbours, extraCost);
        if (toVia == null) return null;
        // Discourage walking back the same way if the maze offers another way out
        PenaliseAround(toVia, positions, neighbours, extraCost);
        extraCost[via] = 0;
        List<int> toGoal = FindRoute(via, goal, positions, neighbours, extraCost);
        if (toGoal == null) return null;

        toGoal.RemoveAt(0); // 'via' is already the last node of the first leg
        toVia.AddRange(toGoal);
        return toVia;
    }

    private static int Nearest(Vector3[] positions, Vector3 point)
    {
        int best = 0;
        float bestSqr = float.MaxValue;
        for (int i = 0; i < positions.Length; i++)
        {
            float sqr = (positions[i] - point).sqrMagnitude;
            if (sqr < bestSqr)
            {
                bestSqr = sqr;
                best = i;
            }
        }
        return best;
    }
    // Index of the allowed node with the largest distance; -1 when none is allowed
    private static int Farthest(float[] distance, bool[] allowed)
    {
        int best = -1;
        float bestDistance = -1;
        for (int i = 0; i < distance.Length; i++)
        {
            if (!allowed[i]) continue;
            if (distance[i] > bestDistance)
            {
                bestDistance = distance[i];
                best = i;
            }
        }
        return best;
    }

    // Walking distance along the graph from the nearest source node (Dijkstra), so walls
    // separate corridors properly. Nodes farther than maxDistance stay at float.MaxValue.
    private static float[] WalkingDistance(List<int> sources, Vector3[] positions, List<int>[] neighbours, float maxDistance)
    {
        float[] dist = new float[positions.Length];
        for (int i = 0; i < dist.Length; i++) dist[i] = float.MaxValue;

        SortedSet<(float d, int node)> open = new SortedSet<(float, int)>();
        foreach (int s in sources)
        {
            if (dist[s] == 0) continue;
            dist[s] = 0;
            open.Add((0, s));
        }

        while (open.Count > 0)
        {
            (float d, int current) = open.Min;
            open.Remove(open.Min);

            foreach (int next in neighbours[current])
            {
                float nd = d + Vector3.Distance(positions[current], positions[next]);
                if (nd > maxDistance || nd >= dist[next]) continue;
                if (dist[next] < float.MaxValue) open.Remove((dist[next], next));
                dist[next] = nd;
                open.Add((nd, next));
            }
        }
        return dist;
    }

    private static List<int> FindRoute(int start, int goal, Vector3[] positions, List<int>[] neighbours, float[] extraCost)
    {
        int count = positions.Length;
        float[] g = new float[count];
        int[] parent = new int[count];
        bool[] closed = new bool[count];
        for (int i = 0; i < count; i++)
        {
            g[i] = float.MaxValue;
            parent[i] = -1;
        }

        // Ties on f are broken by node index so SortedSet keeps every entry
        SortedSet<(float f, int node)> open = new SortedSet<(float, int)>();
        g[start] = 0;
        open.Add((Vector3.Distance(positions[start], positions[goal]), start));

        while (open.Count > 0)
        {
            (float _, int current) = open.Min;
            open.Remove(open.Min);
            if (current == goal) break;
            if (closed[current]) continue;
            closed[current] = true;

            foreach (int next in neighbours[current])
            {
                if (closed[next]) continue;
                float cost = g[current] + Vector3.Distance(positions[current], positions[next]) * (1 + extraCost[next]);
                if (cost >= g[next]) continue;

                if (g[next] < float.MaxValue)
                    open.Remove((g[next] + Vector3.Distance(positions[next], positions[goal]), next));
                g[next] = cost;
                parent[next] = current;
                open.Add((cost + Vector3.Distance(positions[next], positions[goal]), next));
            }
        }

        if (parent[goal] == -1 && goal != start) return null;

        List<int> route = new List<int>();
        for (int node = goal; node != -1; node = parent[node])
            route.Add(node);
        route.Reverse();
        return route;
    }

    // Penalises nodes within SpreadRadius *walking* distance of the route. Straight-line
    // distance would leak through maze walls and penalise the neighbouring corridor too,
    // which is exactly the corridor the next route should take.
    private void PenaliseAround(List<int> route, Vector3[] positions, List<int>[] neighbours, float[] extraCost)
    {
        float[] dist = WalkingDistance(route, positions, neighbours, SpreadRadius);
        for (int i = 0; i < positions.Length; i++)
            if (dist[i] <= SpreadRadius)
                extraCost[i] += SpreadPenalty;
    }

    private static bool IsDuplicate(List<int> route, List<List<int>> found)
    {
        HashSet<int> nodes = new HashSet<int>(route);
        foreach (List<int> other in found)
        {
            int shared = 0;
            foreach (int node in other)
                if (nodes.Contains(node)) shared++;
            if (shared > .9f * Mathf.Min(route.Count, other.Count))
                return true;
        }
        return false;
    }

    // Ramer-Douglas-Peucker: keeps only the corners, staying within tolerance of the walkable chain
    private Vector3[] Simplify(List<int> route, Vector3[] positions)
    {
        List<Vector3> chain = new List<Vector3>(route.Count);
        foreach (int node in route)
            chain.Add(positions[node]);
        if (chain.Count < 3) return chain.ToArray();

        bool[] keep = new bool[chain.Count];
        keep[0] = keep[chain.Count - 1] = true;
        SimplifyRange(chain, 0, chain.Count - 1, keep);

        List<Vector3> result = new List<Vector3>();
        for (int i = 0; i < chain.Count; i++)
            if (keep[i]) result.Add(chain[i]);
        return result.ToArray();
    }

    private void SimplifyRange(List<Vector3> chain, int first, int last, bool[] keep)
    {
        if (last - first < 2) return;

        float maxDistance = 0;
        int index = first;
        for (int i = first + 1; i < last; i++)
        {
            float distance = DistanceToSegment(chain[i], chain[first], chain[last]);
            if (distance > maxDistance)
            {
                maxDistance = distance;
                index = i;
            }
        }

        if (maxDistance <= SimplifyTolerance) return;
        keep[index] = true;
        SimplifyRange(chain, first, index, keep);
        SimplifyRange(chain, index, last, keep);
    }

    private static float DistanceToSegment(Vector3 point, Vector3 a, Vector3 b)
    {
        Vector3 ab = b - a;
        float t = ab.sqrMagnitude > 0 ? Mathf.Clamp01(Vector3.Dot(point - a, ab) / ab.sqrMagnitude) : 0;
        return Vector3.Distance(point, a + ab * t);
    }
#endif
}

#if UNITY_EDITOR
[CustomEditor(typeof(MobPathManager))]
public class MobPathManagerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        MobPathManager manager = (MobPathManager)target;
        manager.UpgradeLegacyZones();
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Baked paths", manager.PathCount.ToString());
        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("Generate Paths"))
                manager.GeneratePaths();
            if (GUILayout.Button("Clear"))
                manager.ClearPaths();
        }
        if (GUILayout.Button("Add No-Path Zone"))
            manager.AddExcludedArea();
        EditorGUILayout.HelpBox("No-Path Zones: every object with a NoPathZone component in this scene is used. " +
            "Duplicate one (Ctrl+D) to add more.", MessageType.None);

        if (manager.PathData == null)
        {
            EditorGUILayout.HelpBox("Paths are stored in the scene. Save them to an asset so the A* object isn't needed at runtime.", MessageType.Info);
            if (GUILayout.Button("Create Path Asset"))
                manager.CreatePathAsset();
        }
        else if (manager.GetComponent<AstarPath>() != null)
        {
            EditorGUILayout.HelpBox("This is on the A* object. Move MobPathManager to its own GameObject so the A* object can be removed or tagged EditorOnly.", MessageType.Warning);
        }
    }
}
#endif
