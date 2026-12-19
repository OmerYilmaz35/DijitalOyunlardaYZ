#if UNITY_EDITOR
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using Unity.AI.Navigation;

public static class Hafta6SceneSetup
{
    [MenuItem("Odev/Hafta 6 - NavMesh Sahnesini Kur")]
    public static void BuildScene()
    {
        EnsureNavMeshArea(3, "Camur", 1f);
        EnsureNavMeshArea(4, "SigSu", 2f);

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        GameObject alan = new GameObject("Alan");
        NavMeshSurface surface = alan.AddComponent<NavMeshSurface>();
        surface.collectObjects = CollectObjects.Children;

        GameObject zemin = GameObject.CreatePrimitive(PrimitiveType.Plane);
        zemin.name = "Zemin";
        zemin.transform.SetParent(alan.transform);
        zemin.transform.position = new Vector3(10f, 0f, 10f);
        zemin.transform.localScale = new Vector3(2f, 1f, 2f);
        SetColor(zemin, new Color(0.88f, 0.88f, 0.88f));

        CreateWall("SirtDuvari", new Vector3(12.5f, 0.5f, 10f), new Vector3(1f, 1f, 10f), alan.transform);
        CreateWall("AltKol", new Vector3(9.5f, 0.5f, 5.5f), new Vector3(5f, 1f, 1f), alan.transform);
        CreateWall("UstKol", new Vector3(9.5f, 0.5f, 14.5f), new Vector3(5f, 1f, 1f), alan.transform);

        int camurArea = NavMesh.GetAreaFromName("Camur");
        if (camurArea < 0) camurArea = 3;
        CreateAreaVolume("Camur", new Vector3(10f, 0f, 17.5f), new Vector3(6f, 2f, 5f), camurArea, new Color(0.45f, 0.28f, 0.12f), alan.transform);

        int sigSuArea = NavMesh.GetAreaFromName("SigSu");
        if (sigSuArea < 0) sigSuArea = 4;
        CreateAreaVolume("SigSu", new Vector3(12f, 0f, 2.5f), new Vector3(4f, 2f, 5f), sigSuArea, new Color(0.2f, 0.65f, 0.9f), alan.transform);

        GameObject kapi = GameObject.CreatePrimitive(PrimitiveType.Cube);
        kapi.name = "Kapi";
        kapi.transform.SetParent(alan.transform);
        kapi.transform.position = new Vector3(9.5f, -1.1f, 2.5f); // startOpen = true
        kapi.transform.localScale = new Vector3(1f, 2f, 5f);
        SetColor(kapi, Color.gray);

        NavMeshModifier mod = kapi.AddComponent<NavMeshModifier>();
        mod.ignoreFromBuild = true;

        NavMeshObstacle obs = kapi.AddComponent<NavMeshObstacle>();
        obs.shape = NavMeshObstacleShape.Box;
        obs.carving = true;
        obs.carvingMoveThreshold = 0.1f;
        obs.carvingTimeToStationary = 0.5f;
        obs.carveOnlyStationary = true;
        obs.enabled = false;

        kapi.AddComponent<SlidingDoor>();

        GameObject linkObj = new GameObject("AtlamaBaglantisi");
        linkObj.transform.SetParent(alan.transform);
        linkObj.transform.position = new Vector3(12.5f, 0f, 9.5f);
        NavMeshLink link = linkObj.AddComponent<NavMeshLink>();
        link.startPoint = new Vector3(-1.5f, 0f, 0f);
        link.endPoint = new Vector3(1.5f, 0f, 0f);
        link.width = 0f;
        link.bidirectional = true;
        link.area = NavMesh.GetAreaFromName("Jump");

        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.position = new Vector3(17.5f, 1f, 9.5f);
        SetColor(player, Color.blue);

        GameObject npc = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        npc.name = "NPC";
        npc.transform.position = new Vector3(6.5f, 0.5f, 13.5f);
        Object.DestroyImmediate(npc.GetComponent<SphereCollider>());
        SetColor(npc, Color.red);

        NavMeshAgent agent = npc.AddComponent<NavMeshAgent>();
        agent.speed = 3.5f;
        agent.stoppingDistance = 1f;
        agent.baseOffset = 0.5f;

        LineRenderer lr = npc.AddComponent<LineRenderer>();
        lr.startWidth = 0.22f;
        lr.endWidth = 0.22f;
        lr.useWorldSpace = true;
        lr.sharedMaterial = new Material(Shader.Find("Sprites/Default")) { color = Color.yellow };

        NpcNavChase chase = npc.AddComponent<NpcNavChase>();
        chase.target = player.transform;
        npc.AddComponent<JumpLinkTraverser>();
        AreaCostToggle toggle = npc.AddComponent<AreaCostToggle>();
        toggle.jumpLink = link;
        PathDebugDraw debugDraw = npc.AddComponent<PathDebugDraw>();
        debugDraw.jumpLink = link;

        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            mainCam.transform.position = new Vector3(10f, 25f, 10f);
            mainCam.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        }

