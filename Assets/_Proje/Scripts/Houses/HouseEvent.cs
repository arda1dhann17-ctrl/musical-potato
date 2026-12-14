using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Girilebilen özel evlerin ortak tabanı. Her evin kendi olayı vardır; olay çözülünce ev "temizlenir":
/// içi ışıklanır, güvenli bölge olur (canavar giremez, fener şarj olur) ve köy biraz canlanır.
/// </summary>
public abstract class HouseEvent : MonoBehaviour
{
    public static readonly List<HouseEvent> All = new List<HouseEvent>();

    [Tooltip("Kayıt için benzersiz ad.")]
    public string id;
    public string titleTr, titleEn;
    [Tooltip("Evin iç hacmi (yerel): merkez ve yarı boyutlar.")]
    public Vector3 boundsCenter, boundsHalf;
    public Door frontDoor;
    public SafeZone safeZone;
    [Tooltip("Ev temizlenince yanan ışıklar.")]
    public Light[] solvedLights = new Light[0];
    public int coinReward = 6;

    public bool Solved { get; private set; }
    public string Title => Loc.T(titleTr, titleEn);
    protected PlayerController Player => GameFlow.Instance != null ? GameFlow.Instance.player : null;
    protected bool PlayerInside => Player != null && Contains(Player.transform.position);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => All.Clear();

    protected virtual void OnEnable() => All.Add(this);
    protected virtual void OnDisable() => All.Remove(this);

    protected virtual void Awake()
    {
        if (safeZone) safeZone.active = false;
        foreach (var l in solvedLights) if (l) l.enabled = false;
    }

    public bool Contains(Vector3 p)
    {
        var l = transform.InverseTransformPoint(p) - boundsCenter;
        return Mathf.Abs(l.x) <= boundsHalf.x && Mathf.Abs(l.y) <= boundsHalf.y && Mathf.Abs(l.z) <= boundsHalf.z;
    }

    /// <summary>Olay çözüldü: ev temizlenir.</summary>
    protected void Solve()
    {
        if (Solved) return;
        ApplySolved();
        GameManager.Instance.MarkCollected(id);
        GameManager.Instance.HouseSolved(this);
    }

    /// <summary>Kayıttan yüklerken: sessizce temizlenmiş hale getir.</summary>
    public void RestoreSolved() => ApplySolved();

    void ApplySolved()
    {
        Solved = true;
        if (safeZone) safeZone.active = true;
        foreach (var l in solvedLights) if (l) l.enabled = true;
        OnSolved();
    }

    protected virtual void OnSolved() { }

    void OnDrawGizmosSelected()
    {
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = new Color(0.6f, 0.3f, 1f, 0.5f);
        Gizmos.DrawWireCube(boundsCenter, boundsHalf * 2f);
    }
}
