using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Oyuncunun yere kurduğu tuzak veya alarm ipi. TEK KULLANIMLIK: kurulunca geri toplanamaz,
/// bir kez çalışınca kırılıp yok olur.
/// </summary>
public class PlacedTrap : MonoBehaviour
{
    public static readonly List<PlacedTrap> All = new List<PlacedTrap>();

    public ItemType type;
    public float triggerRadius = 1.1f;
    public bool sprung;
    Transform jawA, jawB;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => All.Clear();

    void OnEnable() => All.Add(this);
    void OnDisable() => All.Remove(this);

    /// <summary>Canavar üstünden geçtiğinde çağrılır.</summary>
    public void Trigger(Monster monster)
    {
        if (sprung) return;
        sprung = true;
        if (type == ItemType.Tuzak)
        {
            // Canavar yaralanır, bir süre kıvranır, sonra kaçıp gider. Tuzak kırılır.
            AudioManager.PlayAt("kapan", transform.position, 1f, 35f);
            monster.Stun(6f, true);
            if (jawA) jawA.localRotation = Quaternion.Euler(0, 0, -80);
            if (jawB) jawB.localRotation = Quaternion.Euler(0, 0, 80);
            GameHUD.Show(Loc.T("Bir tuzak kapandı! Canavar " + GameHUD.Direction(transform.position) + " tarafta yaralandı. Tuzak kırıldı.", "A trap snapped shut! The monster was wounded to the " + GameHUD.Direction(transform.position) + ". The trap broke."), 4f);
            Destroy(gameObject, 6.5f);
        }
        else
        {
            AudioManager.PlayAt("zil", transform.position, 1f, 60f);
            GameHUD.Show(Loc.T("Zil çaldı! Bir şey " + GameHUD.Direction(transform.position) + " taraftaki ipi geçti.", "A bell rang! Something crossed the wire to the " + GameHUD.Direction(transform.position) + "."), 4f);
            Destroy(gameObject, 3f);
        }
    }

    public static PlacedTrap Create(ItemType type, Vector3 pos, float rotY)
    {
        var m = GameManager.Materials;
        var root = new GameObject(type == ItemType.Tuzak ? "Kurulu Tuzak" : "Alarm İpi").transform;
        root.position = pos;
        root.rotation = Quaternion.Euler(0, rotY, 0);
        var trap = root.gameObject.AddComponent<PlacedTrap>();
        trap.type = type;

        if (type == ItemType.Tuzak)
        {
            Shapes.Cyl(root, new Vector3(0, 0.02f, 0), 0.6f, 0.03f, m.metal);
            Shapes.Cyl(root, new Vector3(0, 0.04f, 0), 0.18f, 0.03f, m.metal);
            var a = Shapes.Group(root, "Çene A", new Vector3(-0.28f, 0.03f, 0));
            var b = Shapes.Group(root, "Çene B", new Vector3(0.28f, 0.03f, 0));
            for (int i = -3; i <= 3; i++)
            {
                Shapes.Box(a, new Vector3(0.02f, 0.04f, i * 0.07f), new Vector3(0.02f, 0.08f, 0.03f), m.metal, new Vector3(0, 0, 0));
                Shapes.Box(b, new Vector3(-0.02f, 0.04f, i * 0.07f), new Vector3(0.02f, 0.08f, 0.03f), m.metal);
            }
            trap.jawA = a;
            trap.jawB = b;
            Shapes.Cyl(root, new Vector3(0.45f, 0.01f, 0), 0.5f, 0.015f, m.metal, new Vector3(0, 0, 90)); // zincir
            trap.triggerRadius = 1.0f;
        }
        else
        {
            for (int s = -1; s <= 1; s += 2)
            {
                Shapes.Cyl(root, new Vector3(s * 2f, 0.3f, 0), 0.06f, 0.6f, m.wood);
                Shapes.Ball(root, new Vector3(s * 2f, 0.55f, 0.06f), Vector3.one * 0.08f, m.gold);
            }
            Shapes.Cyl(root, new Vector3(0, 0.3f, 0), 0.015f, 4f, m.rope, new Vector3(0, 0, 90));
            trap.triggerRadius = 2.1f;
        }

        var col = root.gameObject.AddComponent<BoxCollider>();
        col.isTrigger = true;
        col.center = new Vector3(0, 0.2f, 0);
        col.size = type == ItemType.Tuzak ? new Vector3(0.8f, 0.4f, 0.8f) : new Vector3(4.2f, 0.6f, 0.4f);
        return trap;
    }

    /// <summary>Canavarın bu tuzağı tetikleyip tetiklemediği.</summary>
    public bool Touches(Vector3 p)
    {
        if (sprung) return false;
        var local = transform.InverseTransformPoint(p);
        if (type == ItemType.Tuzak) return new Vector2(local.x, local.z).magnitude < triggerRadius;
        return Mathf.Abs(local.x) < triggerRadius && Mathf.Abs(local.z) < 0.6f;
    }
}