        Physics.SyncTransforms();
        surface.BuildNavMesh();

        // 3 Ayar için NavMesh.CalculatePath ile gerçek ölçüm ve ekran görüntüleri
        Directory.CreateDirectory("Screenshots");
        var sb = new StringBuilder();
        Vector3 startPos = new Vector3(6.5f, 0f, 13.5f);
        Vector3 goalPos = new Vector3(17.5f, 0f, 9.5f);

        // Ayar 1: Link açık, Jump=2, Camur=1, SigSu=2
        link.activated = true;
        link.UpdateLink();
        NavMesh.SetAreaCost(NavMesh.GetAreaFromName("Jump"), 2f);
        NavMesh.SetAreaCost(camurArea, 1f);
        NavMesh.SetAreaCost(sigSuArea, 2f);
        RunPathCheck("Ayar1_LinkAcik_Camur1", startPos, goalPos, lr, mainCam, sb, camurArea, sigSuArea, link);

        // Ayar 2: Link kapalı, Camur=2, SigSu=2
        link.activated = false;
        link.UpdateLink();
        NavMesh.SetAreaCost(camurArea, 2f);
        NavMesh.SetAreaCost(sigSuArea, 2f);
        RunPathCheck("Ayar2_LinkKapali_Camur2", startPos, goalPos, lr, mainCam, sb, camurArea, sigSuArea, link);

        // Ayar 3: Link kapalı, Camur=5, SigSu=2
        NavMesh.SetAreaCost(camurArea, 5f);
        NavMesh.SetAreaCost(sigSuArea, 2f);
        RunPathCheck("Ayar3_LinkKapali_Camur5", startPos, goalPos, lr, mainCam, sb, camurArea, sigSuArea, link);

        // Varsayılan sahne durumunu geri yükle
        link.activated = true;
        link.UpdateLink();
        NavMesh.SetAreaCost(camurArea, 1f);
        lr.positionCount = 0;

