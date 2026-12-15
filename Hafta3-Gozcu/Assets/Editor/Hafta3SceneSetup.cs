#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class Hafta3SceneSetup
{
    [MenuItem("Odev/Hafta 3 - Gozcu Sahnesini Kur")]
    public static void BuildScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        int playerLayer = EnsureLayer("Player");

        // 1. 200x50x200 Arazi + Tepe + Dik Yamaç
        TerrainData td = new TerrainData
        {
            heightmapResolution = 513,
            size = new Vector3(200f, 50f, 200f)
        };
        int res = td.heightmapResolution;
        float[,] heights = new float[res, res];
        for (int z = 0; z < res; z++)
        {
            for (int x = 0; x < res; x++)
            {
                float wx = (x / (float)(res - 1)) * 200f - 100f;
                float wz = (z / (float)(res - 1)) * 200f - 100f;
                float dTepe = Vector2.Distance(new Vector2(wx, wz), new Vector2(0f, 6f));
                float tepe = Mathf.Exp(-(dTepe * dTepe) / 18f) * 0.10f;
                float dDik = Vector2.Distance(new Vector2(wx, wz), new Vector2(28f, 15f));
                float dikTepe = Mathf.Exp(-(dDik * dDik) / 40f) * 0.35f;
                heights[z, x] = Mathf.Clamp01(tepe + dikTepe);
            }
        }
        td.SetHeights(0, 0, heights);
        AssetDatabase.CreateAsset(td, "Assets/Scenes/Hafta3_TerrainData.asset");

        GameObject terrainObj = Terrain.CreateTerrainGameObject(td);
        terrainObj.name = "Arazi";
        terrainObj.transform.position = new Vector3(-100f, 0f, -100f);
        terrainObj.layer = 0;
        Terrain terrain = terrainObj.GetComponent<Terrain>();

        // 2. Ağaçlar
        GameObject agaclar = new GameObject("Agaclar");
        Vector2[] agacKonumlari =
        {
            new Vector2(-6f, 4f), new Vector2(6f, 5f), new Vector2(-4f, 11f),
            new Vector2(5f, 12f), new Vector2(-10f, 8f), new Vector2(10f, 9f)
        };
        for (int i = 0; i < agacKonumlari.Length; i++)
        {
            float wx = agacKonumlari[i].x, wz = agacKonumlari[i].y;
            float wy = terrain.SampleHeight(new Vector3(wx, 0f, wz));
            GameObject agac = new GameObject($"Agac_{i + 1}");
            agac.transform.SetParent(agaclar.transform);
            agac.transform.position = new Vector3(wx, wy, wz);

            GameObject govde = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            govde.name = "Govde";
            govde.transform.SetParent(agac.transform, false);
            govde.transform.localPosition = new Vector3(0f, 1.5f, 0f);
            govde.transform.localScale = new Vector3(0.6f, 1.5f, 0.6f);
            govde.layer = 0;
            SetColor(govde, new Color(0.4f, 0.25f, 0.12f));

            GameObject yaprak = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            yaprak.name = "Yaprak";
            yaprak.transform.SetParent(agac.transform, false);
            yaprak.transform.localPosition = new Vector3(0f, 3.3f, 0f);
            yaprak.transform.localScale = new Vector3(2.2f, 2.2f, 2.2f);
            Object.DestroyImmediate(yaprak.GetComponent<Collider>());
            SetColor(yaprak, new Color(0.15f, 0.55f, 0.2f));
        }

        // 3. Oyuncu
        GameObject oyuncu = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        oyuncu.name = "Oyuncu_CC";
        oyuncu.layer = playerLayer;
        Object.DestroyImmediate(oyuncu.GetComponent<CapsuleCollider>());
        float oyY = terrain.SampleHeight(new Vector3(0f, 0f, 12f)) + 1.1f;
        oyuncu.transform.position = new Vector3(0f, oyY, 12f);
        SetColor(oyuncu, new Color(0.15f, 0.45f, 0.95f));
        oyuncu.AddComponent<CharacterController>();
        CCHareket ccHareket = oyuncu.AddComponent<CCHareket>();

        // 4. Takip Kamerası
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            TakipKamerasi tk = mainCam.gameObject.AddComponent<TakipKamerasi>();
            tk.hedef = oyuncu.transform;
            ccHareket.kamera = mainCam.transform;
            mainCam.transform.position = new Vector3(14f, 14f, -10f);
            mainCam.transform.LookAt(new Vector3(0f, 2f, 6f));
        }

        // 5. Gözcü
        GameObject gozcuObj = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        gozcuObj.name = "Gozcu";
        float gY = terrain.SampleHeight(Vector3.zero) + 1f;
        gozcuObj.transform.position = new Vector3(0f, gY, 0f);
        SetColor(gozcuObj, Color.green);

        GameObject burun = GameObject.CreatePrimitive(PrimitiveType.Cube);
        burun.name = "Burun";
        burun.transform.SetParent(gozcuObj.transform, false);
        burun.transform.localPosition = new Vector3(0f, 0.4f, 0.55f);
        burun.transform.localScale = new Vector3(0.25f, 0.25f, 0.4f);
        Object.DestroyImmediate(burun.GetComponent<Collider>());
        SetColor(burun, Color.black);

        Gozcu gozcu = gozcuObj.AddComponent<Gozcu>();
        gozcu.oyuncu = oyuncu.transform;
        gozcu.engeller = 1;

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Hafta3_Gozcu.unity");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/Hafta3_Gozcu.unity", true) };
        AssetDatabase.SaveAssets();

        // Ekran görüntüsü al
        if (mainCam != null)
            CaptureCamera(mainCam, "Screenshots/Hafta3_Sahne.png", 1280, 720);

        Debug.Log("[BATCH] Hafta 3 sahnesi kaydedildi ve ekran görüntüsü alındı.");
    }

    static void SetColor(GameObject go, Color c)
    {
        var r = go.GetComponent<Renderer>();
        if (r == null) return;
        Shader sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        Material m = new Material(sh) { color = c };
        r.sharedMaterial = m;
    }

    static void CaptureCamera(Camera cam, string path, int w, int h)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path));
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

    static int EnsureLayer(string layerName)
    {
        int existing = LayerMask.NameToLayer(layerName);
        if (existing != -1) return existing;
        SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty layers = tagManager.FindProperty("layers");
        for (int i = 8; i < layers.arraySize; i++)
        {
            SerializedProperty sp = layers.GetArrayElementAtIndex(i);
            if (string.IsNullOrEmpty(sp.stringValue))
            {
                sp.stringValue = layerName;
                tagManager.ApplyModifiedProperties();
                return i;
            }
        }
        return 0;
    }
}
#endif
