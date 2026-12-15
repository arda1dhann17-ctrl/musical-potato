using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Sandık, dolap ve keselerin minik parıltıları sadece oyuncu yakındayken yanar; lambaların gölgesi de
/// sadece yakında hesaplanır. Uzakta ikisi de seçilmiyor ama tarayıcıda oyunu çok yavaşlatıyordu.
/// Sahnede yeri yoktur, oyun açılınca kendisi oluşur.
/// </summary>
public class NearLights : MonoBehaviour
{
    const float SmallRange = 2f, GlintDistance = 12f, ShadowDistance = 14f, Margin = 1.5f, Interval = 0.2f;

    readonly List<Light> small = new List<Light>();
    readonly List<Light> shadowed = new List<Light>();
    readonly List<LightShadows> shadowKind = new List<LightShadows>();
    float timer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Register()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnScene;
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnScene;
        Create();
    }

    static void OnScene(UnityEngine.SceneManagement.Scene s, UnityEngine.SceneManagement.LoadSceneMode m) => Create();

    static void Create()
    {
        if (GameFlow.Instance != null && FindFirstObjectByType<NearLights>() == null)
            new GameObject("Yakın Işıklar").AddComponent<NearLights>();
    }

    void Start()
    {
        foreach (var l in FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (l.type != LightType.Point) continue;
            // Sadece kendi nesnesinde tek başına duran parıltılar: başka bir şeyi de kapatmayalım
            if (l.range < SmallRange && l.transform.childCount == 0 && l.gameObject.activeSelf && l.GetComponents<Component>().Length == 2) small.Add(l);
            else if (l.shadows != LightShadows.None) { shadowed.Add(l); shadowKind.Add(l.shadows); }
        }
#if UNITY_WEBGL && !UNITY_EDITOR
        // Sis 40 metreden sonrasını zaten kapatıyor; tarayıcı oraları boşuna çizmesin
        foreach (var cam in FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            cam.farClipPlane = Mathf.Min(cam.farClipPlane, 40f);
#endif
        Refresh();
    }

    void Update()
    {
        timer -= Time.unscaledDeltaTime;
        if (timer > 0f) return;
        timer = Interval;
        Refresh();
    }

    void Refresh()
    {
        var flow = GameFlow.Instance;
        if (flow == null || flow.player == null) return;
        var eye = flow.menuCamera != null && flow.menuCamera.isActiveAndEnabled ? flow.menuCamera.transform.position : flow.player.transform.position;
        foreach (var l in small)
        {
            if (l == null) continue;
            bool on = l.gameObject.activeSelf;
            float limit = on ? GlintDistance + Margin : GlintDistance; // sınırda yanıp sönmesin
            bool want = (l.transform.position - eye).sqrMagnitude < limit * limit;
            if (want != on) l.gameObject.SetActive(want);
        }
        for (int i = 0; i < shadowed.Count; i++)
        {
            var l = shadowed[i];
            if (l == null) continue;
            float limit = l.shadows != LightShadows.None ? ShadowDistance + Margin : ShadowDistance;
            var want = (l.transform.position - eye).sqrMagnitude < limit * limit ? shadowKind[i] : LightShadows.None;
            if (l.shadows != want) l.shadows = want;
        }
    }
}
