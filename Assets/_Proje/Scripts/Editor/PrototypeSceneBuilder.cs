using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Menüden tek tıkla gri kutu prototip sahnesini kurar:
/// Unity'nin üst menüsünde "korkuOyn > Prototip sahnesini oluştur".
/// Sahne her seferinde baştan oluşturulur; elle yaptığın değişiklikler
/// için sahneyi farklı bir adla kaydet.
/// </summary>
public static class PrototypeSceneBuilder
{
    const string Root = "Assets/_Proje";
    const string ScenePath = Root + "/Scenes/Prototip.unity";
    const int Seed = 1234;

    static readonly Color FogColor = new Color(0.03f, 0.04f, 0.05f);

    [MenuItem("korkuOyn/Prototip sahnesini oluştur")]
    public static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Random.InitState(Seed);

        var mats = new Materials();
        SetupLighting();

        // Zemin ve sınırlar
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Zemin";
        ground.transform.localScale = new Vector3(10f, 1f, 10f); // 100 x 100 m
        Paint(ground, mats.ground);
        BuildBounds(48f);

        var village = new GameObject("Köy").transform;

        // Sıradan evler (çember şeklinde)
        for (int i = 0; i < 8; i++)
        {
            if (i == 2 || i == 6) continue; // bu iki yer geliştirme noktası
            float a = i * Mathf.PI * 2f / 8f;
            var pos = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 18f;
            BuildHouse(village, pos, a, mats, $"Ev {i + 1}");
        }

        // Geliştirme noktaları
        BuildWell(village, Vector3.zero, mats);
        BuildRuinedHouse(village, new Vector3(Mathf.Cos(Mathf.PI * 0.5f), 0f, Mathf.Sin(Mathf.PI * 0.5f)) * 18f, Mathf.PI * 0.5f, mats);
        BuildLampPost(village, new Vector3(Mathf.Cos(Mathf.PI * 1.5f), 0f, Mathf.Sin(Mathf.PI * 1.5f)) * 18f + new Vector3(3f, 0f, 3f), mats);

        // Köyün dışında ağaçlar
        var trees = new GameObject("Ağaçlar").transform;
        for (int i = 0; i < 70; i++)
        {
            Vector2 r = Random.insideUnitCircle * 46f;
            if (r.magnitude < 26f) continue;
            BuildTree(trees, new Vector3(r.x, 0f, r.y), mats);
        }

        // Erzaklar (toplam 20, gereken 13)
        Physics.SyncTransforms();
        var supplies = new GameObject("Erzaklar").transform;
        for (int i = 0; i < 20; i++)
        {
            Vector3 p;
            int tries = 0;
            do
            {
                Vector2 r = Random.insideUnitCircle * 40f;
                p = new Vector3(r.x, 0f, r.y);
                // Zemine değmeden, bir binanın ya da ağacın içine düşmesin.
            } while (++tries < 50 && (p.magnitude < 5f || Physics.CheckSphere(p + Vector3.up * 1.5f, 1.2f)));
            Supply.Create(p, 1, mats.supply).transform.SetParent(supplies, true);
        }

        BuildPlayer(new Vector3(0f, 0f, -8f));
        BuildGhost(new Vector3(25f, 1.5f, 25f), mats);

