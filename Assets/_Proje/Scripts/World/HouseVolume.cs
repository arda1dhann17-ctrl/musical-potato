using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Girilebilen bir evin iç hacmi. Canavarlar kovalamıyorlarsa evlere girmez;
/// oyuncu evden çıkınca kapının önündeki canavarlar uzaklaşır (adil kaçış payı).
/// </summary>
public class HouseVolume : MonoBehaviour
{
    public static readonly List<HouseVolume> All = new List<HouseVolume>();

    public Vector3 center, half;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => All.Clear();

    void OnEnable() => All.Add(this);
    void OnDisable() => All.Remove(this);

    public bool Contains(Vector3 p, float margin = 0f)
    {
        var l = transform.InverseTransformPoint(p) - center;
        return Mathf.Abs(l.x) <= half.x + margin && Mathf.Abs(l.y) <= half.y + 1f && Mathf.Abs(l.z) <= half.z + margin;
    }

    public static HouseVolume At(Vector3 p, float margin = 0f)
    {
        foreach (var h in All) if (h.Contains(p, margin)) return h;
        return null;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = new Color(0.3f, 0.8f, 1f, 0.5f);
        Gizmos.DrawWireCube(center, half * 2f);
    }
}
