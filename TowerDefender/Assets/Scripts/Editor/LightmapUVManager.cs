using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// Dockable window (Tools > Lightmap UV Manager) that lists the model files behind the meshes
// in the open scene(s) or under one parent, and turns their importer's "Generate Lightmap UVs"
// on or off in bulk. Each model file is listed once, however many objects use its meshes.
public class LightmapUVManager : EditorWindow
{
    private enum Source { OpenScenes, Parent }
    private enum Filter { All, GenerateOff, MissingUV2 }

    // One model file (FBX, OBJ, ...) and everything in the scan that uses it
    private class ModelEntry
    {
        public string Path;
        public string Name;
        public ModelImporter Importer;
        public bool ReadOnly;
        public readonly HashSet<Mesh> Meshes = new HashSet<Mesh>();
        public readonly List<GameObject> Objects = new List<GameObject>();
        public int MeshesWithUV2;

        public bool Generate => Importer.generateSecondaryUV;
        public bool AllHaveUV2 => MeshesWithUV2 == Meshes.Count;
    }

    // A mesh that doesn't come from a model importer (ProBuilder, .asset, built-in primitives)
    private class OtherMesh
    {
        public Mesh Mesh;
        public string Reason;
        public bool HasUV2;
        public readonly List<GameObject> Objects = new List<GameObject>();
    }

    [SerializeField] private Source _source = Source.OpenScenes;
    [SerializeField] private Transform _parent;
    [SerializeField] private bool _onlyContributeGI = true;
    [SerializeField] private bool _includeInactive = true;
    [SerializeField] private Filter _filter = Filter.All;
    [SerializeField] private string _search = "";

    private readonly List<ModelEntry> _models = new List<ModelEntry>();
    private readonly List<OtherMesh> _others = new List<OtherMesh>();
    private int _rendererCount;
    private bool _scanned;
    private bool _showOthers;
    private Vector2 _scroll;

    [MenuItem("Tools/Lightmap UV Manager")]
    public static void Open()
    {
        LightmapUVManager window = GetWindow<LightmapUVManager>();
        window.titleContent = new GUIContent("Lightmap UVs");
        window.minSize = new Vector2(460, 300);
        window.Show();
    }

    #region Scan
    private void Scan()
    {
        _models.Clear();
        _others.Clear();
        _rendererCount = 0;

        var byPath = new Dictionary<string, ModelEntry>();
        var otherByMesh = new Dictionary<Mesh, OtherMesh>();

        foreach (MeshRenderer renderer in CollectRenderers())
        {
            if (!renderer.TryGetComponent(out MeshFilter filter) || filter.sharedMesh == null) continue;
            GameObject go = renderer.gameObject;
            if (_onlyContributeGI && !GameObjectUtility.GetStaticEditorFlags(go).HasFlag(StaticEditorFlags.ContributeGI))
                continue;

            _rendererCount++;
            Mesh mesh = filter.sharedMesh;
            string path = AssetDatabase.GetAssetPath(mesh);

            if (AssetImporter.GetAtPath(path) is ModelImporter importer)
            {
                if (!byPath.TryGetValue(path, out ModelEntry entry))
                {
                    entry = new ModelEntry
                    {
                        Path = path,
                        Name = System.IO.Path.GetFileName(path),
                        Importer = importer,
                        ReadOnly = IsReadOnly(path),
                    };
                    byPath[path] = entry;
                }
                if (entry.Meshes.Add(mesh) && HasUV2(mesh))
                    entry.MeshesWithUV2++;
                entry.Objects.Add(go);
                continue;
            }

            if (!otherByMesh.TryGetValue(mesh, out OtherMesh other))
            {
                other = new OtherMesh { Mesh = mesh, Reason = DescribeNonModel(path), HasUV2 = HasUV2(mesh) };
                otherByMesh[mesh] = other;
            }
            other.Objects.Add(go);
        }

        _models.AddRange(byPath.Values.OrderBy(m => m.Generate).ThenBy(m => m.Name));
        _others.AddRange(otherByMesh.Values.OrderBy(o => o.HasUV2).ThenBy(o => o.Mesh.name));
        _scanned = true;
    }

