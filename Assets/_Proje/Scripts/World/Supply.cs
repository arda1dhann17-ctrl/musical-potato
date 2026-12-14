using UnityEngine;

/// <summary>Erzak: köyü onarmak için toplanır. Dört farklı görünüşü vardır.</summary>
public class Supply : Pickup
{
    public const int VariantCount = 4;
    static readonly string[] Names = { "Tahıl çuvalı", "Erzak sandığı", "Turşu kavanozları", "Odun demeti" };
    static readonly string[] NamesEn = { "Grain sack", "Supply crate", "Pickle jars", "Bundle of firewood" };

    public int amount = 1;
    public int variant;

    public override string Prompt => Loc.T($"[E] {Names[Mathf.Clamp(variant, 0, Names.Length - 1)]} al  (+{amount} erzak)", $"[E] Take {NamesEn[Mathf.Clamp(variant, 0, NamesEn.Length - 1)]}  (+{amount} supplies)");

    protected override bool Collect(PlayerController player)
    {
        GameManager.Instance.AddSupplies(amount);
        AudioManager.Play2D("topla", 0.8f);
        GameHUD.Toast(Loc.T($"+{amount} erzak", $"+{amount} supplies"));
        return true;
    }

    /// <summary>Hem sahne kurucusu hem de oyun içi düşürme için erzak oluşturur.</summary>
    public static Supply Create(Vector3 groundPos, int amount, int variant, string id = null, Transform parent = null, PropMaterials mats = null)
    {
        var m = mats ?? GameManager.Materials;
        var root = new GameObject("Erzak").transform;
        root.SetParent(parent, true);
        root.position = groundPos;
        root.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

        switch (variant)
        {
            case 0: // Tahıl çuvalı
                Shapes.Ball(root, new Vector3(0, 0.32f, 0), new Vector3(0.55f, 0.65f, 0.45f), m.cloth);
                Shapes.Ball(root, new Vector3(0, 0.15f, 0), new Vector3(0.6f, 0.32f, 0.5f), m.cloth);
                Shapes.Cyl(root, new Vector3(0, 0.66f, 0), 0.16f, 0.14f, m.cloth);
                Shapes.Cyl(root, new Vector3(0, 0.62f, 0), 0.2f, 0.04f, m.rope);
                Shapes.Ball(root, new Vector3(0, 0.76f, 0), new Vector3(0.22f, 0.1f, 0.22f), m.cloth);
                Shapes.Box(root, new Vector3(0.12f, 0.02f, 0.3f), new Vector3(0.1f, 0.02f, 0.08f), m.food, new Vector3(0, 30, 0)); // dökülen tahıl
                Shapes.Box(root, new Vector3(-0.05f, 0.02f, 0.34f), new Vector3(0.08f, 0.02f, 0.06f), m.food, new Vector3(0, -20, 0));
                break;

            case 1: // Erzak sandığı
                Shapes.Box(root, new Vector3(0, 0.25f, 0), new Vector3(0.7f, 0.46f, 0.5f), m.wood);
                for (int i = -1; i <= 1; i += 2)
                {
                    Shapes.Box(root, new Vector3(i * 0.33f, 0.25f, 0), new Vector3(0.06f, 0.5f, 0.54f), m.darkWood);
                    Shapes.Box(root, new Vector3(0, 0.25f, i * 0.23f), new Vector3(0.74f, 0.06f, 0.06f), m.darkWood);
                }
                Shapes.Box(root, new Vector3(0, 0.5f, 0), new Vector3(0.74f, 0.05f, 0.54f), m.darkWood);
                Shapes.Box(root, new Vector3(0, 0.33f, 0.26f), new Vector3(0.12f, 0.1f, 0.02f), m.metal);
                Shapes.Ball(root, new Vector3(0.15f, 0.58f, 0.05f), new Vector3(0.14f, 0.1f, 0.12f), m.food); // üstte ekmek
                break;

            case 2: // Kavanozlar
                for (int i = 0; i < 3; i++)
                {
                    var p = new Vector3(Mathf.Cos(i * 2.1f) * 0.13f, 0f, Mathf.Sin(i * 2.1f) * 0.13f);
                    float h = 0.26f + i * 0.04f;
                    Shapes.Cyl(root, p + new Vector3(0, h * 0.5f, 0), 0.16f, h, m.glass);
                    Shapes.Cyl(root, p + new Vector3(0, h * 0.42f, 0), 0.13f, h * 0.7f, m.food);
                    Shapes.Cyl(root, p + new Vector3(0, h + 0.015f, 0), 0.17f, 0.03f, m.metal);
                }
                Shapes.Box(root, new Vector3(0, 0.02f, 0), new Vector3(0.55f, 0.04f, 0.45f), m.darkWood); // tepsi
                break;

            default: // Odun demeti
                for (int i = 0; i < 5; i++)
                {
                    float x = (i % 3 - 1) * 0.15f + (i >= 3 ? 0.075f : 0f);
                    float y = 0.08f + (i >= 3 ? 0.14f : 0f);
                    Shapes.Cyl(root, new Vector3(x, y, 0), 0.15f, 0.8f, i % 2 == 0 ? m.wood : m.darkWood, new Vector3(90, 0, 0));
                }
                Shapes.Cyl(root, new Vector3(0, 0.13f, 0.2f), 0.52f, 0.04f, m.rope, new Vector3(90, 0, 0));
                Shapes.Cyl(root, new Vector3(0, 0.13f, -0.2f), 0.52f, 0.04f, m.rope, new Vector3(90, 0, 0));
                break;
        }

        AddTrigger(root.gameObject, new Vector3(0, 0.35f, 0), new Vector3(0.9f, 0.8f, 0.9f));
        AddGlint(root, new Color(1f, 0.7f, 0.4f));
        var s = root.gameObject.AddComponent<Supply>();
        s.amount = amount;
        s.variant = variant;
        s.id = id;
        return s;
    }
}
