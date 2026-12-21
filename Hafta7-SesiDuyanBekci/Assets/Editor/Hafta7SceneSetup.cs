#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using Unity.AI.Navigation;

public static class Hafta7SceneSetup
{
    [MenuItem("Odev/Hafta 7 - Sesi Duyan Bekci Sahnesini Kur")]
    public static void BuildScene()
    {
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

        CreateWall("SirtDuvari", new Vector3(12.5f, 1f, 10f), new Vector3(1f, 2f, 10f), alan.transform);
        CreateWall("AltKol", new Vector3(9.5f, 1f, 5.5f), new Vector3(5f, 2f, 1f), alan.transform);
        CreateWall("UstKol", new Vector3(9.5f, 1f, 14.5f), new Vector3(5f, 2f, 1f), alan.transform);

        GameObject kapi = GameObject.CreatePrimitive(PrimitiveType.Cube);
        kapi.name = "Kapi";
        kapi.transform.SetParent(alan.transform);
        kapi.transform.position = new Vector3(9.5f, -1.1f, 2.5f);
        kapi.transform.localScale = new Vector3(1f, 2f, 5f);
        SetColor(kapi, Color.gray);

        NavMeshModifier mod = kapi.AddComponent<NavMeshModifier>();
        mod.ignoreFromBuild = true;
        NavMeshObstacle obs = kapi.AddComponent<NavMeshObstacle>();
        obs.shape = NavMeshObstacleShape.Box;
        obs.carving = true;
        obs.carveOnlyStationary = true;
        obs.enabled = false;
        SlidingDoor door = kapi.AddComponent<SlidingDoor>();
        door.startOpen = true;

        GameObject pRoot = new GameObject("PatrolPoints");
        Vector3[] pCoords =
        {
            new Vector3(4f, 0.5f, 17f),
            new Vector3(4f, 0.5f, 2.5f),
            new Vector3(16f, 0.5f, 2.5f),
            new Vector3(16f, 0.5f, 17f)
        };
        Transform[] patrolTransforms = new Transform[4];
        for (int i = 0; i < 4; i++)
        {
            GameObject p = new GameObject($"P{i}");
            p.transform.SetParent(pRoot.transform);
            p.transform.position = pCoords[i];
            patrolTransforms[i] = p.transform;
        }

        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
        player.transform.position = new Vector3(15f, 1f, 10f);
        SetColor(player, Color.blue);
        player.AddComponent<CharacterController>();
        player.AddComponent<PlayerMove>();
        PlayerNoise noise = player.AddComponent<PlayerNoise>();

        GameObject bekci = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bekci.name = "Bekci";
        Object.DestroyImmediate(bekci.GetComponent<SphereCollider>());
        bekci.transform.position = new Vector3(6.5f, 0.5f, 13.5f);
        SetColor(bekci, Color.green);

        NavMeshAgent agent = bekci.AddComponent<NavMeshAgent>();
        agent.baseOffset = 0.5f;
        agent.stoppingDistance = 0.3f;

        Guard guard = bekci.AddComponent<Guard>();
        guard.player = player.transform;
        guard.patrolPoints = patrolTransforms;
        guard.door = door;
        noise.guard = guard;

        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            mainCam.transform.position = new Vector3(10f, 25f, 10f);
            mainCam.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        }

        Physics.SyncTransforms();
        surface.BuildNavMesh();

        // 3 durum ekran görüntüsü (Devriye -> Araştır -> Kovala)
        Directory.CreateDirectory("Screenshots");
        if (mainCam != null)
        {
            SetColor(bekci, Color.green);
            CaptureCamera(mainCam, "Screenshots/Hafta7_1_Devriye.png", 1280, 720);

            // Araştır (Camgöbeği, ses noktasına yönelmiş)
            bekci.transform.position = new Vector3(10.5f, 0.5f, 10f);
            SetColor(bekci, Color.cyan);
            CaptureCamera(mainCam, "Screenshots/Hafta7_2_Arastir.png", 1280, 720);

            // Kovala (Kırmızı, oyuncuyu gördü)
            bekci.transform.position = new Vector3(14f, 0.5f, 15.5f);
            player.transform.position = new Vector3(16f, 1f, 13.5f);
            SetColor(bekci, Color.red);
            CaptureCamera(mainCam, "Screenshots/Hafta7_3_Kovala.png", 1280, 720);
        }

        // Başlangıç konumlarına döndür ve sahneyi kaydet
        bekci.transform.position = new Vector3(6.5f, 0.5f, 13.5f);
        player.transform.position = new Vector3(17.5f, 1f, 9.5f);
        SetColor(bekci, Color.green);

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Hafta7_SesiDuyanBekci.unity");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/Hafta7_SesiDuyanBekci.unity", true) };
        AssetDatabase.SaveAssets();

        Debug.Log("[BATCH] Hafta 7 sahnesi ve 3 ekran görüntüsü tamamlandı.");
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
