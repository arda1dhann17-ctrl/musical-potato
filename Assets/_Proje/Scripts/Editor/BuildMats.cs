using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>Sahnedeki tüm malzemeler. Assets/_Proje/Materials klasörüne kaydedilir; renkleri oradan değiştirebilirsin.</summary>
public class BuildMats
{
    const string Folder = "Assets/_Proje/Materials";
    readonly Material baseMat;

    public Material plaster, plasterDirty, timber, wood, darkWood, roof, roofRed, thatch, stone, darkStone, cobble,
        metal, rust, glass, windowLit, windowStained, cloth, clothWhite, rope, hay, leaves, pine, bark, deadWood,
        gold, leather, food, tallGrass, barnRed, tombstone, moss, soil, paper, candle, lanternLit, water, ash,
        monsterSkin, monsterBone, monsterTeeth, monsterMouth, monsterEye, monsterCloth, monsterSocket, shopkeeper, skin,
        rock, mossStone, needles, foliage;

    public BuildMats()
    {
        var tmp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        baseMat = tmp.GetComponent<Renderer>().sharedMaterial;
        Object.DestroyImmediate(tmp);

        plaster = Make("Sıva", new Color(0.52f, 0.49f, 0.43f), 0.05f);
        plasterDirty = Make("Kirli Sıva", new Color(0.38f, 0.35f, 0.3f), 0.05f);
        timber = Make("Kalas", new Color(0.17f, 0.11f, 0.07f), 0.1f);
        wood = Make("Ahşap", new Color(0.33f, 0.23f, 0.15f), 0.1f);
        darkWood = Make("Koyu Ahşap", new Color(0.14f, 0.1f, 0.07f), 0.1f);
        roof = Make("Çatı", new Color(0.16f, 0.15f, 0.15f), 0.2f);
        roofRed = Make("Kiremit", new Color(0.3f, 0.12f, 0.08f), 0.15f);
        thatch = Make("Saman Çatı", new Color(0.32f, 0.26f, 0.14f), 0.02f);
        stone = Make("Taş", new Color(0.36f, 0.35f, 0.33f), 0.1f);
        darkStone = Make("Koyu Taş", new Color(0.2f, 0.2f, 0.2f), 0.1f);
        cobble = Make("Kaldırım", new Color(0.27f, 0.26f, 0.25f), 0.15f);
        metal = Make("Demir", new Color(0.12f, 0.12f, 0.13f), 0.5f, 0.6f);
        rust = Make("Pas", new Color(0.3f, 0.15f, 0.08f), 0.2f, 0.3f);
        glass = Make("Cam", new Color(0.05f, 0.07f, 0.09f), 0.9f);
        windowLit = Make("Yanan Pencere", new Color(1f, 0.75f, 0.4f), 0.5f, 0f, new Color(1f, 0.55f, 0.2f) * 1.6f);
        windowStained = Make("Vitray", new Color(0.7f, 0.25f, 0.15f), 0.6f, 0f, new Color(0.9f, 0.35f, 0.12f) * 1.4f);
        cloth = Make("Çuval Bezi", new Color(0.42f, 0.35f, 0.24f), 0.02f);
        clothWhite = Make("Beyaz Bez", new Color(0.65f, 0.64f, 0.6f), 0.02f);
        rope = Make("İp", new Color(0.45f, 0.37f, 0.24f), 0.02f);
        hay = Make("Saman", new Color(0.55f, 0.45f, 0.22f), 0.02f);
        leaves = Make("Yaprak", new Color(0.07f, 0.11f, 0.06f), 0.05f);
        pine = Make("Çam", new Color(0.04f, 0.08f, 0.05f), 0.05f);
        bark = Make("Ağaç Kabuğu", new Color(0.15f, 0.11f, 0.08f), 0.05f);
        deadWood = Make("Kuru Ağaç", new Color(0.22f, 0.2f, 0.18f), 0.05f);
        tallGrass = Make("Uzun Çimen", new Color(0.12f, 0.15f, 0.07f), 0.04f);
        gold = Make("Altın", new Color(0.8f, 0.6f, 0.2f), 0.75f, 0.9f);
        leather = Make("Deri", new Color(0.28f, 0.17f, 0.1f), 0.3f);
        food = Make("Yiyecek", new Color(0.6f, 0.42f, 0.18f), 0.2f);
        barnRed = Make("Ahır Kırmızısı", new Color(0.27f, 0.08f, 0.06f), 0.08f);
        tombstone = Make("Mezar Taşı", new Color(0.3f, 0.31f, 0.29f), 0.1f);
        moss = Make("Yosun", new Color(0.12f, 0.16f, 0.08f), 0.05f);
        soil = Make("Toprak", new Color(0.13f, 0.09f, 0.06f), 0.05f);
        paper = Make("Kağıt", new Color(0.7f, 0.66f, 0.55f), 0.05f);
        candle = Make("Mum Işığı", new Color(1f, 0.9f, 0.7f), 0.3f, 0f, new Color(1f, 0.6f, 0.25f) * 2.5f);
        lanternLit = Make("Yanan Fener", new Color(1f, 0.85f, 0.55f), 0.6f, 0f, new Color(1f, 0.6f, 0.25f) * 2.2f);
        water = Make("Kara Su", new Color(0.01f, 0.015f, 0.02f), 0.95f);
        ash = Make("Kül", new Color(0.08f, 0.075f, 0.07f), 0.02f);
        shopkeeper = Make("Hüsnü Ceket", new Color(0.16f, 0.14f, 0.12f), 0.05f);
        skin = Make("Ten", new Color(0.55f, 0.42f, 0.34f), 0.2f);

        monsterSkin = Make("Canavar Deri", new Color(0.035f, 0.03f, 0.03f), 0.45f);
        monsterBone = Make("Canavar Kemik", new Color(0.42f, 0.4f, 0.35f), 0.25f);
        monsterTeeth = Make("Canavar Diş", new Color(0.7f, 0.66f, 0.52f), 0.5f);
        monsterMouth = Make("Canavar Ağız", new Color(0.18f, 0.01f, 0.01f), 0.7f);
        monsterEye = Make("Canavar Göz", new Color(0.5f, 0.02f, 0.02f), 0.9f, 0f, new Color(0.7f, 0.02f, 0.02f) * 0.8f);
        monsterCloth = Make("Canavar Paçavra", new Color(0.05f, 0.045f, 0.04f), 0.02f);
        monsterSocket = Make("Göz Çukuru", new Color(0.005f, 0.004f, 0.004f), 0.1f);

        ApplyTextures();
    }