        File.WriteAllText("Screenshots/results.txt", sb.ToString());
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Hafta6_NavMesh.unity");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/Hafta6_NavMesh.unity", true) };
        AssetDatabase.SaveAssets();

        Debug.Log("[BATCH] Hafta 6 sahnesi ve 3 ayar ölçümü tamamlandı:\n" + sb);
    }

    static void RunPathCheck(string tag, Vector3 start, Vector3 goal, LineRenderer lr, Camera cam, StringBuilder sb, int camurArea, int sigSuArea, NavMeshLink link)
    {
        NavMeshPath path = new NavMeshPath();
        NavMesh.CalculatePath(start, goal, NavMesh.AllAreas, path);
        Vector3[] c = path.corners;
        lr.positionCount = c.Length;
        float len = 0f, cost = 0f;
        for (int i = 0; i < c.Length; i++)
            lr.SetPosition(i, c[i] + Vector3.up * 0.3f);

        for (int i = 0; i < c.Length - 1; i++)
        {
            float seg = Vector3.Distance(c[i], c[i + 1]);
            len += seg;
            int steps = Mathf.Max(1, Mathf.CeilToInt(seg / 0.25f));
            float stepLen = seg / steps;
            for (int s = 0; s < steps; s++)
            {
                Vector3 p = Vector3.Lerp(c[i], c[i + 1], (s + 0.5f) / steps);
                int area = 0;
                if (NavMesh.SamplePosition(p, out NavMeshHit hit, 0.5f, NavMesh.AllAreas))
                    area = AreaIndex(hit.mask);
                cost += stepLen * NavMesh.GetAreaCost(area);
            }
        }

        string route = ClassifyRoute(c);
        sb.AppendLine($"{tag}|Status={path.status}|Route={route}|Corners={c.Length}|Len={len:F2}|Cost={cost:F2}");

        if (cam != null)
            CaptureCamera(cam, $"Screenshots/{tag}.png", 1280, 720);
    }

    static string ClassifyRoute(Vector3[] corners)
    {
        foreach (var p in corners)
        {
            if (p.z > 15f) return "A (Üst - Çamur)";
            if (p.z < 5f) return "B (Alt - Sığ Su & Kapı)";
        }
        return "C (Orta - Atlama Bağlantısı)";
    }

    static int AreaIndex(int mask)
    {
        for (int i = 0; i < 32; i++)
            if ((mask & (1 << i)) != 0) return i;
        return 0;
    }

    static void EnsureNavMeshArea(int index, string name, float cost)
    {
        var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/NavMeshAreas.asset");
        if (assets == null || assets.Length == 0) return;
        SerializedObject so = new SerializedObject(assets[0]);
        SerializedProperty areas = so.FindProperty("areas");
        if (areas != null && index < areas.arraySize)
        {
            SerializedProperty area = areas.GetArrayElementAtIndex(index);
            area.FindPropertyRelative("name").stringValue = name;
            area.FindPropertyRelative("cost").floatValue = cost;
            so.ApplyModifiedProperties();
        }
    }

    static void CreateWall(string name, Vector3 pos, Vector3 scale, Transform parent)
    {
        GameObject w = GameObject.CreatePrimitive(PrimitiveType.Cube);
        w.name = name;
        w.transform.SetParent(parent);
        w.transform.position = pos;
        w.transform.localScale = scale;
        SetColor(w, new Color(0.25f, 0.3f, 0.38f));
    }

    static void CreateAreaVolume(string name, Vector3 pos, Vector3 size, int areaId, Color color, Transform parent)
    {
        GameObject volObj = new GameObject(name);
        volObj.transform.SetParent(parent);
        volObj.transform.position = pos;
        NavMeshModifierVolume vol = volObj.AddComponent<NavMeshModifierVolume>();
        vol.size = size;
        vol.center = Vector3.zero;
        vol.area = areaId;

        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
        visual.name = name + "Gorsel";
        visual.transform.SetParent(parent);
        visual.transform.position = new Vector3(pos.x, 0.01f, pos.z);
        visual.transform.localScale = new Vector3(size.x, 0.02f, size.z);
        Object.DestroyImmediate(visual.GetComponent<Collider>());
        SetColor(visual, color);
    }

    static void SetColor(GameObject go, Color c)
    {
        var r = go.GetComponent<Renderer>();
        if (r == null) return;
        Shader sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        r.sharedMaterial = new Material(sh) { color = c };
    }

    static void CaptureCamera(Camera cam, string path, int w, int h)
    {
        RenderTexture rt = new RenderTexture(w, h, 24);
        cam.targetTexture = rt;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGB24, false);
        cam.Render();
        RenderTexture.active = rt;
        tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
        tex.Apply();
        cam.targetTexture = null;
        RenderTexture.active = null;
        Object.DestroyImmediate(rt);
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }
}
#endif