    private IEnumerable<MeshRenderer> CollectRenderers()
    {
        if (_source == Source.Parent)
        {
            if (_parent == null) yield break;
            foreach (MeshRenderer r in _parent.GetComponentsInChildren<MeshRenderer>(_includeInactive))
                yield return r;
            yield break;
        }

        // In prefab mode, scan the prefab being edited instead of the scenes behind it
        PrefabStage stage = PrefabStageUtility.GetCurrentPrefabStage();
        if (stage != null)
        {
            foreach (MeshRenderer r in stage.prefabContentsRoot.GetComponentsInChildren<MeshRenderer>(_includeInactive))
                yield return r;
            yield break;
        }

        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if (!scene.isLoaded) continue;
            foreach (GameObject root in scene.GetRootGameObjects())
                foreach (MeshRenderer r in root.GetComponentsInChildren<MeshRenderer>(_includeInactive))
                    yield return r;
        }
    }

    // Works on non-readable meshes too, unlike reading mesh.uv2
    private static bool HasUV2(Mesh mesh) => mesh.HasVertexAttribute(VertexAttribute.TexCoord1);

    // Models inside immutable packages (registry/git) can't have their import settings saved
    private static bool IsReadOnly(string path)
    {
        if (!path.StartsWith("Packages/")) return false;
        var info = UnityEditor.PackageManager.PackageInfo.FindForAssetPath(path);
        return info == null
            || (info.source != UnityEditor.PackageManager.PackageSource.Embedded
                && info.source != UnityEditor.PackageManager.PackageSource.Local);
    }

    private static string DescribeNonModel(string path)
    {
        if (string.IsNullOrEmpty(path)) return "Saved in the scene (e.g. ProBuilder): use its own UV2 tool";
        if (path.StartsWith("Library/")) return "Built-in mesh: has no lightmap UVs; replace it or use a model";
        if (path.EndsWith(".asset")) return "Mesh asset: not imported, so no import setting";
        return "Not a model file";
    }
    #endregion

    #region Apply
    // Dialogs, reimports and rescans can't run in the middle of drawing the window
    // (the list being drawn would change under it), so buttons queue them for right after
    private void Later(System.Action action)
    {
        EditorApplication.delayCall += () =>
        {
            if (this == null) return;
            action();
            Repaint();
        };
    }

    private void SetGenerate(IEnumerable<ModelEntry> entries, bool on)
    {
        List<ModelEntry> changes = entries.Where(e => !e.ReadOnly && e.Generate != on).ToList();
        if (changes.Count == 0)
        {
            ShowNotification(new GUIContent("Nothing to change"));
            return;
        }

        string action = on ? "Turn ON" : "Turn OFF";
        if (!EditorUtility.DisplayDialog("Generate Lightmap UVs",
                $"{action} 'Generate Lightmap UVs' on {changes.Count} model file(s)?\n\n" +
                "They will be reimported. Lightmaps baked with the old UVs will need a rebake." +
                (on ? "" : "\n\nModels without their own UV2 will be left with no lightmap UVs."),
                action, "Cancel"))
            return;

        // Batched so Unity reimports everything in one pass instead of once per model
        AssetDatabase.StartAssetEditing();
        try
        {
            foreach (ModelEntry entry in changes)
            {
                entry.Importer.generateSecondaryUV = on;
                entry.Importer.SaveAndReimport();
            }
        }
        finally
        {
            AssetDatabase.StopAssetEditing();
        }

        Debug.Log($"Lightmap UV Manager: {action.ToLower()} on {changes.Count} model(s):\n" +
                  string.Join("\n", changes.Select(c => c.Path)));
        Scan();
    }
    #endregion

    #region GUI
    private void OnGUI()
    {
        DrawSourceOptions();
        if (!_scanned)
        {
            EditorGUILayout.HelpBox("Choose what to scan, then press Scan.", MessageType.Info);
            return;
        }

        DrawSummaryAndBulkButtons();
        DrawFilterBar();

        _scroll = EditorGUILayout.BeginScrollView(_scroll);
        foreach (ModelEntry entry in VisibleModels().ToList())
            DrawModelRow(entry);
        DrawOtherMeshes();
        EditorGUILayout.EndScrollView();
    }

    private void DrawSourceOptions()
    {
        using (new EditorGUILayout.VerticalScope(EditorStyles.helpBox))
        {
            _source = (Source)GUILayout.Toolbar((int)_source, new[] { "Open Scenes", "Under Parent" });
            if (_source == Source.Parent)
                _parent = (Transform)EditorGUILayout.ObjectField("Parent", _parent, typeof(Transform), true);

            _onlyContributeGI = EditorGUILayout.ToggleLeft(
                new GUIContent("Only 'Contribute GI' static objects",
                    "Bakery only bakes these, so other objects don't need lightmap UVs"), _onlyContributeGI);
            _includeInactive = EditorGUILayout.ToggleLeft("Include inactive objects", _includeInactive);

            using (new EditorGUI.DisabledScope(_source == Source.Parent && _parent == null))
                if (GUILayout.Button("Scan", GUILayout.Height(24)))
                    Later(Scan);
        }
    }

    private void DrawSummaryAndBulkButtons()
    {
        int off = _models.Count(m => !m.Generate);
        int missing = _models.Count(m => !m.Generate && !m.AllHaveUV2);
        int meshCount = _models.Sum(m => m.Meshes.Count) + _others.Count;

        EditorGUILayout.LabelField(
            $"{_models.Count} model file(s) · {meshCount} unique mesh(es) · {_rendererCount} renderer(s)",
            EditorStyles.boldLabel);
        EditorGUILayout.LabelField(
            $"Generate off: {off}   ·   Off and missing UV2: {missing}   ·   Not from a model: {_others.Count}");

        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button(new GUIContent("Turn ON where UV2 missing",
                    "Only models that have no UV2 of their own; keeps hand-made lightmap UVs")))
            {
                List<ModelEntry> targets = _models.Where(m => !m.AllHaveUV2).ToList();
                Later(() => SetGenerate(targets, true));
            }
            if (GUILayout.Button("Turn ON (all listed)"))
            {
                List<ModelEntry> targets = VisibleModels().ToList();
                Later(() => SetGenerate(targets, true));
            }
            if (GUILayout.Button("Turn OFF (all listed)"))
            {
                List<ModelEntry> targets = VisibleModels().ToList();
                Later(() => SetGenerate(targets, false));
            }
        }
    }

    private void DrawFilterBar()
    {
        using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
        {
            _filter = (Filter)EditorGUILayout.EnumPopup(_filter, EditorStyles.toolbarPopup, GUILayout.Width(110));
            _search = EditorGUILayout.TextField(_search, EditorStyles.toolbarSearchField);
        }
    }

    private IEnumerable<ModelEntry> VisibleModels()
    {
        foreach (ModelEntry m in _models)
        {
            if (_filter == Filter.GenerateOff && m.Generate) continue;
            if (_filter == Filter.MissingUV2 && (m.Generate || m.AllHaveUV2)) continue;
            if (!string.IsNullOrEmpty(_search) &&
                m.Path.IndexOf(_search, System.StringComparison.OrdinalIgnoreCase) < 0) continue;
            yield return m;
        }
    }

    private void DrawModelRow(ModelEntry entry)
    {
        using (new EditorGUILayout.HorizontalScope(EditorStyles.helpBox))
        {
            using (new EditorGUI.DisabledScope(entry.ReadOnly))
            {
                bool on = EditorGUILayout.Toggle(entry.Generate, GUILayout.Width(18));
                if (on != entry.Generate)
                    Later(() => SetGenerate(new[] { entry }, on));
            }

            if (GUILayout.Button(new GUIContent(entry.Name, entry.Path), EditorStyles.label, GUILayout.MinWidth(120)))
                EditorGUIUtility.PingObject(AssetDatabase.LoadMainAssetAtPath(entry.Path));

            GUILayout.FlexibleSpace();
            GUILayout.Label(UV2Label(entry), GUILayout.Width(95));
            GUILayout.Label($"{entry.Meshes.Count} mesh · {entry.Objects.Count} obj", GUILayout.Width(110));
            if (GUILayout.Button("Select", EditorStyles.miniButton, GUILayout.Width(50)))
                Selection.objects = entry.Objects.Where(o => o != null).ToArray();
        }
    }

    private static GUIContent UV2Label(ModelEntry entry)
    {
        if (entry.ReadOnly) return new GUIContent("read-only", "Inside an immutable package");
        if (entry.Generate) return new GUIContent("generated", "Unity creates the lightmap UVs on import");
        if (entry.AllHaveUV2) return new GUIContent("own UV2", "The model has its own UV2; Bakery can use it as is");
        if (entry.MeshesWithUV2 > 0) return new GUIContent($"UV2 {entry.MeshesWithUV2}/{entry.Meshes.Count}", "Some meshes lack UV2");
        return new GUIContent("NO UV2", "Bakery can't lightmap this without lightmap UVs");
    }

    private void DrawOtherMeshes()
    {
        if (_others.Count == 0) return;
        _showOthers = EditorGUILayout.Foldout(_showOthers,
            $"Meshes not from a model file ({_others.Count}): no import setting to change", true);
        if (!_showOthers) return;

        foreach (OtherMesh other in _others)
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.helpBox))
            {
                GUILayout.Label(new GUIContent(other.Mesh.name, other.Reason), GUILayout.MinWidth(120));
                GUILayout.FlexibleSpace();
                GUILayout.Label(other.HasUV2 ? "has UV2" : "NO UV2", GUILayout.Width(70));
                GUILayout.Label($"{other.Objects.Count} obj", GUILayout.Width(45));
                if (GUILayout.Button("Select", EditorStyles.miniButton, GUILayout.Width(50)))
                    Selection.objects = other.Objects.Where(o => o != null).ToArray();
            }
        }
    }
    #endregion
}
