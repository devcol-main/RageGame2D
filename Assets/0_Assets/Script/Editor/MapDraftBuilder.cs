// Sector 1 map draft builder (generated layout, safe to edit).
// Menu: Tools > RageGame > Build Sector 1 Draft
// Everything is created under one root object ("MapDraft_Sector1") and nothing else in the scene is touched.
// Re-running the menu rebuilds that root; Ctrl/Cmd+Z undoes it.
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class MapDraftBuilder
{
    const string RootName = "MapDraft_Sector1";
    const string MeteorPathFormat = "Assets/0_Assets/Prefab/Boundary Meteors/Boundary Meteor 00{0}_1.prefab";
    const string StationPath = "Assets/0_Assets/Prefab/SpaceStation/SpaceStation Group.prefab";
    const string PrefabRoot = "Assets/0_Assets/Prefab";
    const string PickupFolder = "PickUps";

    // Body offset inside "SpaceStation Group" at scale 1 (the SpaceStation script and its rotation pivot live on the body).
    static readonly Vector2 StationBodyOffset = new Vector2(1.14f, -6.41f);

    struct MeteorGroup
    {
        public string name; public bool randomRotation; public Vector2[] points;
        public MeteorGroup(string n, bool r, Vector2[] p) { name = n; randomRotation = r; points = p; }
    }

    struct StationSpec
    {
        public string name; public Vector2 bodyCentre; public float scale, speedLimit, rotateDuration;
        public StationSpec(string n, Vector2 c, float s, float l, float r) { name = n; bodyCentre = c; scale = s; speedLimit = l; rotateDuration = r; }
    }

    static readonly MeteorGroup[] Meteors =
    {
            new MeteorGroup("Wall_Left", false, new[] { new Vector2(-40f, -25f), new Vector2(-40f, -20f), new Vector2(-40f, -15f), new Vector2(-40f, -10f), new Vector2(-40f, -5f), new Vector2(-40f, 0f), new Vector2(-40f, 5f), new Vector2(-40f, 10f), new Vector2(-40f, 15f), new Vector2(-40f, 20f), new Vector2(-40f, 25f), new Vector2(-40f, 30f), new Vector2(-40f, 35f), new Vector2(-40f, 40f), new Vector2(-40f, 45f), new Vector2(-40f, 50f), new Vector2(-40f, 55f) }),
            new MeteorGroup("Wall_Right", false, new[] { new Vector2(45f, -25f), new Vector2(45f, -20f), new Vector2(45f, -15f), new Vector2(45f, -10f), new Vector2(45f, -5f), new Vector2(45f, 0f), new Vector2(45f, 5f), new Vector2(45f, 10f), new Vector2(45f, 15f), new Vector2(45f, 20f), new Vector2(45f, 25f), new Vector2(45f, 30f), new Vector2(45f, 35f), new Vector2(45f, 40f), new Vector2(45f, 45f), new Vector2(45f, 50f), new Vector2(45f, 55f) }),
            new MeteorGroup("Wall_Top", false, new[] { new Vector2(-35f, 55f), new Vector2(-30f, 55f), new Vector2(-25f, 55f), new Vector2(-20f, 55f), new Vector2(-15f, 55f), new Vector2(-10f, 55f), new Vector2(-5f, 55f), new Vector2(0f, 55f), new Vector2(5f, 55f), new Vector2(10f, 55f), new Vector2(15f, 55f), new Vector2(20f, 55f), new Vector2(25f, 55f), new Vector2(30f, 55f), new Vector2(35f, 55f), new Vector2(40f, 55f) }),
            new MeteorGroup("Wall_Inner1_y3", false, new[] { new Vector2(-35f, 3f), new Vector2(-30f, 3f), new Vector2(-25f, 3f), new Vector2(-20f, 3f), new Vector2(-15f, 3f), new Vector2(-10f, 3f), new Vector2(-5f, 3f), new Vector2(0f, 3f), new Vector2(5f, 3f), new Vector2(10f, 3f), new Vector2(15f, 3f), new Vector2(20f, 3f), new Vector2(25f, 3f) }),
            new MeteorGroup("Wall_Inner2_y28", false, new[] { new Vector2(-20f, 28f), new Vector2(-15f, 28f), new Vector2(-10f, 28f), new Vector2(-5f, 28f), new Vector2(0f, 28f), new Vector2(5f, 28f), new Vector2(10f, 28f), new Vector2(15f, 28f), new Vector2(20f, 28f), new Vector2(25f, 28f), new Vector2(30f, 28f), new Vector2(35f, 28f), new Vector2(40f, 28f) }),
            new MeteorGroup("Floaters_LaneA", true, new[] { new Vector2(-26f, -8f), new Vector2(-31f, -15f) }),
            new MeteorGroup("Floaters_LaneB", true, new[] { new Vector2(24f, 9f), new Vector2(17f, 21f), new Vector2(-8f, 8f), new Vector2(-8f, 23f), new Vector2(-18f, 15.5f) }),
            new MeteorGroup("Floaters_LaneC", true, new[] { new Vector2(-12f, 32.5f), new Vector2(-12f, 36.5f), new Vector2(2f, 50.5f), new Vector2(2f, 46.5f), new Vector2(14f, 32.5f), new Vector2(14f, 36.5f), new Vector2(14f, 40.5f) }),
    };

    static readonly StationSpec[] Stations =
    {
            new StationSpec("Station_S1_Checkpoint", new Vector2(8f, 15f), 1.2f, 0.5f, 400f),
            new StationSpec("Station_S2_Goal", new Vector2(30f, 41f), 1.5f, 0.3f, 300f),
    };

    static readonly Vector2[] Coins = { new Vector2(-8f, -18f), new Vector2(-2f, -19f), new Vector2(4f, -19f), new Vector2(10f, -18.5f), new Vector2(16f, -17.5f), new Vector2(22f, -17.5f), new Vector2(28f, -17f), new Vector2(34f, -14f), new Vector2(35f, -6f), new Vector2(35f, -1f), new Vector2(35f, 3f), new Vector2(8f, -1.8f), new Vector2(13f, -2.2f), new Vector2(18f, -3f), new Vector2(-33f, -4f), new Vector2(-34f, -8f), new Vector2(-33f, -12f), new Vector2(34f, 14f), new Vector2(28f, 16f), new Vector2(22f, 15f), new Vector2(17f, 13f), new Vector2(8f, 22.5f), new Vector2(3f, 22f), new Vector2(-3f, 18f), new Vector2(-8f, 15.5f), new Vector2(-18f, 21.7f), new Vector2(-18f, 9.3f), new Vector2(-26f, 15f), new Vector2(-30f, 18f), new Vector2(-30f, 24f), new Vector2(-30f, 30f), new Vector2(-30f, 36f), new Vector2(-24f, 44f), new Vector2(-18f, 46f), new Vector2(-12f, 46f), new Vector2(-5f, 40f), new Vector2(2f, 37.5f), new Vector2(8f, 42f), new Vector2(14f, 47f), new Vector2(20f, 45f), new Vector2(23f, 42.75f) };
    static readonly Vector2[] Fuels = { new Vector2(36f, -10f), new Vector2(-13.5f, 15.5f), new Vector2(2f, 33f) };
    // x, y, rotation Z
    static readonly Vector3[] BouncePads = { new Vector3(-30f, 9f, 0f) };

    [MenuItem("Tools/RageGame/Build Sector 1 Draft")]
    public static void Build()
    {
        var scene = EditorSceneManager.GetActiveScene();
        if (scene.name != "GameScene" &&
            !EditorUtility.DisplayDialog("Map draft", "Active scene is '" + scene.name + "', not GameScene. Build here anyway?", "Build", "Cancel"))
            return;

        var meteorPrefabs = new GameObject[4];
        for (int i = 0; i < 4; i++)
        {
            string path = string.Format(MeteorPathFormat, i + 1);
            meteorPrefabs[i] = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (meteorPrefabs[i] == null) { Debug.LogError("MapDraftBuilder: missing prefab " + path); return; }
        }
        var stationPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(StationPath);
        if (stationPrefab == null) { Debug.LogError("MapDraftBuilder: missing prefab " + StationPath); return; }

        // Coin / Fuel / Direction Bounce only exist as scene objects, so save them as prefabs once.
        var coinPrefab = GetOrCreatePickupPrefab("Coin", "Coin");
        var fuelPrefab = GetOrCreatePickupPrefab("Fuel", "Fuel");
        var padPrefab = GetOrCreatePickupPrefab("Direction Bounce", "Direction Bounce (1)", "Direction Bounce (2)", "Direction Bounce");

        Undo.SetCurrentGroupName("Build Sector 1 Draft");
        int undoGroup = Undo.GetCurrentGroup();

        var old = GameObject.Find(RootName);
        if (old != null) Undo.DestroyObjectImmediate(old);

        var root = new GameObject(RootName);
        Undo.RegisterCreatedObjectUndo(root, "Build Sector 1 Draft");

        int meteorCount = 0;
        foreach (var g in Meteors)
        {
            var parent = Child(root.transform, g.name);
            for (int i = 0; i < g.points.Length; i++)
            {
                var go = Spawn(meteorPrefabs[meteorCount % 4], parent, g.points[i]);
                if (g.randomRotation) go.transform.rotation = Quaternion.Euler(0f, 0f, (meteorCount * 67) % 360);
                go.name = g.name + "_" + i;
                meteorCount++;
            }
        }

        var stationParent = Child(root.transform, "Stations");
        foreach (var s in Stations)
        {
            var go = Spawn(stationPrefab, stationParent, s.bodyCentre - StationBodyOffset * s.scale);
            go.transform.localScale = Vector3.one * s.scale;
            go.name = s.name;
            var station = go.GetComponentInChildren<SpaceStation>(true);
            if (station != null)
            {
                var so = new SerializedObject(station);
                SetFloat(so, "entranceSpeedLimit", s.speedLimit);
                SetFloat(so, "rotateDuration", s.rotateDuration);
                so.ApplyModifiedProperties();
            }
        }

        var coinParent = Child(root.transform, "Coins");
        if (coinPrefab != null)
            for (int i = 0; i < Coins.Length; i++) Spawn(coinPrefab, coinParent, Coins[i]).name = "Coin_" + i;

        var fuelParent = Child(root.transform, "Fuels");
        if (fuelPrefab != null)
            for (int i = 0; i < Fuels.Length; i++) Spawn(fuelPrefab, fuelParent, Fuels[i]).name = "Fuel_" + i;

        var padParent = Child(root.transform, "BouncePads");
        if (padPrefab != null)
            for (int i = 0; i < BouncePads.Length; i++)
            {
                var go = Spawn(padPrefab, padParent, new Vector2(BouncePads[i].x, BouncePads[i].y));
                go.transform.rotation = Quaternion.Euler(0f, 0f, BouncePads[i].z);
                go.name = "DirectionBounce_" + i;
            }

        Undo.CollapseUndoOperations(undoGroup);
        EditorSceneManager.MarkSceneDirty(scene);
        Selection.activeGameObject = root;
        Debug.Log("MapDraftBuilder: built " + meteorCount + " meteors, " + Stations.Length + " stations, "
                  + (coinPrefab != null ? Coins.Length : 0) + " coins, " + (fuelPrefab != null ? Fuels.Length : 0) + " fuels under '" + RootName + "'.");
    }

    [MenuItem("Tools/RageGame/Remove Sector 1 Draft")]
    public static void Remove()
    {
        var old = GameObject.Find(RootName);
        if (old == null) return;
        var scene = old.scene;
        Undo.DestroyObjectImmediate(old);
        EditorSceneManager.MarkSceneDirty(scene);
    }

    static Transform Child(Transform parent, string name)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        return go.transform;
    }

    static GameObject Spawn(GameObject prefab, Transform parent, Vector2 worldPos)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        go.transform.position = new Vector3(worldPos.x, worldPos.y, 0f);
        return go;
    }

    static void SetFloat(SerializedObject so, string field, float value)
    {
        var p = so.FindProperty(field);
        if (p != null) p.floatValue = value;
        else Debug.LogWarning("MapDraftBuilder: field '" + field + "' not found on " + so.targetObject.GetType().Name);
    }

    // Loads Prefab/PickUps/<prefabName>.prefab, or creates it from the first scene object found among sceneNames.
    static GameObject GetOrCreatePickupPrefab(string prefabName, params string[] sceneNames)
    {
        string folder = PrefabRoot + "/" + PickupFolder;
        string path = folder + "/" + prefabName + ".prefab";
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab != null) return prefab;

        GameObject template = null;
        foreach (var n in sceneNames)
        {
            template = GameObject.Find(n);
            if (template != null) break;
        }
        if (template == null)
        {
            Debug.LogWarning("MapDraftBuilder: no prefab at " + path + " and no active scene object named '" + string.Join("' / '", sceneNames) + "'. Skipping these.");
            return null;
        }
        if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder(PrefabRoot, PickupFolder);
        prefab = PrefabUtility.SaveAsPrefabAsset(template, path, out bool ok);
        if (!ok) { Debug.LogWarning("MapDraftBuilder: could not save " + path); return null; }
        Debug.Log("MapDraftBuilder: created prefab " + path + " from scene object '" + template.name + "'.");
        return prefab;
    }
}
