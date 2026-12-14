using UnityEngine;

/// <summary>Akçe kesesi: dükkanda alışveriş için para.</summary>
public class CoinPouch : Pickup
{
    public int amount = 4;

    public override string Prompt => Loc.T($"[E] Akçe kesesi al  (+{amount} akçe)", $"[E] Take coin pouch  (+{amount} coins)");

    protected override bool Collect(PlayerController player)
    {
        GameManager.Instance.AddCoins(amount);
        AudioManager.Play2D("para", 0.8f);
        GameHUD.Toast(Loc.T($"+{amount} akçe", $"+{amount} coins"));
        return true;
    }

    public static CoinPouch Create(Vector3 groundPos, int amount, string id, Transform parent = null, PropMaterials mats = null)
    {
        var m = mats ?? GameManager.Materials;
        var root = new GameObject("Akçe Kesesi").transform;
        root.SetParent(parent, true);
        root.position = groundPos;
        root.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

        Shapes.Ball(root, new Vector3(0, 0.1f, 0), new Vector3(0.22f, 0.2f, 0.2f), m.leather);
        Shapes.Cyl(root, new Vector3(0, 0.21f, 0), 0.08f, 0.06f, m.leather);
        Shapes.Cyl(root, new Vector3(0, 0.2f, 0), 0.1f, 0.02f, m.rope);
        for (int i = 0; i < 5; i++)
        {
            var p = new Vector3(0.12f + i * 0.04f, 0.01f + (i % 2) * 0.012f, Mathf.Sin(i * 1.7f) * 0.08f);
            Shapes.Cyl(root, p, 0.06f, 0.012f, m.gold, new Vector3(Random.Range(-10f, 10f), 0, Random.Range(-10f, 10f)));
        }

        AddTrigger(root.gameObject, new Vector3(0.05f, 0.15f, 0), new Vector3(0.6f, 0.4f, 0.5f));
        AddGlint(root, new Color(1f, 0.85f, 0.4f), 1.3f, 0.45f);
        var c = root.gameObject.AddComponent<CoinPouch>();
        c.amount = amount;
        c.id = id;
        return c;
    }
}
