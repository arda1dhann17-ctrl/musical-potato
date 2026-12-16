using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static Shapes;

/// <summary>
/// Unity menüsünden "korkuOyn > Oyun sahnesini oluştur" ile bütün köyü kurar:
/// arazi, orman, köy, şapel ve mezarlık, çiftlik ve değirmen, avcı kulübesi,
/// onarım noktaları, kaplar (sandık, dolap...), canavarlar, oyuncu, menüler ve sesler.
/// Sahne her seferinde baştan kurulur (aynı tohumla aynı köy çıkar).
/// </summary>
public static class WorldBuilder
{
    const string Root = "Assets/_Proje";
    const string ScenePath = Root + "/Scenes/Oyun.unity";
    const float TerrainSize = 340f, TerrainHeight = 40f;
    const int Seed = 2024;

    static BuildMats M;
    static Terrain terrain;
    static readonly List<(Vector2 c, float r)> occupied = new List<(Vector2, float)>();
    static readonly List<(Vector2 a, Vector2 b)> paths = new List<(Vector2, Vector2)>();
    static int idCounter;

    [MenuItem("korkuOyn/Oyun sahnesini oluştur (köy)")]
    public static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        try
        {
            EditorUtility.DisplayProgressBar("korkuOyn", "Hazırlanıyor...", 0f);
            EnsureFolder(Root, "Generated");
            EnsureFolder(Root, "Materials");
            EnsureFolder(Root, "Scenes");
            MeshGen.ClearCache();
            occupied.Clear();
            paths.Clear();
            idCounter = 0;
            PropFactory.ResetCounters();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Random.InitState(Seed);
            M = new BuildMats();
            PropFactory.M = M;

            DefinePaths();
            Progress("Arazi", 0.05f);
            BuildTerrain();
            BuildBounds();

            Progress("Köy meydanı ve evler", 0.2f);
            var village = new GameObject("Köy").transform;
            var managers = BuildManagers();
            var gm = managers.GetComponent<GameManager>();
            BuildVillage(village);

            Progress("Şapel ve mezarlık", 0.35f);
            BuildChapelArea(village);
            Progress("Çiftlik ve değirmen", 0.45f);
            BuildFarm(village);
            Progress("Orman kulübesi", 0.5f);
            BuildCabin(village);
            Progress("Özel evler", 0.52f);
            BuildSpecialHouses(village);

            Progress("Sandıklar ve dolaplar", 0.55f);
            BuildPickups();

            Progress("Uzun çimenlikler", 0.58f);
            BuildTallGrass(village);

            Progress("Orman", 0.6f);
            BuildForest();
            BuildForestContainers();
            BuildHaunts();

            Progress("Oyuncu ve canavarlar", 0.85f);
            var player = BuildPlayer(new Vector3(-8.5f, 0f, -2.5f), -109f);
            var respawn = new GameObject("Yeniden Doğma Noktası").transform;
            respawn.SetPositionAndRotation(OnTerrain(new Vector3(-8.5f, 0, -2.5f)) + Vector3.up * 0.1f, Quaternion.Euler(0, -109f, 0));
            BuildMonsters(gm);
            gm.respawnPoint = respawn;
            gm.materials = M.ForRuntime();

            var flow = managers.GetComponent<GameFlow>();
            flow.player = player;
            BuildMenuCamera(flow);
            BuildLighting(managers.GetComponent<Atmosphere>());

            Progress("Blender modelleri", 0.9f);
            ModelSkinner.Apply(M, new[] { village, containerRoot }, GameObject.Find("Orman").transform, GameObject.Find("Yaratıklar").transform);
            ModelSkinner.GrowGrass(terrain);

            Progress("Kaydediliyor", 0.95f);
            MarkStatic(village);
            MarkStatic(GameObject.Find("Orman").transform);
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("korkuOyn: oyun sahnesi oluşturuldu → " + ScenePath + ". Play'e bas!");
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }
    }

    static void Progress(string what, float p) => EditorUtility.DisplayProgressBar("korkuOyn: sahne kuruluyor", what, p);

    static void EnsureFolder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + name)) AssetDatabase.CreateFolder(parent, name);
    }

    static string NextId(string prefix) => prefix + (++idCounter);

    // ================= ARAZİ =================

    static void DefinePaths()
    {
        void Line(params Vector2[] pts) { for (int i = 0; i < pts.Length - 1; i++) paths.Add((pts[i], pts[i + 1])); }
        Line(new Vector2(0, -11), new Vector2(0, -55), new Vector2(-6, -95), new Vector2(-4, -135));   // güney yolu
        Line(new Vector2(0, 11), new Vector2(0, 66));                                                  // şapel yolu
        Line(new Vector2(11, -3), new Vector2(38, -10), new Vector2(60, -20));                         // değirmen yolu
        Line(new Vector2(-11, -4), new Vector2(-40, -18), new Vector2(-68, -34));                      // orman yolu
    }

    static float PathDistance(Vector2 p)
    {
        float best = float.MaxValue;
        foreach (var (a, b) in paths)
        {
            var ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
            best = Mathf.Min(best, Vector2.Distance(p, a + ab * t));
        }
        return best;
    }

    static float HeightAt(float x, float z)
    {
        float r = Mathf.Sqrt(x * x + z * z);
        float h = 0.6f + Mathf.PerlinNoise(x * 0.02f + 10f, z * 0.02f + 10f) * 2.2f;
        float village = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(48f, 24f, r));
        h = Mathf.Lerp(h, 1.0f + Mathf.PerlinNoise(x * 0.1f, z * 0.1f) * 0.25f, village);
        float dChapel = Vector2.Distance(new Vector2(x, z), new Vector2(0, 82));
        h += Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(30f, 10f, dChapel)) * 3f;
        // Kenarlarda yükselen tepeler: haritanın sonu görünmesin
        float hills = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(100f, 150f, r));
        h += hills * (20f + Mathf.PerlinNoise(x * 0.03f + 3f, z * 0.03f + 7f) * 16f);
        // Yollar hafif çukur
        float pd = PathDistance(new Vector2(x, z));
        h -= Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(3f, 0.5f, pd)) * 0.15f;
        return h;
    }

    static void BuildTerrain()
    {
        int res = 257;
        var data = new TerrainData { heightmapResolution = res };
        data.size = new Vector3(TerrainSize, TerrainHeight, TerrainSize);
        var heights = new float[res, res];
        for (int iz = 0; iz < res; iz++)
            for (int ix = 0; ix < res; ix++)
            {
                float x = -TerrainSize / 2 + ix / (float)(res - 1) * TerrainSize;
                float z = -TerrainSize / 2 + iz / (float)(res - 1) * TerrainSize;
                heights[iz, ix] = Mathf.Clamp01(HeightAt(x, z) / TerrainHeight);
            }
        data.SetHeights(0, 0, heights);

        // Dosya önce oluşturulur: yoksa boyanan yol ve orman dokuları kaydedilmiyor
        string path = Root + "/Generated/Arazi.asset";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(data, path);

        // Zemin dokuları
        var layers = new[]
        {
            Layer("Çimen", new Color(0.09f, 0.11f, 0.06f), new Color(0.14f, 0.15f, 0.08f), 9f, "Cimen", 3f),
            Layer("Toprak Yol", new Color(0.17f, 0.12f, 0.08f), new Color(0.24f, 0.18f, 0.12f), 5f, "Yol", 3.5f),
            Layer("Orman Zemini", new Color(0.07f, 0.06f, 0.04f), new Color(0.12f, 0.1f, 0.06f), 7f, "Orman", 3.5f),
            Layer("Kaya", new Color(0.2f, 0.2f, 0.19f), new Color(0.3f, 0.29f, 0.27f), 8f, "Kaya", 5f),
        };
        data.terrainLayers = layers;
        int ar = 256;
        data.alphamapResolution = ar;
        var alpha = new float[ar, ar, layers.Length];
        for (int iz = 0; iz < ar; iz++)
            for (int ix = 0; ix < ar; ix++)
            {
                float x = -TerrainSize / 2 + (ix + 0.5f) / ar * TerrainSize;
                float z = -TerrainSize / 2 + (iz + 0.5f) / ar * TerrainSize;
                float r = Mathf.Sqrt(x * x + z * z);
                float pd = PathDistance(new Vector2(x, z));
                float dirt = Mathf.Max(Mathf.InverseLerp(3.4f, 1.6f, pd), Mathf.InverseLerp(12f, 9f, r));
                dirt = Mathf.Max(dirt, Mathf.InverseLerp(26f, 18f, Vector2.Distance(new Vector2(x, z), new Vector2(0, 82))) * 0.5f);
                float forest = Mathf.InverseLerp(45f, 65f, r) * (1f - dirt);
                float steep = Mathf.InverseLerp(22f, 38f, data.GetSteepness((ix + 0.5f) / ar, (iz + 0.5f) / ar));
                float noise = Mathf.PerlinNoise(x * 0.15f, z * 0.15f) * 0.35f;
                float[] w = { Mathf.Max(0.05f, 1f - dirt - forest + noise * 0.3f), dirt, forest + noise * 0.4f * Mathf.InverseLerp(30f, 50f, r), steep * 1.5f };
                float sum = 0f;
                foreach (var v in w) sum += v;
                for (int l = 0; l < w.Length; l++) alpha[iz, ix, l] = w[l] / sum;
            }
        data.SetAlphamaps(0, 0, alpha);
        EditorUtility.SetDirty(data);

        var go = Terrain.CreateTerrainGameObject(data);
        go.name = "Arazi";
        go.transform.position = new Vector3(-TerrainSize / 2, 0f, -TerrainSize / 2);
        terrain = go.GetComponent<Terrain>();
        terrain.heightmapPixelError = 6f;
        terrain.basemapDistance = 60f;
        terrain.drawInstanced = true;
    }

    static TerrainLayer Layer(string name, Color a, Color b, float tile, string model, float modelTile)
    {
        int size = 256;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, true) { name = name, wrapMode = TextureWrapMode.Repeat };
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                // Döşenebilir gürültü: periyodik sinüs + perlin karışımı
                float u = x / (float)size * Mathf.PI * 2f, v = y / (float)size * Mathf.PI * 2f;
                float n = Mathf.PerlinNoise(Mathf.Cos(u) * 2f + 5f + Mathf.Sin(v), Mathf.Sin(u) * 2f + 5f + Mathf.Cos(v)) * 0.6f
                        + Mathf.PerlinNoise(Mathf.Cos(u) * 6f + 9f, Mathf.Sin(v) * 6f + 9f) * 0.4f;
                float speck = Random.value < 0.04f ? Random.Range(-0.25f, 0.25f) : 0f;
                // Alfa = parlaklık (smoothness). Düşük tutulmazsa zemin ayna gibi parlar ve beyaz görünür.
                var col = Color.Lerp(a, b, Mathf.Clamp01(n + speck));
                col.a = 0.04f + n * 0.08f;
                tex.SetPixel(x, y, col);
            }
        tex.Apply(true);
        string texPath = $"{Root}/Generated/Doku_{name}.asset";
        AssetDatabase.DeleteAsset(texPath);
        AssetDatabase.CreateAsset(tex, texPath);

        var layer = new TerrainLayer { diffuseTexture = tex, tileSize = new Vector2(tile, tile) };
        // Blender/scripts/doga_doku.py ile üretilen ayrıntılı zemin varsa o kullanılır
        var ground = ModelLibrary.Tex("Harita/Zemin_" + model);
        if (ground != null)
        {
            layer.diffuseTexture = ground;
            layer.normalMapTexture = ModelLibrary.Tex("Harita/Zemin_" + model + "_N", true);
            layer.normalScale = 0.8f;
            layer.tileSize = new Vector2(modelTile, modelTile);
        }
        string layerPath = $"{Root}/Generated/Katman_{name}.terrainlayer";
        AssetDatabase.DeleteAsset(layerPath);
        AssetDatabase.CreateAsset(layer, layerPath);
        return layer;
    }

    static float Ground(float x, float z) => terrain.SampleHeight(new Vector3(x, 0, z)) + terrain.transform.position.y;
    static Vector3 OnTerrain(Vector3 p) => new Vector3(p.x, Ground(p.x, p.z), p.z);

    /// <summary>Bina gibi geniş nesneler için: köşelerdeki en alçak noktaya oturt (havada kalmasın).</summary>
    static Vector3 OnTerrainMin(Vector3 p, float radius)
    {
        float y = Ground(p.x, p.z);
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI / 4f;
            y = Mathf.Min(y, Ground(p.x + Mathf.Cos(a) * radius, p.z + Mathf.Sin(a) * radius));
        }
        return new Vector3(p.x, y - 0.05f, p.z);
    }

    static void Occupy(Vector3 p, float r) => occupied.Add((new Vector2(p.x, p.z), r));

    static bool IsFree(Vector3 p, float r, float pathMargin = 2.5f)
    {
        var c = new Vector2(p.x, p.z);
        if (PathDistance(c) < r + pathMargin) return false;
        foreach (var (oc, or) in occupied)
            if (Vector2.Distance(c, oc) < r + or) return false;
        return true;
    }

    static float FaceCenter(Vector3 p) => Mathf.Atan2(-p.x, -p.z) * Mathf.Rad2Deg;

    static void BuildBounds()
    {
        var parent = new GameObject("Görünmez Sınır").transform;
        int n = 48;
        float r = 122f;
        for (int i = 0; i < n; i++)
        {
            float a = i * Mathf.PI * 2f / n;
            var wall = new GameObject("Duvar");
            wall.transform.SetParent(parent);
            wall.transform.position = new Vector3(Mathf.Cos(a) * r, 15f, Mathf.Sin(a) * r);
            wall.transform.rotation = Quaternion.Euler(0, -a * Mathf.Rad2Deg, 0);
            var box = wall.AddComponent<BoxCollider>();
            box.size = new Vector3(2f, 60f, 2f * Mathf.PI * r / n + 2f);
        }
    }

    // ================= KÖY =================

    static UpgradeStation MakeStation(Transform parent, string id, string name, Vector3 pos, float rotY,
                                      ItemRequirement[] items, ItemType[] tools, int reward, float safeRadius,
                                      Vector3 colliderCenter, Vector3 colliderSize)
    {
        var t = Group(parent, name, pos, rotY);
        var col = t.gameObject.AddComponent<BoxCollider>();
        col.isTrigger = true;
        col.center = colliderCenter;
        col.size = colliderSize;
        var st = t.gameObject.AddComponent<UpgradeStation>();
        st.id = id;
        st.displayName = name;
        st.requiredItems = new List<ItemRequirement>(items ?? new ItemRequirement[0]);
        st.requiredTools = new List<ItemType>(tools ?? new ItemType[0]);
        st.coinReward = reward;
        st.brokenVisual = Group(t, "Yıkık", Vector3.zero).gameObject;
        st.fixedVisual = Group(t, "Onarılmış", Vector3.zero).gameObject;
        st.fixedVisual.SetActive(false);
        var zone = t.gameObject.AddComponent<SafeZone>();
        zone.radius = safeRadius;
        zone.active = false;
        st.safeZone = zone;
        return st;
    }

    static ItemRequirement Req(ItemType t, int n) => new ItemRequirement { item = t, count = n };

    /// <summary>Köydeki sıradan evler (kapları duvar diplerine koymak için).</summary>
    static readonly List<(Transform t, PropFactory.HouseOptions o, List<PropFactory.Slot> slots)> houses = new List<(Transform, PropFactory.HouseOptions, List<PropFactory.Slot>)>();

    static void BuildVillage(Transform village)
    {
        houses.Clear();
        // Meydan: kaldırım taşları, kuyu, banklar, ilan tahtası, yön tabelası
        var square = Group(village, "Meydan", OnTerrain(Vector3.zero));
        for (int i = 0; i < 140; i++)
        {
            Vector2 p = Random.insideUnitCircle * 10f;
            if (p.magnitude < 2.2f) continue;
            Box(square, new Vector3(p.x, 0.03f, p.y), new Vector3(Random.Range(0.4f, 0.8f), 0.08f, Random.Range(0.4f, 0.8f)), Random.value < 0.5f ? M.cobble : M.stone, new Vector3(0, Random.Range(0, 90), 0));
        }

        var well = MakeStation(village, "kuyu", "Kuyu", OnTerrain(Vector3.zero), 0f,
            new[] { Req(ItemType.Halat, 1), Req(ItemType.Tahta, 2) }, null, 3, 6f, new Vector3(0, 1f, 0), new Vector3(3f, 2f, 3f));
        PropFactory.WellBroken(well.brokenVisual.transform);
        PropFactory.WellFixed(well.fixedVisual.transform);
        Occupy(Vector3.zero, 3f);

        for (int i = 0; i < 4; i++)
        {
            float a = i * 90f + 45f;
            var p = Quaternion.Euler(0, a, 0) * new Vector3(0, 0, 6.5f);
            PropFactory.Bench(square, p - square.position + OnTerrain(p) - p, a + 180f);
        }
        PropFactory.NoticeBoard(village, OnTerrain(new Vector3(-5.5f, 0, 6.5f)), 140f);
        Occupy(new Vector3(-5.5f, 0, 6.5f), 1.5f);
        PropFactory.SignPost(village, OnTerrain(new Vector3(4.5f, 0, -8.5f)), 0f,
            new[] { "ŞAPEL", "DEĞİRMEN", "ORMAN" }, new[] { 0f, 100f, 250f });

        // Fener direkleri
        LampStation(village, "fener_meydan", "Meydan feneri", new Vector3(7.5f, 0, 6.5f), 3);
        LampStation(village, "fener_guney", "Güney yolu feneri", new Vector3(2.2f, 0, -44f), 4);
        LampStation(village, "fener_sapel", "Şapel yolu feneri", new Vector3(2.2f, 0, 44f), 4);

        // Dükkân
        var shopPos = OnTerrainMin(new Vector3(-16f, 0, -5f), 4f);
        PropFactory.Shop(village, shopPos, FaceCenter(new Vector3(-16f, 0, -5f)), out _);
        Occupy(new Vector3(-16f, 0, -5f), 6.5f);

        // Yıkık evler (onarım noktaları)
        RuinStation(village, "ev_dogu", "Yıkık ev (doğu)", new Vector3(25f, 0, 15f));
        RuinStation(village, "ev_bati", "Yıkık ev (batı)", new Vector3(-23f, 0, 22f));

        // Diğer evler meydanın çevresinde
        float[] angles = { 22, 48, 128, 150, 168, 196, 222, 245, 292, 318, 338, 75, 265 };
        int lit = 0;
        foreach (float ang in angles)
        {
            float rad = Random.Range(21f, 31f);
            var p = Quaternion.Euler(0, ang, 0) * new Vector3(0, 0, rad);
            if (!IsFree(p, 5f, 1.5f)) { p = Quaternion.Euler(0, ang + 8f, 0) * new Vector3(0, 0, rad + 4f); if (!IsFree(p, 5f, 1.5f)) continue; }
            var o = new PropFactory.HouseOptions
            {
                width = Random.Range(5.2f, 7.2f), depth = Random.Range(5.4f, 7.4f), wallHeight = Random.Range(2.7f, 3.6f),
                roofHeight = Random.Range(1.6f, 2.9f), redRoof = Random.value < 0.35f, wall = RandomWall(),
                porch = Random.value < 0.35f,
            };
            o.annex = o.width < 6.2f && Random.value < 0.4f;
            o.lit = lit < 3 && rad < 26f && Random.value < 0.5f;
            if (o.lit) lit++;
            o.abandoned = !o.lit && Random.value < 0.75f;
            // Bütün köy evlerine girilebilir; birkaçının kapısı kilitli (anahtar ya da maymuncuk)
            o.enterable = true;
            o.locked = houses.Count == 2 || houses.Count == 7;
            var house = PropFactory.House(village, "Ev", OnTerrainMin(p, 3.5f), FaceCenter(p) + Random.Range(-8f, 8f), o);
            var slots = PropFactory.FurnishSmallHouse(house, o, o.wall);
            foreach (var door in house.GetComponentsInChildren<Door>()) door.id = NextId("kapi_");
            houses.Add((house, o, slots));
            Occupy(p, 5.2f);
        }

        // Çamaşır ipleri, fıçılar, sandıklar, arabalar
        PropFactory.LaundryLine(village, OnTerrain(new Vector3(14f, 0, -16f)), 30f);
        PropFactory.LaundryLine(village, OnTerrain(new Vector3(-13f, 0, 16f)), -20f);
        Occupy(new Vector3(14f, 0, -16f), 3f);
        Occupy(new Vector3(-13f, 0, 16f), 3f);
        for (int i = 0; i < 26; i++)
        {
            var p = Quaternion.Euler(0, Random.Range(0f, 360f), 0) * new Vector3(0, 0, Random.Range(11f, 36f));
            if (!IsFree(p, 0.8f, 1.2f)) continue;
            // Açılamayan fıçı ve sandık koymuyoruz (açılanlarla karışmasın); onlar Toplanabilirler bölümünde.
            int k = Random.Range(0, 2);
            if (k == 0) PropFactory.Sack(village, OnTerrain(p));
            else PropFactory.WoodPile(village, OnTerrain(p), Random.Range(0, 360));
            Occupy(p, 1.2f);
        }
        PropFactory.Cart(village, OnTerrain(new Vector3(-5f, 0, -70f)), 20f, true);
        Occupy(new Vector3(-5f, 0, -70f), 3f);
        PropFactory.Cart(village, OnTerrain(new Vector3(10f, 0, 9f)), -60f, false);
        Occupy(new Vector3(10f, 0, 9f), 2.5f);

        // Köy girişi tabelası ve çitler
        var gate = Group(village, "Köy Girişi", OnTerrain(new Vector3(-5f, 0, -98f)), 0f);
        foreach (var s in new[] { -1f, 1f }) Box(gate, new Vector3(s * 3.2f, 2f, 0), new Vector3(0.3f, 4f, 0.3f), M.timber, default, true);
        Box(gate, new Vector3(0, 3.8f, 0), new Vector3(7f, 0.25f, 0.25f), M.timber);
        var gateSign = Group(gate, "Tabela", new Vector3(0, 3.3f, 0.05f));
        gateSign.localRotation = Quaternion.Euler(0, 0, 4);
        Box(gateSign, Vector3.zero, new Vector3(3.3f, 0.74f, 0.08f), M.darkWood);
        PropFactory.SignQuad(gateSign, new Vector3(0, 0, -0.042f), Vector3.zero, new Vector2(3.2f, 0.7f), "karacam");
        PropFactory.SignQuad(gateSign, new Vector3(0, 0, 0.042f), new Vector3(0, 180, 0), new Vector2(3.2f, 0.7f), "karacam");
        foreach (var s in new[] { -1f, 1f })
            Cyl(gate, new Vector3(s * 1.3f, 3.72f, 0.05f), 0.03f, 0.18f, M.rope);
        PropFactory.WoodFence(village, OnTerrain(new Vector3(-9f, 0, -97f)), OnTerrain(new Vector3(-22f, 0, -92f)), 0.3f);
        PropFactory.WoodFence(village, OnTerrain(new Vector3(-1f, 0, -97f)), OnTerrain(new Vector3(12f, 0, -93f)), 0.3f);
        for (int i = 0; i < 6; i++)
        {
            float z = -20f - i * 12f;
            PropFactory.WoodFence(village, OnTerrain(new Vector3(-4f, 0, z)), OnTerrain(new Vector3(-4f, 0, z - 9f)), 0.25f);
        }
    }

    static void LampStation(Transform parent, string id, string name, Vector3 pos, int reward)
    {
        var st = MakeStation(parent, id, name, OnTerrain(pos), 0f, new[] { Req(ItemType.TamirCantasi, 1), Req(ItemType.GazYagi, 1) }, null, reward, 7f,
            new Vector3(0, 1.5f, 0), new Vector3(1.2f, 3f, 1.2f));
        PropFactory.LampPostBroken(st.brokenVisual.transform);
        PropFactory.LampPostFixed(st.fixedVisual.transform, out _);
        Occupy(pos, 1.5f);
    }

    static void RuinStation(Transform parent, string id, string name, Vector3 pos)
    {
        var o = new PropFactory.HouseOptions { width = 6f, depth = 6.5f, wallHeight = 3f, roofHeight = 2.2f, lit = true, redRoof = true };
        var st = MakeStation(parent, id, name, OnTerrainMin(pos, 4f), FaceCenter(pos),
            new[] { Req(ItemType.Tahta, 4), Req(ItemType.Civi, 6) }, new[] { ItemType.Cekic }, 5, 8f, new Vector3(0, 1.5f, 0f), new Vector3(7.6f, 3f, 8.2f));
        PropFactory.RuinedHouse(st.brokenVisual.transform, o);
        PropFactory.BuildHouseBody(st.fixedVisual.transform, o);
        Occupy(pos, 5.5f);
    }

    // ================= ŞAPEL VE MEZARLIK =================

    static void BuildChapelArea(Transform village)
    {
        var center = new Vector3(0, 0, 82f);
        var st = MakeStation(village, "sapel", "Şapel çanı", OnTerrainMin(center, 6f), 180f,
            new[] { Req(ItemType.Halat, 1), Req(ItemType.Civi, 4), Req(ItemType.Tahta, 2), Req(ItemType.Mum, 2) }, new[] { ItemType.Cekic }, 8, 14f,
            new Vector3(0, 2f, 8.5f), new Vector3(4f, 4f, 2f));
        PropFactory.Chapel(st.transform);
        PropFactory.BellBroken(st.brokenVisual.transform);
        PropFactory.BellFixed(st.fixedVisual.transform);
        Occupy(center, 10f);
        Occupy(center + new Vector3(0, 0, 8f), 4f);

        var yard = new GameObject("Mezarlık").transform;
        yard.SetParent(village);
        // Demir çit, önde kapı boşluğu (köye bakan taraf: güney)
        Vector3 C(float x, float z) => OnTerrain(new Vector3(x, 0, z));
        PropFactory.IronFence(yard, C(-24, 60), C(-2.5f, 60));
        PropFactory.IronFence(yard, C(2.5f, 60), C(24, 60));
        PropFactory.IronFence(yard, C(24, 60), C(24, 104));
        PropFactory.IronFence(yard, C(-24, 104), C(-24, 60));
        PropFactory.IronFence(yard, C(24, 104), C(-24, 104));
        foreach (var s in new[] { -1f, 1f }) Box(yard, C(s * 2.6f, 60) + new Vector3(0, 1.2f, 0), new Vector3(0.4f, 2.4f, 0.4f), M.darkStone, default, true);

        int kind = 0;
        for (float z = 64f; z < 102f; z += 3.2f)
            for (float x = -21f; x <= 21f; x += 2.6f)
            {
                var p = new Vector3(x + Random.Range(-0.5f, 0.5f), 0, z + Random.Range(-0.6f, 0.6f));
                if (Mathf.Abs(p.x) < 7f && p.z > 70f && p.z < 98f) continue; // şapel
                if (Mathf.Abs(p.x) < 2.5f) continue;                            // orta yol
                if (Random.value < 0.35f) continue;
                if (Random.value < 0.04f) { PropFactory.OpenGrave(yard, OnTerrain(p), Random.Range(-10f, 10f)); continue; }
                PropFactory.Tombstone(yard, OnTerrain(p), 180f + Random.Range(-10f, 10f), kind++ + Random.Range(0, 3));
            }
        foreach (var p in new[] { new Vector3(-18f, 0, 66f), new Vector3(19f, 0, 92f), new Vector3(-15f, 0, 99f), new Vector3(12f, 0, 63f) })
            PropFactory.DeadTree(yard, OnTerrain(p), Random.Range(1.1f, 1.5f));
        Occupy(new Vector3(0, 0, 82f), 26f);
    }

    // ================= ÇİFTLİK VE DEĞİRMEN =================

    static Transform barn;
    static readonly Vector3 millPos = new Vector3(66f, 0, -27f);

    static void BuildFarm(Transform village)
    {
        var mill = millPos;
        var st = MakeStation(village, "degirmen", "Değirmen", OnTerrainMin(mill, 3.4f), FaceCenter(mill) + 40f,
            new[] { Req(ItemType.TamirCantasi, 1), Req(ItemType.Civi, 4), Req(ItemType.Tahta, 3), Req(ItemType.GazYagi, 1) }, new[] { ItemType.Cekic }, 6, 11f,
            new Vector3(0, 2f, 0f), new Vector3(8.4f, 4f, 8.4f));
        PropFactory.WindmillBase(st.transform);
        PropFactory.WindmillSails(st.brokenVisual.transform, false);
        PropFactory.WindmillSails(st.fixedVisual.transform, true);
        PropFactory.HangingLantern(st.fixedVisual.transform, new Vector3(0.9f, 2.4f, 3.6f), true);
        Occupy(mill, 9f);

        var farm = new GameObject("Çiftlik").transform;
        farm.SetParent(village);
        var barnPos = new Vector3(42f, 0, -44f);
        barn = PropFactory.Barn(farm, OnTerrainMin(barnPos, 6f), FaceCenter(barnPos) - 20f);
        Occupy(barnPos, 9f);

        void FieldAt(Vector3 c, float rot, float w, float d)
        {
            PropFactory.Field(farm, OnTerrain(c), rot, w, d);
            Occupy(c, Mathf.Max(w, d) * 0.55f);
            var q = Quaternion.Euler(0, rot, 0);
            Vector3 P(float x, float z) => OnTerrain(c + q * new Vector3(x, 0, z));
            PropFactory.WoodFence(farm, P(-w / 2 - 1, -d / 2 - 1), P(w / 2 + 1, -d / 2 - 1));
            PropFactory.WoodFence(farm, P(w / 2 + 1, -d / 2 - 1), P(w / 2 + 1, d / 2 + 1));
            PropFactory.WoodFence(farm, P(w / 2 + 1, d / 2 + 1), P(-w / 2 - 1, d / 2 + 1));
            PropFactory.Scarecrow(farm, P(Random.Range(-w / 4, w / 4), Random.Range(-d / 4, d / 4)), Random.Range(0, 360));
        }
        FieldAt(new Vector3(48f, 0, 2f), 8f, 14f, 18f);
        FieldAt(new Vector3(78f, 0, 0f), -12f, 12f, 16f);
        FieldAt(new Vector3(30f, 0, -28f), 20f, 10f, 12f);

        PropFactory.HayStack(farm, OnTerrain(new Vector3(56f, 0, -40f)));
        PropFactory.HayStack(farm, OnTerrain(new Vector3(60f, 0, -46f)));
        PropFactory.HayBale(farm, OnTerrain(new Vector3(72f, 0, -16f)), 40f);
        PropFactory.HayBale(farm, OnTerrain(new Vector3(74f, 0, -18f)), 70f);
        Occupy(new Vector3(58f, 0, -43f), 4f);
        Occupy(new Vector3(73f, 0, -17f), 2.5f);
    }

    // ================= ORMAN KULÜBESİ =================

    static void BuildCabin(Transform village)
    {
        var p = new Vector3(-74f, 0, -38f);
        PropFactory.Cabin(village, OnTerrainMin(p, 4f), FaceCenter(p) - 15f);
        Occupy(p, 7f);
        var camp = new Vector3(-62f, 0, -52f);
        var fire = Group(village, "Sönmüş Ateş", OnTerrain(camp));
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI / 4f;
            Box(fire, new Vector3(Mathf.Cos(a) * 0.7f, 0.1f, Mathf.Sin(a) * 0.7f), Vector3.one * 0.3f, M.stone, new Vector3(0, a * 50f, 0));
        }
        for (int i = 0; i < 4; i++) Cyl(fire, new Vector3(0, 0.12f, 0), 0.12f, 0.9f, M.ash, new Vector3(80, i * 45f, 0));
        PropFactory.FallenLog(village, OnTerrain(camp + new Vector3(1.8f, 0, 0.5f)), 80f);
        Occupy(camp, 3f);
    }

    // ================= TOPLANABİLİRLER =================

    // ================= ÖZEL EVLER =================

    static Transform whisperHouse;
    static List<PropFactory.Slot> whisperSlots;

    /// <summary>Köyün biraz dışında, olaylı özel evler. (Aşama 3: fısıltılı ev)</summary>
    static void BuildSpecialHouses(Transform village)
    {
        var o = new PropFactory.HouseOptions
        {
            width = 8f, depth = 8f, wallHeight = 3.0f, roofHeight = 2.5f, redRoof = false,
            abandoned = true, lit = false, enterable = true, sideDoor = true,
        };
        var p = FindHouseSpot(new[] { 315f, 300f, 330f, 285f, 345f, 270f }, 38f, 50f, 6.8f);
        whisperHouse = PropFactory.House(village, "Fısıltılı Ev", OnTerrainMin(p, 5.5f), FaceCenter(p), o);
        whisperSlots = PropFactory.FurnishWhisperHouse(whisperHouse, o, o.wall);
        foreach (var door in whisperHouse.GetComponentsInChildren<Door>()) door.id = NextId("kapi_");
        Occupy(p, 7f);

        var ev = whisperHouse.gameObject.AddComponent<WhisperHouse>();
        ev.id = "ev_fisilti";
        ev.titleTr = "Fısıltılı ev";
        ev.titleEn = "The whispering house";
        ev.boundsCenter = new Vector3(0, 0.45f + 1.5f, 0);
        ev.boundsHalf = new Vector3(o.width / 2 - 0.15f, 1.6f, o.depth / 2 - 0.15f);
        ev.coinReward = 8;
        ev.letterPage = 0; // dedenin mektubunun 1. sayfası
        foreach (var door in whisperHouse.GetComponentsInChildren<Door>())
            if (door.name == "Ön Kapı") ev.frontDoor = door;
        var zone = whisperHouse.gameObject.AddComponent<SafeZone>();
        zone.radius = 6f;
        ev.safeZone = zone;
        ev.solvedLights = new[]
        {
            PointLight(whisperHouse, new Vector3(0, 2.6f, 1.5f), new Color(1f, 0.65f, 0.35f), 7f, 1.2f),
            PointLight(whisperHouse, new Vector3(0, 2.6f, -2.2f), new Color(1f, 0.65f, 0.35f), 7f, 0.9f),
        };

        BuildMansion(village);
        BuildOtherHouses(village);
    }

    // ---------- Aşama 5: diğer altı ev ----------

    static readonly List<(Transform t, PropFactory.HouseOptions o, List<PropFactory.Slot> slots, HouseEvent ev)> eventHouses =
        new List<(Transform, PropFactory.HouseOptions, List<PropFactory.Slot>, HouseEvent)>();

    /// <summary>Köyün dışında, bir olay evi kurar ve döşer. Kaplar sonra FillSpecialHouses'ta konur.</summary>
    static T EventHouse<T>(Transform village, string name, float[] angles, float rMin, float rMax, PropFactory.HouseOptions o,
                           string id, string titleTr, string titleEn, int page, int coins) where T : HouseEvent
    {
        o.enterable = true;
        o.abandoned = true;
        float size = Mathf.Max(o.width, o.depth) * 0.6f + (o.annex ? 1.5f : 0f) + 1.5f;
        var p = FindHouseSpot(angles, rMin, rMax, size);
        var t = PropFactory.House(village, name, OnTerrainMin(p, size * 0.8f), FaceCenter(p), o);
        var slots = IsLarge(o) ? PropFactory.FurnishLargeHouse(t, o, o.wall) : PropFactory.FurnishSmallHouse(t, o, o.wall);
        foreach (var door in t.GetComponentsInChildren<Door>()) door.id = NextId("kapi_");
        Occupy(p, size + 0.5f);

        var ev = t.gameObject.AddComponent<T>();
        ev.id = id;
        ev.titleTr = titleTr;
        ev.titleEn = titleEn;
        ev.letterPage = page;
        ev.coinReward = coins;
        ev.boundsCenter = new Vector3(0, 0.45f + 1.5f, 0);
        ev.boundsHalf = new Vector3(o.width / 2 - 0.15f, 1.6f, o.depth / 2 - 0.15f);
        foreach (var door in t.GetComponentsInChildren<Door>())
            if (door.name == "Ön Kapı") ev.frontDoor = door;
        var zone = t.gameObject.AddComponent<SafeZone>();
        zone.radius = Mathf.Max(o.width, o.depth) * 0.75f;
        ev.safeZone = zone;
        ev.solvedLights = new[]
        {
            PointLight(t, new Vector3(0, 0.45f + o.wallHeight - 0.5f, o.depth * 0.2f), new Color(1f, 0.65f, 0.35f), 6f, 1.1f),
            PointLight(t, new Vector3(0, 0.45f + o.wallHeight - 0.5f, -o.depth * 0.3f), new Color(1f, 0.65f, 0.35f), 5f, 0.8f),
        };
        // Görev zinciri: kapılar tahtalı başlar
        foreach (var door in t.GetComponentsInChildren<Door>()) GateDoor(door, ev);
        eventHouses.Add((t, o, slots, ev));
        return ev;
    }

    /// <summary>Olay eşyasının durduğu masadaki rastgele notu kaldır (günlükle karışmasın).</summary>
    static void ClearNotesNear(Transform house, Vector3 local)
    {
        var world = house.TransformPoint(local);
        foreach (var n in house.GetComponentsInChildren<ReadableNote>())
            if (Vector3.Distance(n.transform.position, world) < 1.2f) Object.DestroyImmediate(n.gameObject);
    }

    static bool IsLarge(PropFactory.HouseOptions o) => o.width >= 7.4f;

    /// <summary>Kapıya çakılı tahtalar: görev sırası gelene kadar kapı açılmaz.</summary>
    static void GateDoor(Door door, HouseEvent gate)
    {
        door.gate = gate;
        var b = Group(door.transform, "Çakılı Tahtalar", new Vector3(0, 0, 0.2f));
        Box(b, new Vector3(0, 1.5f, 0), new Vector3(1.55f, 0.2f, 0.05f), M.wood, new Vector3(0, 0, 22f));
        Box(b, new Vector3(0, 1.5f, 0.02f), new Vector3(1.55f, 0.2f, 0.05f), M.darkWood, new Vector3(0, 0, -20f));
        Box(b, new Vector3(0, 0.75f, 0), new Vector3(1.5f, 0.18f, 0.05f), M.wood, new Vector3(0, 0, 6f));
        for (int i = 0; i < 6; i++) Ball(b, new Vector3(Random.Range(-0.6f, 0.6f), Random.Range(0.7f, 1.6f), 0.04f), Vector3.one * 0.035f, M.metal);
        door.boards = b.gameObject;
    }

    /// <summary>Görev sırası: önce şu onarım, sonra önceki ev.</summary>
    static void Chain(HouseEvent ev, int order, string station, HouseEvent previous)
    {
        ev.questOrder = order;
        ev.requiredStation = station;
        ev.previous = previous;
    }

    static Material RandomWall()
    {
        float r = Random.value;
        return r < 0.3f ? M.plaster : r < 0.55f ? M.plasterDirty : r < 0.75f ? M.stone : r < 0.88f ? M.wood : M.darkStone;
    }

    static PropFactory.HouseOptions SmallOptions(float w, float d) => new PropFactory.HouseOptions
    {
        width = w, depth = d, wallHeight = Random.Range(3.0f, 3.5f), roofHeight = Random.Range(1.9f, 2.8f), redRoof = Random.value < 0.4f,
        wall = RandomWall(), porch = Random.value < 0.5f, annex = Random.value < 0.5f,
    };

    static EventSpot Spot(MonoBehaviour owner, Transform parent, string name, Vector3 local, Vector3 size, string key, string tr, string en)
    {
        var s = PropFactory.Spot(parent, name, local, size, key, tr, en);
        s.owner = owner;
        return s;
    }

    /// <summary>
    /// Kilitli ev (vuruşlar), cinli ev (dedektör + tütsü), Ayşe'nin evi (değirmen ambarı),
    /// Mehmet'in evi (ahırın samanı), Elif'in evi (ayna), muhtarın evi (radyo).
    /// </summary>
    static void BuildOtherHouses(Transform village)
    {
        eventHouses.Clear();
        const float plinth = 0.45f, k = PropFactory.WallThick;
        float y = plinth + 0.05f;

        // 1) Kilitli ev: kapı kilitli, içeride dolaptan vuruşlar
        {
            var o = SmallOptions(8f, 7.4f);
            o.locked = true;
            EventHouse<KnockHouse>(village, "Kilitli Ev", new[] { 200f, 190f, 212f, 222f }, 40f, 56f, o, "ev_kilitli", "Kilitli ev", "The locked house", 1, 7);
        }

        // 2) Cinli ev: ocak, ayna, beşik, yatak; biri doğru yer
        {
            var o = SmallOptions(8.6f, 8f);
            o.annex = true;
            var ev = EventHouse<HauntedHouse>(village, "Cinli Ev", new[] { 262f, 250f, 275f, 286f }, 40f, 56f, o, "ev_cinli", "Cinli ev", "The haunted house", 2, 9);
            var t = ev.transform;
            float w = o.width, d = o.depth, zp = -d * 0.1f;
            // Ön sağ köşedeki sandık yerine ocak
            var slots = eventHouses[eventHouses.Count - 1].slots;
            slots.RemoveAll(sl => sl.pos.x > 0 && sl.pos.z > 0);
            var stovePos = new Vector3(w / 2 - k - 0.45f, y, d / 2 - k - 0.6f);
            PropFactory.Stove(t, stovePos, -90f);
            var mirrorPos = new Vector3(IsLarge(o) ? 0f : -w * 0.12f, plinth + 1.5f, zp + k / 2);
            PropFactory.Mirror(t, mirrorPos, 0f).SetActive(false);
            var cradlePos = new Vector3(w / 2 - k - 0.7f, y, zp - 0.8f);
            PropFactory.Cradle(t, cradlePos, 90f);
            var bedPos = new Vector3(-w / 2 + k + 1.0f, y + 0.5f, -d / 2 + k + 0.5f);
            ev.spots = new[]
            {
                Spot(ev, t, "Olay: Ocak", stovePos + new Vector3(0, 0.6f, 0), new Vector3(0.9f, 1.4f, 0.9f), "ocak", "Ocak", "Stove"),
                Spot(ev, t, "Olay: Ayna", mirrorPos + new Vector3(0, 0, 0.2f), new Vector3(0.8f, 1.2f, 0.4f), "ayna", "Ayna", "Mirror"),
                Spot(ev, t, "Olay: Beşik", cradlePos + new Vector3(0, 0.5f, 0), new Vector3(1.0f, 1.0f, 0.7f), "besik", "Beşik", "Cradle"),
                Spot(ev, t, "Olay: Yatak", bedPos, new Vector3(2.0f, 0.7f, 1.0f), "yatak", "Yatak", "Bed"),
            };
            ev.correct = Random.Range(0, ev.spots.Length);
        }

        // 3) Ayşe'nin evi: duvar çizimleri → değirmenin un ambarı
        {
            var o = SmallOptions(6.8f, 7f);
            o.porch = true;
            var ev = EventHouse<RescueHouse>(village, "Ayşe'nin Evi", new[] { 160f, 170f, 150f, 178f }, 40f, 56f, o, "ev_ayse", "Ayşe'nin evi", "Ayşe's house", 3, 8);
            ev.who = RescueHouse.Who.Ayse;
            var t = ev.transform;
            float w = o.width, d = o.depth;
            var drawPos = new Vector3(-w / 2 + 1.3f, plinth + 1.25f, -d / 2 + k);
            PropFactory.WallDrawings(t, drawPos, 0f);
            ev.clue = Spot(ev, t, "Olay: Çizimler", drawPos + new Vector3(0, 0, 0.25f), new Vector3(1.8f, 1.1f, 0.5f), "cizim", "Duvardaki çizimlere bak", "Look at the drawings on the wall");
            // Değirmenin yanında, köye bakan tarafta ambar kapağı
            var toCenter = (-millPos).normalized;
            var side = new Vector3(toCenter.z, 0, -toCenter.x);
            var hatch = millPos + toCenter * 5.4f + side * 2.4f;
            var hatchRoot = Group(village, "Un Ambarı", OnTerrain(hatch), FaceCenter(hatch));
            PropFactory.Trapdoor(hatchRoot, Vector3.zero, 0f);
            ev.hideout = Spot(ev, hatchRoot, "Olay: Ambar Kapağı", new Vector3(0, 0.3f, 0), new Vector3(1.5f, 0.6f, 1.3f), "kapak", "Ambar kapağı", "Cellar hatch");
            Occupy(hatch, 1.5f);
            var ayse = PropFactory.Villager(village, "Ayşe (kurtarıldı)", OnTerrain(new Vector3(-3.0f, 0, 3.4f)), FaceCenter(new Vector3(-3f, 0, 3.4f)) + 180f, true, M.barnRed);
            var npc = ayse.gameObject.AddComponent<Npc>();
            npc.nameTr = "Ayşe"; npc.nameEn = "Ayşe";
            npc.linesTr = new[]
            {
                "Deden her gece gelip kapağa üç kez vururdu. Sonra bir gece gelmedi.",
                "Onlar ışığı sevmez... ama ışık bitince beklemezler.",
                "Konağın kapısında dedenin mührü var. Bütün sayfaları bulursan açılır.",
            };
            npc.linesEn = new[]
            {
                "Your grandfather knocked on the hatch three times every night. Then one night he didn't come.",
                "They don't like light... but when the light runs out, they stop waiting.",
                "Your grandfather's seal is on the mansion door. It opens if you find all the pages.",
            };
            ev.showWhenSolved = new[] { ayse.gameObject };
        }

        // 4) Mehmet'in evi: günlük → ahırın arkasındaki saman deliği
        {
            var o = SmallOptions(8.4f, 7.6f);
            o.wall = M.wood;
            var ev = EventHouse<RescueHouse>(village, "Mehmet'in Evi", new[] { 62f, 72f, 52f, 82f }, 34f, 48f, o, "ev_mehmet", "Mehmet'in evi", "Mehmet's house", 4, 8);
            ev.who = RescueHouse.Who.Mehmet;
            ev.givesDetectorPart = true;
            var t = ev.transform;
            float w = o.width, d = o.depth;
            var bookPos = new Vector3(-w / 2 + k + 0.6f, y + 0.8f, d / 2 - k - 0.75f);
            Box(t, bookPos, new Vector3(0.22f, 0.05f, 0.3f), M.leather, new Vector3(0, 12f, 0));
            Box(t, bookPos + new Vector3(0, 0.03f, 0), new Vector3(0.2f, 0.01f, 0.28f), M.paper, new Vector3(0, 12f, 0));
            ClearNotesNear(t, bookPos);
            ev.clue = Spot(ev, t, "Olay: Günlük", bookPos, new Vector3(0.7f, 0.4f, 0.7f), "gunluk", "Mehmet'in günlüğünü oku", "Read Mehmet's diary");
            var hay = barn != null ? barn.TransformPoint(new Vector3(5.8f, 0, -4.6f)) : new Vector3(50f, 0, -50f);
            var hayRoot = Group(village, "Saman Deliği", OnTerrain(hay), barn != null ? barn.eulerAngles.y : 0f);
            PropFactory.HayHole(hayRoot, Vector3.zero, 0f);
            ev.hideout = Spot(ev, hayRoot, "Olay: Saman", new Vector3(0, 0.4f, 0), new Vector3(1.8f, 0.8f, 1.4f), "saman", "Saman yığını", "Hay pile");
            Occupy(hay, 1.6f);
            var mehmet = PropFactory.Villager(village, "Mehmet (kurtarıldı)", OnTerrain(new Vector3(3.6f, 0, -2.8f)), FaceCenter(new Vector3(3.6f, 0, -2.8f)) + 180f, false, M.cloth);
            var npc = mehmet.gameObject.AddComponent<Npc>();
            npc.nameTr = "Mehmet"; npc.nameEn = "Mehmet";
            npc.linesTr = new[]
            {
                "O aleti dedenle birlikte yaptık. Bir parçasını mezarlıktaki kilitli sandığa sakladı.",
                "Cinli evde görünmeyen bir şey yaşıyor. Dedektör yaklaştıkça hızlı tıklar. Doğru yerde tütsü yak.",
                "Ahdin defteri muhtardaydı. Muhtar her gece radyosunu dinlerdi... bir şeyi dinlerdi.",
            };
            npc.linesEn = new[]
            {
                "Your grandfather and I built that device. He hid one part in a locked chest in the graveyard.",
                "Something invisible lives in the haunted house. The detector clicks faster as you get closer. Burn incense in the right spot.",
                "The headman kept the pact's ledger. He listened to his radio every night... listened to something.",
            };
            ev.showWhenSolved = new[] { mehmet.gameObject };
        }

        // 5) Elif'in evi: ayna; arkanı dönmeden çık
        {
            var o = SmallOptions(7.6f, 7.2f);
            o.annex = false;
            var ev = EventHouse<MirrorHouse>(village, "Elif'in Evi", new[] { 340f, 350f, 330f, 2f }, 40f, 54f, o, "ev_elif", "Elif'in evi", "Elif's house", 5, 8);
            var t = ev.transform;
            float w = o.width, d = o.depth, zp = -d * 0.1f;
            var mirrorPos = new Vector3(IsLarge(o) ? 0f : -w * 0.12f, plinth + 1.5f, zp + k / 2);
            ev.reflection = PropFactory.Mirror(t, mirrorPos, 0f);
            ev.mirror = Spot(ev, t, "Olay: Ayna", mirrorPos + new Vector3(0, 0, 0.2f), new Vector3(0.8f, 1.2f, 0.4f), "ayna", "Ayna", "Mirror");
        }

        // 6) Muhtarın evi: radyo ve kayıp ilanları (köyün içinde)
        {
            var o = SmallOptions(9.2f, 8.2f);
            o.redRoof = true;
            o.porch = true;
            o.wall = M.darkStone;
            var ev = EventHouse<RadioHouse>(village, "Muhtarın Evi", new[] { 236f, 118f, 14f, 300f }, 33f, 42f, o, "ev_muhtar", "Muhtarın evi", "The headman's house", 6, 10);
            var t = ev.transform;
            float w = o.width, d = o.depth, zp = -d * 0.1f;
            var radioPos = new Vector3(-w / 2 + k + 0.6f, y + 0.79f, d / 2 - k - 0.75f);
            ClearNotesNear(t, radioPos);
            PropFactory.Radio(t, radioPos, 90f);
            PropFactory.MissingPosters(t, new Vector3(IsLarge(o) ? 0f : -w * 0.12f, plinth + 1.6f, zp + k / 2), 0f);
            ev.radio = Spot(ev, t, "Olay: Radyo", radioPos + new Vector3(0, 0.2f, 0), new Vector3(0.7f, 0.5f, 0.6f), "radyo", "Radyo", "Radio");
            ev.correct = Random.Range(2, ev.frequencies);
        }

        // Görev zinciri (sıra): kuyu → fısıltılı ev, meydan feneri → Ayşe, doğu yıkık ev → kilitli ev,
        // güney feneri → Mehmet, batı yıkık ev → cinli ev, şapel feneri → Elif, şapel çanı → muhtar.
        HouseEvent H(string id) => eventHouses.Find(e => e.ev.id == id).ev;
        var whisper = whisperHouse.GetComponent<WhisperHouse>();
        foreach (var door in whisperHouse.GetComponentsInChildren<Door>()) GateDoor(door, whisper);
        Chain(whisper, 1, "kuyu", null);
        Chain(H("ev_ayse"), 2, "fener_meydan", whisper);
        Chain(H("ev_kilitli"), 3, "ev_dogu", H("ev_ayse"));
        Chain(H("ev_mehmet"), 4, "fener_guney", H("ev_kilitli"));
        Chain(H("ev_cinli"), 5, "ev_bati", H("ev_mehmet"));
        Chain(H("ev_elif"), 6, "fener_sapel", H("ev_cinli"));
        Chain(H("ev_muhtar"), 7, "sapel", H("ev_elif"));
    }

    /// <summary>
    /// Dedenin konağı: köyün kuzeydoğusunda, baştan görünen büyük taş ev.
    /// Kapısı yedi mektup sayfası bulununca açılır; final orada geçer (Aşama 6).
    /// </summary>
    static void BuildMansion(Transform village)
    {
        var o = new PropFactory.HouseOptions
        {
            width = 11f, depth = 9f, wallHeight = 4.4f, roofHeight = 3.4f, redRoof = true,
            abandoned = true, lit = false, enterable = true, locked = true, wall = M.darkStone,
        };
        var p = FindHouseSpot(new[] { 35f, 25f, 45f, 55f, 15f }, 46f, 62f, 8.5f);
        mansion = PropFactory.House(village, "Dedenin Konağı", OnTerrainMin(p, 7f), FaceCenter(p), o);
        mansionOptions = o;
        Occupy(p, 12f);
        foreach (var door in mansion.GetComponentsInChildren<Door>())
        {
            door.id = "kapi_konak";
            door.requiredLetters = Letters.Count;
            door.requiredStation = "degirmen"; // görev zincirinin sonu: değirmen onarılmalı
        }
        // Önünde paslı demir çit ve kapı, iki kuru ağaç
        Vector3 L(float x, float z) => OnTerrain(mansion.TransformPoint(new Vector3(x, 0, z)));
        PropFactory.IronFence(village, L(-7.5f, 8.5f), L(-1.6f, 8.5f));
        PropFactory.IronFence(village, L(1.6f, 8.5f), L(7.5f, 8.5f));
        PropFactory.IronFence(village, L(-7.5f, 8.5f), L(-7.5f, -6f));
        PropFactory.IronFence(village, L(7.5f, 8.5f), L(7.5f, -6f));
        PropFactory.DeadTree(village, L(-5.5f, 7f), 1.4f);
        PropFactory.DeadTree(village, L(6f, 6.5f), 1.2f);

        // İçerisi ve final (Aşama 6)
        PropFactory.FurnishMansion(mansion, o, out var notePos, out var ledgerPos);
        ClearNotesNear(mansion, notePos);
        var fin = mansion.gameObject.AddComponent<MansionFinal>();
        fin.boundsCenter = new Vector3(0, 0.45f + 2.2f, 0);
        fin.boundsHalf = new Vector3(o.width / 2 - 0.15f, 2.3f, o.depth / 2 - 0.15f);
        fin.note = Spot(fin, mansion, "Olay: Dedenin Notu", notePos, new Vector3(0.6f, 0.4f, 0.6f), "not", "Dedenin notu", "Grandfather's note");
        fin.ledger = Spot(fin, mansion, "Olay: Ahit Defteri", ledgerPos, new Vector3(0.7f, 0.5f, 0.6f), "defter", "Ahit defteri", "Pact ledger");
        fin.fireLight = PointLight(mansion, ledgerPos + new Vector3(0, 0.6f, 0), new Color(1f, 0.5f, 0.2f), 9f, 2.2f);
        fin.fireLight.gameObject.AddComponent<LightFlicker>();
    }

    static Transform mansion;
    static PropFactory.HouseOptions mansionOptions;

    /// <summary>Verilen açılarda, köy halkasının dışında boş bir ev yeri arar.</summary>
    static Vector3 FindHouseSpot(float[] angles, float rMin, float rMax, float size)
    {
        foreach (float a in angles)
            for (float r = rMin; r <= rMax; r += 2f)
            {
                var p = Quaternion.Euler(0, a, 0) * new Vector3(0, 0, r);
                if (IsFree(p, size, 2.5f)) return p;
            }
        for (int i = 0; i < 400; i++)
        {
            var p = Quaternion.Euler(0, Random.Range(0f, 360f), 0) * new Vector3(0, 0, Random.Range(rMin, rMax + 15f));
            if (IsFree(p, size, 2.5f)) return p;
        }
        return Quaternion.Euler(0, angles[0], 0) * new Vector3(0, 0, rMax);
    }

    /// <summary>Özel evlerin içindeki kutular (BuildPickups içinden çağrılır).</summary>
    static void FillSpecialHouses()
    {
        if (whisperHouse == null) return;
        var ev = whisperHouse.GetComponent<WhisperHouse>();
        var boxes = new List<Container>();
        int correct = Random.Range(0, 3);
        for (int i = 0; i < whisperSlots.Count; i++)
        {
            var sl = whisperSlots[i];
            var c = Container.Create(sl.kind, whisperHouse.TransformPoint(sl.pos), whisperHouse.eulerAngles.y + sl.rotY, NextId("kap_"), containerRoot, containerMats, true);
            if (i < 3)
            {
                c.noRandomLoot = true;
                if (i == correct)
                {
                    c.guaranteed.Add(new ItemStack { type = ItemType.Anahtar, count = 1 });
                    c.guaranteed.Add(new ItemStack { type = ItemType.Tutsu, count = 1 });
                    c.guaranteed.Add(new ItemStack { type = ItemType.Pil, count = 1 });
                    ev.realWhisper = c.gameObject.AddComponent<AudioSource>();
                    ev.realWhisper.playOnAwake = false;
                }
                boxes.Add(c);
            }
        }
        ev.boxes = boxes.ToArray();
        ev.correct = correct;

        // Diğer olay evlerinin kapları (zengin). Kilitli evde ön odadaki dolaptan vuruşlar gelir.
        foreach (var (t, o, slots, hev) in eventHouses)
            for (int i = 0; i < slots.Count; i++)
            {
                var sl = slots[i];
                var knock = hev as KnockHouse;
                bool isKnock = knock != null && i == 1;
                var c = Container.Create(isKnock ? ContainerKind.Dolap : sl.kind, t.TransformPoint(sl.pos), t.eulerAngles.y + sl.rotY, NextId("kap_"), containerRoot, containerMats, true);
                if (isKnock)
                {
                    c.noRandomLoot = true;
                    c.guaranteed.Add(new ItemStack { type = ItemType.DedektorParcasi, count = 1 });
                    c.guaranteed.Add(new ItemStack { type = ItemType.Pil, count = 1 });
                    c.guaranteed.Add(new ItemStack { type = ItemType.Tutsu, count = 1 });
                    knock.knockBox = c;
                }
            }
    }

    static Transform containerRoot;
    static PropMaterials containerMats;

    /// <summary>
    /// Eşyalar yerde durmaz: sandık, dolap, çekmece, fıçı ve odunlukların içinden çıkar.
    /// Kaplar yol ortasında değil; ev duvarlarının dibinde, evlerin arkasında, binaların ve
    /// kayaların/ağaçların yanında saklı durur. Uzak bölgeler (rich) daha iyi eşya verir.
    /// </summary>
    static void BuildPickups()
    {
        containerRoot = new GameObject("Kaplar").transform;
        containerMats = M.ForRuntime();
        var S = ContainerKind.Sandik; var D = ContainerKind.Dolap; var C = ContainerKind.Cekmece; var F = ContainerKind.Fici;
        FillSpecialHouses();

        // 1) Köy evleri: dolap, çekmece ve sandıklar evlerin İÇİNDE (yatak odası, oturma odası).
        //    Kilitli evlerin içi daha zengin. Bazı evlerin sol yan duvarının dışında da bir sandık ya da fıçı var.
        var houseContainers = new List<Container>();
        foreach (var (t, o, slots) in houses)
        {
            foreach (var sl in slots)
                houseContainers.Add(Container.Create(sl.kind, t.TransformPoint(sl.pos), t.eulerAngles.y + sl.rotY, NextId("kap_"), containerRoot, containerMats, o.locked));
            if (Random.value < 0.35f)
                houseContainers.Add(AgainstWall(t, Random.value < 0.6f ? S : F, new Vector3(-o.width / 2 - 0.6f, 0, -o.depth * Random.Range(0.05f, 0.3f)), -90f));
        }

        // 2) Çiftlik, mezarlık, kulübe, güney yolu: binaların, çitlerin, mezar taşlarının yanına saklı.
        var zones = new (string name, Vector3 c, float r, int n, bool rich, ContainerKind[] kinds)[]
        {
            ("çiftlik", new Vector3(55f, 0, -15f), 30f, 9, false, new[] { S, S, F, F, F }),
            ("mezarlık", new Vector3(0, 0, 82f), 26f, 5, false, new[] { S, S, C }),
            ("kulübe", new Vector3(-66f, 0, -40f), 18f, 5, true, new[] { S, S, F, D }),
            ("güney", new Vector3(0, 0, -75f), 25f, 3, false, new[] { S, F }),
        };
        var byZone = new Dictionary<string, List<Container>>();
        foreach (var z in zones)
        {
            var list = byZone[z.name] = new List<Container>();
            for (int i = 0; i < z.n; i++)
                list.Add(Tucked(z.kinds[Random.Range(0, z.kinds.Length)], z.c, z.r, z.rich));
        }

        void Give(Container c, ItemType t, int n) => c.guaranteed.Add(new ItemStack { type = t, count = n });

        // Odunluklar: tahtanın asıl kaynağı (bina ve çit yanlarında)
        Tucked(ContainerKind.Odunluk, new Vector3(12f, 0, -22f), 10f);
        Tucked(ContainerKind.Odunluk, new Vector3(-20f, 0, -18f), 10f);
        Tucked(ContainerKind.Odunluk, new Vector3(18f, 0, 28f), 10f);
        Tucked(ContainerKind.Odunluk, new Vector3(40f, 0, -40f), 8f);
        Tucked(ContainerKind.Odunluk, new Vector3(60f, 0, -12f), 8f);
        Tucked(ContainerKind.Odunluk, new Vector3(-66f, 0, -36f), 7f, true);

        // Kilitli sandıklar (anahtar ya da maymuncuk ister); ormandakiler BuildForestContainers'ta
        Tucked(ContainerKind.KilitliSandik, new Vector3(-72f, 0, -44f), 6f, true);   // avcı kulübesinin arkası
        var graveChest = Tucked(ContainerKind.KilitliSandik, new Vector3(16f, 0, 98f), 6f, true);     // mezarlığın arka köşesi
        graveChest.guaranteed.Add(new ItemStack { type = ItemType.DedektorParcasi, count = 1 }); // dedektörün üçüncü parçası

        // Kesin çıkan özel eşyalar (keşfedene ödül)
        Give(Tucked(S, new Vector3(-72f, 0, -33f), 5f, true), ItemType.Cekic, 1);      // avcı kulübesinin yanı
        Give(Tucked(S, new Vector3(-64f, 0, -46f), 6f, true), ItemType.Pil, 1);
        Give(Tucked(S, new Vector3(46f, 0, -40f), 6f), ItemType.Civi, 5);               // ahırın yanı
        Give(Tucked(S, new Vector3(50f, 0, -50f), 6f), ItemType.Halat, 1);
        Give(Tucked(F, new Vector3(0f, 0, -62f), 9f), ItemType.PilKucuk, 1);
        Give(Tucked(S, new Vector3(-14f, 0, 76f), 6f), ItemType.Tutsu, 1);              // mezarlık
        Give(Tucked(S, new Vector3(68f, 0, -22f), 6f), ItemType.TamirCantasi, 1);       // değirmenin dibi
        Give(Tucked(F, new Vector3(62f, 0, -32f), 6f), ItemType.GazYagi, 1);
        var chapelDrawer = Tucked(C, new Vector3(-6f, 0, 74f), 5f);                      // şapelin duvar dibi
        Give(chapelDrawer, ItemType.Mum, 2);
        Give(chapelDrawer, ItemType.Kibrit, 1);

        // Köy evlerinin kaplarına saklananlar: ilk yardım ve bir anahtar; ikinci anahtar mezarlıkta
        if (houseContainers.Count > 0)
        {
            Give(houseContainers[Random.Range(0, houseContainers.Count)], ItemType.IlkYardim, 1);
            Give(houseContainers[Random.Range(0, houseContainers.Count)], ItemType.Anahtar, 1);
        }
        var yard = byZone["mezarlık"];
        if (yard.Count > 0) Give(yard[Random.Range(0, yard.Count)], ItemType.Anahtar, 1);

        // Akçe keseleri: sadece birkaç tane, uzak yerlerde, bir şeyin dibinde (ödül)
        for (int i = 0; i < 6; i++)
        {
            Vector3? p = null;
            for (int k = 0; k < 20 && (p == null || p.Value.magnitude < 50f); k++)
                p = TuckedSpotNear(Vector3.zero, 105f, 0.5f);
            if (p == null) continue;
            CoinPouch.Create(OnTerrain(p.Value), Random.Range(2, 5), NextId("akce_"), containerRoot, containerMats);
            Occupy(p.Value, 0.8f);
        }
    }

    /// <summary>Bölge yaratıkları: mezarlıkta ağlayan kadın, ormanlarda taklitçi, çiftlikte sürünen.</summary>
    static void BuildHaunts()
    {
        var root = new GameObject("Yaratıklar").transform;

        var woman = Group(root, "Ağlayan Kadın", OnTerrain(new Vector3(-14f, 0, 91f)), 180f);
        var ww = woman.gameObject.AddComponent<WeepingWoman>();
        ww.nameTr = "Ağlayan kadın"; ww.nameEn = "The weeping woman";
        ww.center = new Vector3(0, 0, 82f);
        ww.radius = 23f;
        ww.body = PropFactory.WeepingWomanBody(woman);

        int n = 0;
        foreach (var c in new[] { new Vector3(-45f, 0, 45f), new Vector3(55f, 0, 55f) })
        {
            var mimic = Group(root, "Taklitçi " + (++n), OnTerrain(c));
            var mm = mimic.gameObject.AddComponent<Mimic>();
            mm.nameTr = "Taklitçi"; mm.nameEn = "The mimic";
            mm.center = c;
            mm.radius = 30f;
            mm.body = PropFactory.MimicBody(mimic);
        }

        var crawl = Group(root, "Sürünen", OnTerrain(new Vector3(62f, 0, -6f)), 0f);
        var cr = crawl.gameObject.AddComponent<Crawler>();
        cr.nameTr = "Sürünen"; cr.nameEn = "The crawler";
        cr.center = new Vector3(55f, 0, -18f);
        cr.radius = 28f;
        cr.body = PropFactory.CrawlerBody(crawl);
    }

    /// <summary>Ormandaki kaplar: ağaçlar dikildikten sonra ağaç ve kaya diplerine saklanır.</summary>
    static void BuildForestContainers()
    {
        var S = ContainerKind.Sandik; var F = ContainerKind.Fici;
        foreach (var c in new[] { new Vector3(-45f, 0, 45f), new Vector3(55f, 0, 55f) })
        {
            for (int i = 0; i < 4; i++) Tucked(Random.value < 0.7f ? S : F, c, 30f, true);
            Tucked(ContainerKind.KilitliSandik, c, 15f, true);
        }
    }

    /// <summary>Kabı bir evin duvarının dibine, ön yüzü dışarı bakacak şekilde koyar.</summary>
    static Container AgainstWall(Transform house, ContainerKind kind, Vector3 local, float localRotY)
    {
        var world = house.TransformPoint(local);
        var c = Container.Create(kind, OnTerrain(world), house.eulerAngles.y + localRotY, NextId("kap_"), containerRoot, containerMats);
        Occupy(world, 0.6f);
        return c;
    }

    /// <summary>Kabı yol ortasına değil, bir şeyin (bina, çit, ağaç, kaya) dibine koyar ve sırtını ona verir.</summary>
    static Container Tucked(ContainerKind kind, Vector3 near, float r, bool rich = false)
    {
        var p = TuckedSpotNear(near, r, 0.7f) ?? FreeSpotNear(near, r, 1f) ?? near;
        // Sırtını en yakın engele ver (ön yüz ters tarafa baksın)
        float rot = Random.Range(0f, 360f);
        float best = float.MaxValue;
        var c2 = new Vector2(p.x, p.z);
        foreach (var (oc, or) in occupied)
        {
            float gap = Vector2.Distance(c2, oc) - or;
            if (gap < best && gap < 3f) { best = gap; var away = c2 - oc; rot = Mathf.Atan2(away.x, away.y) * Mathf.Rad2Deg; }
        }
        var c = Container.Create(kind, OnTerrain(p), rot, NextId("kap_"), containerRoot, containerMats, rich);
        Occupy(p, 1.1f);
        return c;
    }

    /// <summary>Boş ama bir engelin hemen yanında, yoldan uzak bir nokta.</summary>
    static Vector3? TuckedSpotNear(Vector3 c, float r, float size)
    {
        for (int tries = 0; tries < 120; tries++)
        {
            Vector2 d = Random.insideUnitCircle * r;
            var p = c + new Vector3(d.x, 0, d.y);
            if (p.magnitude > 110f || !IsFree(p, size, 2f)) continue;
            var p2 = new Vector2(p.x, p.z);
            foreach (var (oc, or) in occupied)
                if (Vector2.Distance(p2, oc) < or + size + 1.0f) return p;
        }
        return null;
    }

    static Vector3? FreeSpotNear(Vector3 c, float r, float size)
    {
        for (int tries = 0; tries < 60; tries++)
        {
            Vector2 d = Random.insideUnitCircle * r;
            var p = c + new Vector3(d.x, 0, d.y);
            if (p.magnitude > 110f) continue;
            if (IsFree(p, size, 0.5f)) return p;
        }
        return null;
    }

    // ================= UZUN ÇİMENLİK =================

    /// <summary>Çömelince saklanılabilen uzun çimen öbekleri.</summary>
    static void BuildTallGrass(Transform parent)
    {
        var root = new GameObject("Uzun Çimenlikler").transform;
        root.SetParent(parent, false);
        var spots = new (Vector3 c, float r, int n)[]
        {
            (Vector3.zero, 45f, 4),                  // köy çevresi
            (new Vector3(55f, 0, -15f), 30f, 4),     // çiftlik
            (new Vector3(0, 0, 82f), 28f, 2),        // mezarlık
            (new Vector3(-66f, 0, -40f), 20f, 2),    // kulübe
            (new Vector3(0, 0, -75f), 25f, 2),       // güney yolu
            (new Vector3(-45f, 0, 45f), 30f, 2),     // kuzeybatı
            (new Vector3(55f, 0, 55f), 30f, 2),      // kuzeydoğu
        };
        int k = 0;
        foreach (var z in spots)
            for (int i = 0; i < z.n; i++)
            {
                float r = Random.Range(2.4f, 3.8f);
                var p = FreeSpotNear(z.c, z.r, r);
                if (p == null) continue;
                var pos = OnTerrain(p.Value);
                var mesh = MeshGen.GrassPatch("Cimen_" + k, pos, r, Seed + k * 31, Ground);
                var go = MeshGen.Place(root, mesh, pos, Vector3.one, Vector3.zero, M.tallGrass, false, "Uzun Çimenlik " + (k + 1));
                go.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                go.AddComponent<TallGrass>().radius = r;
                Occupy(p.Value, r);
                k++;
            }
    }

    // ================= ORMAN =================

    static void BuildForest()
    {
        var forest = new GameObject("Orman").transform;
        int trees = 0;
        for (int i = 0; i < 9000 && trees < 750; i++)
        {
            Vector2 d = Random.insideUnitCircle * 165f;
            var p = new Vector3(d.x, 0, d.y);
            float r = d.magnitude;
            float density = r < 38f ? 0.04f : r < 55f ? 0.3f : r < 95f ? 0.75f : 0.95f;
            if (Random.value > density) continue;
            float size = r > 100f ? 2.2f : 1.6f;
            if (!IsFree(p, size, r < 60f ? 2.5f : 1.5f)) continue;
            float scale = Random.Range(0.8f, 1.35f) * (r > 105f ? 1.3f : 1f);
            float k = Random.value;
            if (k < 0.72f) PropFactory.PineTree(forest, OnTerrain(p), scale);
            else if (k < 0.86f) PropFactory.DeadTree(forest, OnTerrain(p), scale);
            else PropFactory.LeafTree(forest, OnTerrain(p), scale);
            Occupy(p, size);
            trees++;
        }
        for (int i = 0; i < 400; i++)
        {
            Vector2 d = Random.insideUnitCircle * 120f;
            var p = new Vector3(d.x, 0, d.y);
            if (d.magnitude < 15f || !IsFree(p, 1f, 1.5f)) continue;
            float k = Random.value;
            if (k < 0.4f) PropFactory.Bush(forest, OnTerrain(p));
            else if (k < 0.7f) PropFactory.Rock(forest, OnTerrain(p), Random.Range(0.6f, 2.2f));
            else if (k < 0.85f) PropFactory.Stump(forest, OnTerrain(p), false);
            else PropFactory.FallenLog(forest, OnTerrain(p), Random.Range(0, 360));
            Occupy(p, 1.2f);
        }
    }

    // ================= OYUNCU, CANAVARLAR, YÖNETİCİLER =================

    static GameObject BuildManagers()
    {
        var go = new GameObject("Oyun");
        go.AddComponent<AudioManager>();
        go.AddComponent<Atmosphere>();
        go.AddComponent<GameManager>();
        go.AddComponent<GameFlow>();
        go.AddComponent<Jumpscare>().face = AssetDatabase.LoadAssetAtPath<Texture2D>(Root + "/Resources/Gorsel/canavar_yuz.png");
        go.AddComponent<GameHUD>();
        go.AddComponent<MainMenuUI>();
        go.AddComponent<StoryUI>();
        go.AddComponent<ShopUI>();
        go.AddComponent<OverlayUI>();
        go.AddComponent<JournalUI>();
        return go;
    }

    static PlayerController BuildPlayer(Vector3 pos, float rotY)
    {
        var player = new GameObject("Oyuncu");
        player.transform.SetPositionAndRotation(OnTerrain(pos) + Vector3.up * 0.1f, Quaternion.Euler(0, rotY, 0));
        var cc = player.AddComponent<CharacterController>();
        cc.height = 1.8f;
        cc.radius = 0.35f;
        cc.center = new Vector3(0, 0.9f, 0);
        cc.slopeLimit = 50f;
        cc.stepOffset = 0.45f;

        var camGo = new GameObject("Kamera");
        camGo.tag = "MainCamera";
        camGo.transform.SetParent(player.transform, false);
        camGo.transform.localPosition = new Vector3(0, 1.62f, 0);
        var cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.012f, 0.014f, 0.018f);
        cam.nearClipPlane = 0.05f;
        cam.farClipPlane = 60f; // sis 50 metreden sonrasını zaten örtüyor
        cam.fieldOfView = 68f;
        camGo.AddComponent<AudioListener>();

        var flash = new GameObject("Fener").AddComponent<Light>();
        flash.transform.SetParent(camGo.transform, false);
        flash.transform.localPosition = new Vector3(0.25f, -0.22f, 0.15f);
        flash.type = LightType.Spot;
        flash.range = 24f;
        flash.spotAngle = 52f;
        flash.intensity = 4.2f;
        flash.color = new Color(1f, 0.93f, 0.8f);
        flash.shadows = LightShadows.Soft;
        flash.enabled = true;

        var pc = player.AddComponent<PlayerController>();
        pc.cam = cam;
        pc.flashlight = flash;
        return pc;
    }

    static void BuildMonsters(GameManager gm)
    {
        var mm = M.ForMonster();
        var parent = new GameObject("Canavarlar").transform;
        var spawnPts = new List<Transform>();
        for (int i = 0; i < 10; i++)
        {
            float a = i * 36f + Random.Range(-10f, 10f);
            var p = Quaternion.Euler(0, a, 0) * new Vector3(0, 0, Random.Range(70f, 100f));
            var t = new GameObject("Canavar Doğma Noktası " + (i + 1)).transform;
            t.SetParent(parent);
            t.position = OnTerrain(p);
            spawnPts.Add(t);
        }
        gm.monsterSpawnPoints = spawnPts.ToArray();

        var m1 = MonsterBuilder.Build(OnTerrain(new Vector3(72f, 0, 62f)), mm);
        ModelLibrary.ApplyMonster(m1, M);
        m1.transform.SetParent(parent, true);
        var m2 = MonsterBuilder.Build(OnTerrain(new Vector3(-82f, 0, -72f)), mm);
        ModelLibrary.ApplyMonster(m2, M);
        m2.transform.SetParent(parent, true);
        m2.name = "Canavar 2";
        gm.monsterTemplate = m1;
    }

    static void BuildMenuCamera(GameFlow flow)
    {
        var camGo = new GameObject("Menü Kamerası");
        var cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.012f, 0.014f, 0.018f);
        cam.farClipPlane = 60f; // sis 50 metreden sonrasını zaten örtüyor
        cam.fieldOfView = 55f;
        cam.depth = 1;
        flow.menuCamera = cam;
        // Menüde de kameranın önünü hafifçe aydınlatan ışık
        var l = new GameObject("Menü Işığı").AddComponent<Light>();
        l.transform.SetParent(camGo.transform, false);
        l.type = LightType.Spot;
        l.range = 30f;
        l.spotAngle = 70f;
        l.intensity = 0.8f;
        l.color = new Color(0.6f, 0.65f, 0.8f);

        var path = new List<Transform>();
        void Point(Vector3 pos, Vector3 look)
        {
            var t = new GameObject("Menü Kamera Noktası").transform;
            t.SetParent(camGo.transform.parent);
            t.position = OnTerrain(pos) + Vector3.up * pos.y;
            t.rotation = Quaternion.LookRotation(OnTerrain(look) + Vector3.up * look.y - t.position);
            path.Add(t);
        }
        Point(new Vector3(-26f, 2.5f, -24f), new Vector3(0f, 2f, 0f));
        Point(new Vector3(-6f, 2.0f, -16f), new Vector3(0f, 1f, 0f));
        Point(new Vector3(16f, 2.8f, -8f), new Vector3(25f, 2f, 15f));
        Point(new Vector3(8f, 3.5f, 36f), new Vector3(0f, 6f, 82f));
        Point(new Vector3(-18f, 3f, 12f), new Vector3(-23f, 1.5f, 22f));
        flow.menuCameraPath = path.ToArray();
        camGo.transform.SetPositionAndRotation(path[0].position, path[0].rotation);
    }

    static void BuildLighting(Atmosphere atmo)
    {
        RenderSettings.skybox = null;
        RenderSettings.reflectionIntensity = 0.15f;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = atmo.ambient;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = atmo.fogDensity;
        RenderSettings.fogColor = atmo.fogColor;

        var moon = new GameObject("Ay Işığı").AddComponent<Light>();
        moon.type = LightType.Directional;
        moon.color = new Color(0.55f, 0.65f, 1f);
        moon.intensity = atmo.moonIntensity;
        moon.shadows = LightShadows.None;
        moon.transform.rotation = Quaternion.Euler(40f, -40f, 0f);
        atmo.moon = moon;
    }

    /// <summary>Hareket etmeyen nesneleri statik işaretler: Unity onları birleştirip daha hızlı çizer.</summary>
    static void MarkStatic(Transform t)
    {
        if (t.name == ModelSkinner.NatureName) return; // ağaçlar tek ağdan çoğaltılarak çizilir
        // Hareket eden şeyler (dönen kapılar, köylüler) birleştirilmemeli, yoksa yerinde donar
        if (t.GetComponent<Spinner>() || t.GetComponent<Sway>() || t.GetComponent<Pickup>() || t.GetComponent<Door>() || t.GetComponent<Npc>()) return;
        // Dile göre dokusu değişen tabelalar birleştirilmesin
        // Birleşik ağlar zaten birleştirildi: yeniden kopyalanıp oyunu büyütmesinler
        var flags = t.GetComponent<LocalizedSign>() != null || t.name == ModelSkinner.MeshName ? StaticEditorFlags.OccludeeStatic
                  : StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccluderStatic | StaticEditorFlags.OccludeeStatic;
        GameObjectUtility.SetStaticEditorFlags(t.gameObject, flags);
        foreach (Transform c in t) MarkStatic(c);
    }
}
