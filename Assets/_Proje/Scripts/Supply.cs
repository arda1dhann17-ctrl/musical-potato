using UnityEngine;

/// <summary>Yerde duran, toplanabilen erzak.</summary>
public class Supply : MonoBehaviour, IInteractable
{
    public int amount = 1;

    float baseY;

    public string Prompt => amount > 1 ? $"[E] Erzak topla (+{amount})" : "[E] Erzak topla";

    void Start()
    {
        baseY = transform.position.y;
    }

    void Update()
    {
        // Karanlıkta fark edilsin diye hafifçe döner ve süzülür.
        transform.Rotate(0f, 45f * Time.deltaTime, 0f, Space.World);
        var p = transform.position;
        p.y = baseY + Mathf.Sin(Time.time * 2f + p.x) * 0.08f;
        transform.position = p;
    }

    public void Interact(PlayerController player)
    {
        GameManager.Instance.AddSupplies(amount);
        Destroy(gameObject);
    }

    /// <summary>Hem sahne kurucusu hem de oyun içi düşürme için erzak oluşturur.</summary>
    public static Supply Create(Vector3 groundPos, int amount, Material material)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "Erzak";
        go.transform.position = groundPos + Vector3.up * 0.35f;
        go.transform.localScale = Vector3.one * 0.4f;
        go.GetComponent<BoxCollider>().isTrigger = true; // oyuncu takılmasın
        if (material != null) go.GetComponent<Renderer>().sharedMaterial = material;

        var glow = new GameObject("Parıltı").AddComponent<Light>();
        glow.transform.SetParent(go.transform, false);
        glow.type = LightType.Point;
        glow.range = 2.5f;
        glow.intensity = 0.8f;
        glow.color = new Color(1f, 0.75f, 0.4f);

        var supply = go.AddComponent<Supply>();
        supply.amount = amount;
        return supply;
    }
}
