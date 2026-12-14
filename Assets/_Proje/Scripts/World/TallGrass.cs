using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Uzun çimenlik. İçinde ÇÖMELİRSEN (ve fenerin kapalıysa) canavarlar seni göremez.
/// Saklanmak sadece çimenlikte işe yarar.
/// </summary>
public class TallGrass : MonoBehaviour
{
    public static readonly List<TallGrass> All = new List<TallGrass>();

    [Tooltip("Çimenliğin yarıçapı (metre).")]
    public float radius = 3f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => All.Clear();

    void OnEnable() => All.Add(this);
    void OnDisable() => All.Remove(this);

    /// <summary>Bu nokta bir çimenliğin içinde mi?</summary>
    public static TallGrass At(Vector3 p)
    {
        foreach (var g in All)
        {
            var d = g.transform.position - p;
            d.y = 0f;
            if (d.magnitude < g.radius * 0.9f) return g;
        }
        return null;
    }
}