    // ================= DOKULAR (Models/Evler/Doku_*.png; Blender/scripts/dokular.py üretir) =================

    readonly Dictionary<Material, float> tile = new Dictionary<Material, float>();
    readonly HashSet<Material> woods = new HashSet<Material>(), stones = new HashSet<Material>(),
                               plasters = new HashSet<Material>(), roofs = new HashSet<Material>();

    /// <summary>Malzemenin dokusu kaç metrede bir tekrar eder.</summary>
    public float Tile(Material m) => m != null && tile.TryGetValue(m, out float t) ? t : 1f;
    public bool IsWood(Material m) => woods.Contains(m);
    public bool IsStone(Material m) => stones.Contains(m);
    public bool IsPlaster(Material m) => plasters.Contains(m);
    public bool IsRoof(Material m) => roofs.Contains(m);

    void ApplyTextures()
    {
        Skin("Siva", 3.2f, 0.45f, 0.65f, plasters, plaster, plasterDirty);
        Skin("Ahsap", 1.6f, 1.1f, 0.85f, woods, timber, wood, darkWood, barnRed);
        Skin("Tas", 2f, 1.2f, 0.75f, stones, stone, darkStone, cobble);
        Skin("Cati", 2f, 1.2f, 1f, roofs, roof);
        Skin("Kiremit", 2f, 1.2f, 0.8f, roofs, roofRed);
        Skin("Saman", 1.2f, 1.2f, 0.85f, null, thatch, hay);
        Skin("Kumas", 0.5f, 0.7f, 0.85f, null, cloth, clothWhite, rope, shopkeeper);
        Skin("Kabuk", 1f, 1.2f, 1f, null, bark, deadWood, ash);
        // Doğa (Models/Harita; Blender/scripts/doga_doku.py üretir)
        rock = Rocky("Kaya", new Color(0.9f, 0.9f, 0.88f), 2.2f, stone);
        mossStone = Rocky("Yosunlu Taş", new Color(0.5f, 0.6f, 0.4f), 1.6f, moss);
        tombstone = Rocky("Mezar Taşı", new Color(0.95f, 0.97f, 0.92f), 1.6f, tombstone);
        needles = Cutout("Çam Dalı", "Harita/Cam_Dal", new Color(0.24f, 0.28f, 0.25f), pine);
        foliage = Cutout("Yaprak Dalı", "Harita/Yaprak_Dal", new Color(0.32f, 0.32f, 0.28f), leaves);
    }

