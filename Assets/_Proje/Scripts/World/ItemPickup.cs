using UnityEngine;

/// <summary>Dünyada bulunan bir eşya (pil, çivi, halat...).</summary>
public class ItemPickup : Pickup
{
    public ItemType item;
    public int count = 1;

    public override string Prompt => Loc.T($"[E] {ItemDB.Get(item).name} al", $"[E] Take {ItemDB.Get(item).name}") + (count > 1 ? $" (x{count})" : "");

    protected override bool Collect(PlayerController player)
    {
        GameManager.Instance.AddItem(item, count);
        AudioManager.Play2D("topla", 0.8f, 1.3f);
        GameHUD.Toast(Loc.T($"{ItemDB.Get(item).name} bulundu", $"Found {ItemDB.Get(item).name}"));
        return true;
    }

    public static ItemPickup Create(Vector3 groundPos, ItemType item, int count, string id, Transform parent = null, PropMaterials mats = null)
    {
        var m = mats ?? GameManager.Materials;
        var root = new GameObject("Eşya: " + item).transform;
        root.SetParent(parent, true);
        root.position = groundPos;
        root.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

        // Küçük bir bez üstünde, eşyanın renginde bir kutu ve ip
        Shapes.Box(root, new Vector3(0, 0.01f, 0), new Vector3(0.5f, 0.02f, 0.4f), m.cloth, new Vector3(0, 12, 0));
        Shapes.Box(root, new Vector3(0, 0.1f, 0), new Vector3(0.26f, 0.16f, 0.18f), m.metal);
        Shapes.Box(root, new Vector3(0, 0.19f, 0), new Vector3(0.18f, 0.02f, 0.1f), m.gold);
        Shapes.Box(root, new Vector3(0, 0.1f, 0), new Vector3(0.27f, 0.03f, 0.19f), m.rope);

        AddTrigger(root.gameObject, new Vector3(0, 0.15f, 0), new Vector3(0.6f, 0.4f, 0.5f));
        AddGlint(root, new Color(0.7f, 0.85f, 1f), 1.3f, 0.45f);
        var p = root.gameObject.AddComponent<ItemPickup>();
        p.item = item;
        p.count = count;
        p.id = id;
        return p;
    }
}