        var game = new GameObject("Oyun");
        game.AddComponent<GameManager>().supplyMaterial = mats.supply;
        game.AddComponent<GameHUD>();

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        Debug.Log("korkuOyn: prototip sahnesi oluşturuldu → " + ScenePath + ". Play'e basarak dene.");
    }

    // ---------- Ortam ----------

    static void SetupLighting()
    {
        RenderSettings.skybox = null;
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.05f, 0.06f, 0.08f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.045f;
        RenderSettings.fogColor = FogColor;

        var moon = new GameObject("Ay Işığı").AddComponent<Light>();
        moon.type = LightType.Directional;
        moon.intensity = 0.08f;
        moon.color = new Color(0.6f, 0.7f, 1f);
        moon.shadows = LightShadows.Soft;
        moon.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
    }

    static void BuildBounds(float half)
    {
        var parent = new GameObject("Sınırlar").transform;
        for (int i = 0; i < 4; i++)
        {
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = "Görünmez Duvar";
            wall.transform.SetParent(parent);
            bool alongX = i < 2;
            float sign = i % 2 == 0 ? 1f : -1f;
            wall.transform.position = alongX ? new Vector3(0, 2, sign * half) : new Vector3(sign * half, 2, 0);
            wall.transform.localScale = alongX ? new Vector3(half * 2, 4, 1) : new Vector3(1, 4, half * 2);
            Object.DestroyImmediate(wall.GetComponent<Renderer>());
        }
    }

    // ---------- Yapılar ----------

    static GameObject Box(Transform parent, string name, Vector3 localPos, Vector3 scale, Material mat, PrimitiveType type = PrimitiveType.Cube)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = scale;
        Paint(go, mat);
        return go;
    }

    static Transform Facing(Transform parent, string name, Vector3 pos, float angle)
    {
        var t = new GameObject(name).transform;
        t.SetParent(parent);
        t.position = pos;
        // Kapı köyün merkezine baksın
        t.rotation = Quaternion.LookRotation(-new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)));
        return t;
    }

    static void BuildHouse(Transform parent, Vector3 pos, float angle, Materials m, string name)
    {
        var t = Facing(parent, name, pos, angle);
        Box(t, "Gövde", new Vector3(0, 1.5f, 0), new Vector3(5, 3, 5), m.wood);
        Box(t, "Çatı", new Vector3(0, 3.3f, 0), new Vector3(5.6f, 0.6f, 5.6f), m.roof);
        Box(t, "Kapı", new Vector3(0, 1f, 2.51f), new Vector3(1f, 2f, 0.05f), m.roof);
    }

    static UpgradeStation Station(Transform t, string name, int required, Vector3 colliderCenter, Vector3 colliderSize)
    {
        var col = t.gameObject.AddComponent<BoxCollider>();
        col.center = colliderCenter;
        col.size = colliderSize;
        var s = t.gameObject.AddComponent<UpgradeStation>();
        s.displayName = name;
        s.required = required;
        s.brokenVisual = new GameObject("Yıkık").transform.gameObject;
        s.brokenVisual.transform.SetParent(t, false);
        s.fixedVisual = new GameObject("Onarılmış").transform.gameObject;
        s.fixedVisual.transform.SetParent(t, false);
        s.fixedVisual.SetActive(false);
        return s;
    }

    static void WarmLight(Transform parent, Vector3 localPos, float range, float intensity)
    {
        var l = new GameObject("Işık").AddComponent<Light>();
        l.transform.SetParent(parent, false);
        l.transform.localPosition = localPos;
        l.type = LightType.Point;
        l.range = range;
        l.intensity = intensity;
        l.color = new Color(1f, 0.7f, 0.35f);
        l.shadows = LightShadows.Soft;
    }

    static void BuildWell(Transform parent, Vector3 pos, Materials m)
    {
        var t = new GameObject("Kuyu").transform;
        t.SetParent(parent);
        t.position = pos;
        var s = Station(t, "Kuyu", 4, new Vector3(0, 1, 0), new Vector3(2.4f, 2, 2.4f));
        var b = s.brokenVisual.transform;
        var f = s.fixedVisual.transform;

        Box(b, "Yıkık Duvar", new Vector3(0, 0.25f, 0), new Vector3(2.2f, 0.25f, 2.2f), m.broken, PrimitiveType.Cylinder);

        Box(f, "Duvar", new Vector3(0, 0.45f, 0), new Vector3(2.2f, 0.45f, 2.2f), m.stone, PrimitiveType.Cylinder);
        Box(f, "Direk 1", new Vector3(1f, 1.4f, 0), new Vector3(0.15f, 1.4f, 0.15f), m.wood);
        Box(f, "Direk 2", new Vector3(-1f, 1.4f, 0), new Vector3(0.15f, 1.4f, 0.15f), m.wood);
        Box(f, "Çatı", new Vector3(0, 2.8f, 0), new Vector3(2.6f, 0.2f, 1.4f), m.roof);
        WarmLight(f, new Vector3(0, 2.5f, 0), 8f, 1.2f);
    }

    static void BuildRuinedHouse(Transform parent, Vector3 pos, float angle, Materials m)
    {
        var t = Facing(parent, "Yıkık Ev", pos, angle);
        var s = Station(t, "Yıkık ev", 6, new Vector3(0, 1.5f, 0), new Vector3(5, 3, 5));
        var b = s.brokenVisual.transform;
        var f = s.fixedVisual.transform;

        Box(b, "Kalıntı 1", new Vector3(-1.5f, 0.6f, 0), new Vector3(2, 1.2f, 5), m.broken);
        Box(b, "Kalıntı 2", new Vector3(1.8f, 0.3f, 1f), new Vector3(1.4f, 0.6f, 2.5f), m.broken);
        Box(b, "Kırık Kiriş", new Vector3(0.5f, 0.2f, -1f), new Vector3(4f, 0.2f, 0.3f), m.wood).transform.localRotation = Quaternion.Euler(0, 25, 10);

        Box(f, "Gövde", new Vector3(0, 1.5f, 0), new Vector3(5, 3, 5), m.wood);
        Box(f, "Çatı", new Vector3(0, 3.3f, 0), new Vector3(5.6f, 0.6f, 5.6f), m.roof);
        Box(f, "Pencere", new Vector3(1.3f, 1.6f, 2.51f), new Vector3(1f, 0.8f, 0.05f), m.window);
        WarmLight(f, new Vector3(1.3f, 1.6f, 3.2f), 7f, 1.5f);
    }

    static void BuildLampPost(Transform parent, Vector3 pos, Materials m)
    {
        var t = new GameObject("Fener Direği").transform;
        t.SetParent(parent);
        t.position = pos;
        var s = Station(t, "Fener direği", 3, new Vector3(0, 1.75f, 0), new Vector3(1, 3.5f, 1));
        var b = s.brokenVisual.transform;
        var f = s.fixedVisual.transform;

        Box(b, "Devrik Direk", new Vector3(0, 0.15f, 0.8f), new Vector3(0.15f, 1.6f, 0.15f), m.broken, PrimitiveType.Cylinder)
            .transform.localRotation = Quaternion.Euler(90, 0, 0);

        Box(f, "Direk", new Vector3(0, 1.6f, 0), new Vector3(0.15f, 1.6f, 0.15f), m.stone, PrimitiveType.Cylinder);
        Box(f, "Fener", new Vector3(0, 3.35f, 0), new Vector3(0.4f, 0.4f, 0.4f), m.window);
        WarmLight(f, new Vector3(0, 3.35f, 0), 14f, 2f);
    }

    static void BuildTree(Transform parent, Vector3 pos, Materials m)
    {
        var t = new GameObject("Ağaç").transform;
        t.SetParent(parent);
        t.position = pos;
        float h = Random.Range(3f, 6f);
        Box(t, "Gövde", new Vector3(0, h / 2f, 0), new Vector3(0.35f, h / 2f, 0.35f), m.bark, PrimitiveType.Cylinder);
        Box(t, "Yaprak", new Vector3(0, h, 0), Vector3.one * Random.Range(1.8f, 3f), m.leaves, PrimitiveType.Sphere);
    }

    // ---------- Karakterler ----------

    static void BuildPlayer(Vector3 pos)
    {
        var player = new GameObject("Oyuncu");
        player.transform.position = pos;

        var cc = player.AddComponent<CharacterController>();
        cc.height = 1.8f;
        cc.radius = 0.35f;
        cc.center = new Vector3(0, 0.9f, 0);

        var camGo = new GameObject("Kamera");
        camGo.tag = "MainCamera";
        camGo.transform.SetParent(player.transform, false);
        camGo.transform.localPosition = new Vector3(0, 1.6f, 0);
        var cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = FogColor;
        cam.nearClipPlane = 0.05f;
        cam.farClipPlane = 120f;
        camGo.AddComponent<AudioListener>();

        var flash = new GameObject("Fener").AddComponent<Light>();
        flash.transform.SetParent(camGo.transform, false);
        flash.transform.localPosition = new Vector3(0.25f, -0.2f, 0.2f);
        flash.type = LightType.Spot;
        flash.range = 22f;
        flash.spotAngle = 45f;
        flash.intensity = 4f;
        flash.color = new Color(1f, 0.95f, 0.85f);
        flash.shadows = LightShadows.Soft;

        var pc = player.AddComponent<PlayerController>();
        pc.cam = cam;
        pc.flashlight = flash;
    }

    static void BuildGhost(Vector3 pos, Materials m)
    {
        var ghost = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        ghost.name = "Hayalet";
        ghost.transform.position = pos;
        ghost.transform.localScale = new Vector3(0.8f, 1.1f, 0.8f);
        Object.DestroyImmediate(ghost.GetComponent<Collider>()); // duvarlardan geçer
        Paint(ghost, m.ghost);

        foreach (float x in new[] { -0.18f, 0.18f })
        {
            var eye = Box(ghost.transform, "Göz", new Vector3(x, 0.35f, 0.42f), new Vector3(0.15f, 0.2f, 0.1f), m.eye, PrimitiveType.Sphere);
            Object.DestroyImmediate(eye.GetComponent<Collider>());
        }

        var glow = new GameObject("Soluk Işık").AddComponent<Light>();
        glow.transform.SetParent(ghost.transform, false);
        glow.type = LightType.Point;
        glow.range = 4f;
        glow.intensity = 0.6f;
        glow.color = new Color(0.6f, 0.8f, 1f);

        ghost.AddComponent<Ghost>();
    }

    // ---------- Malzemeler ----------

    static void Paint(GameObject go, Material mat)
    {
        var r = go.GetComponent<Renderer>();
        if (r != null) r.sharedMaterial = mat;
    }

    class Materials
    {
        public readonly Material ground, wood, roof, stone, broken, window, bark, leaves, supply, ghost, eye;

        public Materials()
        {
            // Projede hangi render pipeline varsa onun varsayılan malzemesinden türet.
            var tmp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            var baseMat = tmp.GetComponent<Renderer>().sharedMaterial;
            Object.DestroyImmediate(tmp);

            ground = Make(baseMat, "Zemin", new Color(0.12f, 0.14f, 0.09f));
            wood = Make(baseMat, "Ahşap", new Color(0.30f, 0.20f, 0.13f));
            roof = Make(baseMat, "Çatı", new Color(0.15f, 0.10f, 0.08f));
            stone = Make(baseMat, "Taş", new Color(0.35f, 0.35f, 0.33f));
            broken = Make(baseMat, "Yıkık", new Color(0.22f, 0.21f, 0.20f));
            bark = Make(baseMat, "Ağaç Kabuğu", new Color(0.18f, 0.13f, 0.09f));
            leaves = Make(baseMat, "Yaprak", new Color(0.06f, 0.12f, 0.07f));
            eye = Make(baseMat, "Göz", Color.black);
            window = Make(baseMat, "Pencere", new Color(1f, 0.8f, 0.4f), new Color(1f, 0.65f, 0.3f) * 2f);
            supply = Make(baseMat, "Erzak", new Color(0.85f, 0.55f, 0.2f), new Color(0.6f, 0.35f, 0.1f));
            ghost = Make(baseMat, "Hayalet", new Color(0.8f, 0.85f, 0.9f), new Color(0.35f, 0.45f, 0.55f));
        }

        static Material Make(Material baseMat, string name, Color color, Color? emission = null)
        {
            string path = $"{Root}/Materials/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(baseMat);
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.color = color;
            if (emission.HasValue)
            {
                mat.EnableKeyword("_EMISSION");
                mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                mat.SetColor("_EmissionColor", emission.Value);
            }
            EditorUtility.SetDirty(mat);
            return mat;
        }
    }
}