    Material Rocky(string name, Color tint, float meters, Material fallback)
    {
        var tex = ModelLibrary.Tex("Harita/Zemin_Kaya");
        if (tex == null) return fallback;
        var m = Make(name, tint, 0.08f);
        m.mainTexture = tex;
        m.SetTexture("_BumpMap", ModelLibrary.Tex("Harita/Zemin_Kaya_N", true));
        m.SetFloat("_BumpScale", 1f);
        m.EnableKeyword("_NORMALMAP");
        tile[m] = meters;
        return m;
    }

    /// <summary>Saydam kenarlı dal dokusu: alfa eşiğin altındaysa çizilmez.</summary>
    Material Cutout(string name, string rel, Color tint, Material fallback)
    {
        var tex = ModelLibrary.Tex(rel);
        if (tex == null) return fallback;
        var imp = (TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(tex));
        if (!imp.mipMapsPreserveCoverage || imp.wrapMode != TextureWrapMode.Clamp)
        {
            imp.mipMapsPreserveCoverage = true; // uzakta dallar incelip kaybolmasın
            imp.alphaTestReferenceValue = 0.4f;
            imp.wrapMode = TextureWrapMode.Clamp;
            imp.SaveAndReimport();
        }
        var m = Make(name, tint, 0.03f);
        m.mainTexture = tex;
        m.SetFloat("_Mode", 1f);
        m.SetFloat("_Cutoff", 0.4f);
        m.SetOverrideTag("RenderType", "TransparentCutout");
        m.EnableKeyword("_ALPHATEST_ON");
        m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.AlphaTest;
        m.enableInstancing = true;
        return m;
    }

    /// <summary>Malzemelerin rengini koruyarak doku giydirir (dokuların ortalaması 0.62'dir). tone: yakından fener vurunca bembeyaz olmasın diye koyultma. Doku yoksa düz renk kalır.</summary>
    void Skin(string tex, float meters, float bump, float tone, HashSet<Material> kind, params Material[] mats)
    {
        var t = ModelLibrary.Tex("Evler/Doku_" + tex);
        var n = ModelLibrary.Tex("Evler/Doku_" + tex + "_N", true);
        foreach (var m in mats)
        {
            if (kind != null) kind.Add(m);
            tile[m] = meters;
            m.mainTexture = t;
            m.SetTexture("_BumpMap", n);
            if (n != null) { m.EnableKeyword("_NORMALMAP"); m.SetFloat("_BumpScale", bump); }
            else m.DisableKeyword("_NORMALMAP");
            if (t != null) { var c = m.color * (tone / 0.62f); m.color = new Color(Mathf.Min(1f, c.r), Mathf.Min(1f, c.g), Mathf.Min(1f, c.b)); }
            EditorUtility.SetDirty(m);
        }
    }

    /// <summary>Blender parçalarındaki malzeme adlarının oyundaki karşılığı.</summary>
    public Material ByModelName(string n)
    {
        switch (n)
        {
            case "Ahsap": return wood;
            case "KoyuAhsap": return darkWood;
            case "Kalas": return timber;
            case "Demir": return metal;
            case "Pas": return rust;
            case "Cam": return glass;
            case "Isik": return lanternLit;
            case "Mum": return candle;
            case "Karanlik": return monsterSocket;
            case "Tas": return stone;
            case "KoyuTas": return darkStone;
            case "Kiremit": return roofRed;
            case "Cuval": return cloth;
            case "BeyazBez": return clothWhite;
            case "Ip": return rope;
            case "Yaprak": return leaves;
            case "Cam_Agac": return pine;
            case "Toprak": return soil;
            case "Altin": return gold;
            case "Yiyecek": return food;
            case "Kabuk": return bark;
            case "KuruAgac": return deadWood;
            case "Saman": return hay;
            case "Kagit": return paper;
            case "Deri": return leather;
            case "Ten": return skin;
            case "Ceket": return shopkeeper;
            case "Mezar": return tombstone;
            case "Yosun": return moss;
            case "Kul": return ash;
            case "Su": return water;
            case "Karga": return monsterSocket;
            case "Kaya": return rock;
            case "CamDal": return needles;
            case "YaprakDal": return foliage;
        }
        if (n.StartsWith("M_")) return Painted(n.Substring(2));
        Debug.LogWarning("korkuOyn: modelde bilinmeyen malzeme: " + n);
        return stone;
    }

