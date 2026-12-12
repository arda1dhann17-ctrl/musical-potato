using System.Collections.Generic;
using UnityEngine;

/// <summary>Yerden alınabilen her şeyin ortak tabanı. Kayıt için benzersiz bir kimliği vardır.</summary>
public abstract class Pickup : MonoBehaviour, IInteractable
{
    public static readonly List<Pickup> All = new List<Pickup>();

    [Tooltip("Sahne kurucusunun verdiği kimlik. Oyun içinde düşen nesnelerde boştur.")]
    public string id;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => All.Clear();

    protected virtual void OnEnable() => All.Add(this);
    protected virtual void OnDisable() => All.Remove(this);

    public abstract string Prompt { get; }

    public void Interact(PlayerController player)
    {
        if (!Collect(player)) return;
        if (!string.IsNullOrEmpty(id)) GameManager.Instance.MarkCollected(id);
        Destroy(gameObject);
    }

    /// <summary>Toplandığında ne olacağı. false dönerse nesne yerinde kalır.</summary>
    protected abstract bool Collect(PlayerController player);

    /// <summary>Hafif bir parıltı: karanlıkta fenerle bulunabilsin diye.</summary>
    protected static void AddGlint(Transform parent, Color color, float range = 1.6f, float intensity = 0.5f)
    {
        Shapes.PointLight(parent, new Vector3(0f, 0.4f, 0f), color, range, intensity);
    }

    protected static BoxCollider AddTrigger(GameObject go, Vector3 center, Vector3 size)
    {
        var c = go.AddComponent<BoxCollider>();
        c.isTrigger = true;
        c.center = center;
        c.size = size;
        return c;
    }
}
