using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Bölgeye bağlı yaratıkların ortak tabanı (mezarlıkta ağlayan kadın, ormanda taklitçi, çiftlikte sürünen).
/// Kendi bölgelerinden çıkmazlar. Tütsü hepsini bir süre uzaklaştırır. Yakalarlarsa bir can gider.
/// </summary>
public abstract class RegionHaunt : MonoBehaviour
{
    public static readonly List<RegionHaunt> All = new List<RegionHaunt>();

    public string nameTr, nameEn;
    [Tooltip("Bölgenin merkezi ve yarıçapı (dünya).")]
    public Vector3 center;
    public float radius = 25f;
    [Tooltip("Görünen gövde (gizlenip gösterilir).")]
    public GameObject body;

    protected float repelledUntil;
    bool introduced;

    protected PlayerController Player => GameFlow.Instance != null ? GameFlow.Instance.player : null;
    protected bool Active => Player != null && GameFlow.IsPlaying && !Jumpscare.Active && Time.deltaTime > 0f;
    protected bool Repelled => Time.time < repelledUntil;
    protected bool PlayerInRegion(float margin = 0f) =>
        Player != null && Flat(Player.transform.position - center).magnitude < radius + margin && SafeZone.At(Player.transform.position) == null;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => All.Clear();

    protected virtual void OnEnable() => All.Add(this);
    protected virtual void OnDisable() => All.Remove(this);

    /// <summary>Tütsü: bir süre ortadan kaybolur.</summary>
    public virtual void Repel(float seconds = 40f)
    {
        repelledUntil = Time.time + seconds;
        AudioManager.PlayAt("hirlama", transform.position + Vector3.up, 0.8f, 30f, 1.5f);
        if (body) body.SetActive(false);
    }

    /// <summary>Yaratık oyuncuyu yakaladı: yüz ekrana gelir, bir can gider.</summary>
    protected void Catch()
    {
        if (Jumpscare.Instance != null) Jumpscare.Instance.BeginGhost(transform.position + Vector3.up * 1.4f);
        else GameManager.Instance.LoseHeart();
        repelledUntil = Time.time + 20f;
        if (body) body.SetActive(false);
    }

    /// <summary>İlk karşılaşmada bir kez gösterilen ipucu.</summary>
    protected void Introduce(string tr, string en)
    {
        if (introduced) return;
        introduced = true;
        GameHUD.Show(Loc.T(tr, en), 6f);
    }

    protected static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);

    protected void Face(Vector3 worldPoint, float speed)
    {
        var d = Flat(worldPoint - transform.position);
        if (d.sqrMagnitude < 0.01f) return;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(d), Time.deltaTime * speed);
    }

    /// <summary>Bölgenin içinde, oyuncudan uzak rastgele bir nokta.</summary>
    protected Vector3 RandomPointInRegion(float minFromPlayer)
    {
        for (int i = 0; i < 20; i++)
        {
            var r = Random.insideUnitCircle * radius * 0.9f;
            var p = Shapes.OnGround(center + new Vector3(r.x, 0f, r.y));
            if (Player == null || Vector3.Distance(p, Player.transform.position) > minFromPlayer) return p;
        }
        return Shapes.OnGround(center);
    }
}