    const string SignFolder = "Assets/_Proje/Textures/Tabelalar";

    public bool HasTexture(string texName) => System.IO.File.Exists($"{SignFolder}/{texName}.png");

    /// <summary>Tabela/ilan dokusuyla malzeme (Assets/_Proje/Textures/Tabelalar/ad.png).</summary>
    public Material Textured(string texName)
    {
        string texPath = $"{SignFolder}/{texName}.png";
        var importer = AssetImporter.GetAtPath(texPath) as TextureImporter;
        if (importer != null && (importer.wrapMode != TextureWrapMode.Clamp || importer.anisoLevel < 4))
        {
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.anisoLevel = 4;
            importer.SaveAndReimport();
        }
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
        if (tex == null)
        {
            Debug.LogWarning("korkuOyn: doku bulunamadı: " + texPath);
            return paper;
        }
        string path = $"{Folder}/Tabela {texName}.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(baseMat);
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.color = new Color(0.85f, 0.85f, 0.85f);
        mat.mainTexture = tex;
        if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", 0.08f);
        if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", 0f);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    Material Make(string name, Color color, float smoothness, float metallic = 0f, Color? emission = null)
    {
        string path = $"{Folder}/{name}.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(baseMat);
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.color = color;
        if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
        if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
        if (emission.HasValue)
        {
            mat.EnableKeyword("_EMISSION");
            mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            mat.SetColor("_EmissionColor", emission.Value);
        }
        mat.enableInstancing = true;
        EditorUtility.SetDirty(mat);
        return mat;
    }

    /// <summary>Blender canavarının dokulu derisi.</summary>
    public Material MonsterModel()
    {
        var tex = ModelLibrary.Tex("Canavar/Canavar_Renk");
        if (tex == null) { Debug.LogWarning("korkuOyn: canavar dokusu yok, düz renk kullanılıyor."); return monsterSkin; }
        var mat = Make("Canavar Model", new Color(0.62f, 0.6f, 0.57f), 0.28f);
        mat.mainTexture = tex;
        var n = ModelLibrary.Tex("Canavar/Canavar_Normal", true);
        if (n != null) { mat.SetTexture("_BumpMap", n); mat.SetFloat("_BumpScale", 1.2f); mat.EnableKeyword("_NORMALMAP"); }
        return mat;
    }

    /// <summary>Kendi boyanmış dokusu olan modeller (Yaşlı Hüsnü gibi): Dukkan/Ad_Renk.png, Ad_Normal.png.</summary>
    Material Painted(string name)
    {
        foreach (var folder in new[] { "Dukkan/", "Harita/" })
        {
            var tex = ModelLibrary.Tex(folder + name + "_Renk");
            if (tex == null) continue;
            var mat = Make(name + " Model", new Color(0.5f, 0.48f, 0.46f), 0.12f);
            mat.mainTexture = tex;
            // Parlama koyu saç ve kumaşı griye çeviriyor
            mat.SetFloat("_SpecularHighlights", 0f);
            mat.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
            mat.SetFloat("_GlossyReflections", 0f);
            mat.EnableKeyword("_GLOSSYREFLECTIONS_OFF");
            var n = ModelLibrary.Tex(folder + name + "_Normal", true);
            if (n != null) { mat.SetTexture("_BumpMap", n); mat.SetFloat("_BumpScale", 1f); mat.EnableKeyword("_NORMALMAP"); }
            return mat;
        }
        Debug.LogWarning("korkuOyn: boyalı model dokusu yok: " + name);
        return cloth;
    }

    public PropMaterials ForRuntime() => new PropMaterials
    {
        wood = wood, darkWood = darkWood, cloth = cloth, rope = rope, glass = glass,
        metal = metal, gold = gold, leather = leather, food = food,
    };

    public MonsterBuilder.Mats ForMonster() => new MonsterBuilder.Mats
    {
        skin = monsterSkin, bone = monsterBone, teeth = monsterTeeth, mouth = monsterMouth,
        eye = monsterEye, cloth = monsterCloth, socket = monsterSocket,
    };
}
