using System.Collections.Generic;
using UnityEngine;

/// <summary>Işıklı güvenli bölge: canavarlar içine giremez, kovalamayı bırakır.</summary>
public class SafeZone : MonoBehaviour
{
    public static readonly List<SafeZone> All = new List<SafeZone>();

    public float radius = 6f;
    public bool active = true;
    [Tooltip("Finaldeki kuşatmada da korur mu (yalnızca yanan mumlar).")]
    public bool holdsInSiege;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => All.Clear();

    void OnEnable() => All.Add(this);
    void OnDisable() => All.Remove(this);

    public static SafeZone At(Vector3 p, float margin = 0f)
    {
        foreach (var z in All)
        {
            if (!z.active) continue;
            if (MansionFinal.SiegeRemaining > 0f && !z.holdsInSiege) continue; // finalde sadece mumlar korur
            var d = p - z.transform.position;
            d.y = 0f;
            if (d.magnitude < z.radius + margin) return z;
        }
        return null;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.8f, 0.3f, 0.4f);
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
