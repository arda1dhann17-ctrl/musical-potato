using System.Collections;
using UnityEngine;

/// <summary>
/// Canavar yakalayınca: kamera canavara döner, canavar yüzüne atılır,
/// ekrana yüzü gelir ve çığlık çalar. Sonra ekran kararır ve köy meydanında uyanırsın.
/// </summary>
public class Jumpscare : MonoBehaviour
{
    public static Jumpscare Instance { get; private set; }
    public static bool Active => Instance != null && Instance.active;

    [Tooltip("Ekrana gelen yüz (Resources/Gorsel/canavar_yuz).")]
    public Texture2D face;
    public float faceDuration = 1.1f;

    bool active;
    float faceAlpha, blackAlpha, faceScale = 1f;
    Vector2 faceShake;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => Instance = null;

    void Awake()
    {
        Instance = this;
        if (face == null) face = Resources.Load<Texture2D>("Gorsel/canavar_yuz");
    }

    public void Begin(Monster monster)
    {
        if (active) return;
        StartCoroutine(Run(monster, monster.transform.position));
    }

    /// <summary>Canavarsız korkutma (ev olayları): yüz ekrana gelir, bir can gider.</summary>
    /// <param name="instead">Verilirse can gitmez; kararmanın sonunda bu çağrılır (ör. evin kapısında uyan).</param>
    public void BeginGhost(Vector3 from, System.Action instead = null)
    {
        if (active) return;
        StartCoroutine(Run(null, from, instead));
    }

    IEnumerator Run(Monster monster, Vector3 from, System.Action instead = null)
    {
        active = true;
        var player = GameFlow.Instance.player;
        player.Frozen = true;
        GameFlow.Instance.SetJumpscare(true);

        // Oyuncuyu canavara döndür, canavarı tam önüne getir
        Vector3 dir = from - player.transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.01f) dir = player.transform.forward;
        dir.Normalize();
        player.transform.rotation = Quaternion.LookRotation(dir);
        if (monster != null)
        {
            monster.transform.position = Shapes.OnGround(player.transform.position + dir * 1.0f);
            monster.transform.rotation = Quaternion.LookRotation(-dir);
            if (monster.rig) monster.rig.SetAttackPose(true);
        }

        AudioManager.Play2D("cigilik", 1f);
        AudioManager.Play2D("gerilim", 0.7f, 0.8f);
        player.Shake(1.4f, 0.12f);
        player.Flicker(1.5f);

        var camT = player.cam.transform;
        Vector3 camBase = camT.position;
        float t = 0f;
        while (t < faceDuration)
        {
            t += Time.deltaTime;
            // Kamera canavarın kafasına kilitlenir, canavar ileri atılır
            if (monster != null)
            {
                Vector3 headPos = monster.rig && monster.rig.head ? monster.rig.head.position : monster.transform.position + Vector3.up * 2f;
                monster.transform.position = Vector3.Lerp(monster.transform.position,
                    Shapes.OnGround(player.transform.position + dir * 0.55f), Time.deltaTime * 6f);
                camT.rotation = Quaternion.Slerp(camT.rotation, Quaternion.LookRotation(headPos - camT.position), Time.deltaTime * 20f);
                if (monster.rig) monster.rig.Animate(0f, true, false, false, camT);
            }
            camT.position = camBase + Random.insideUnitSphere * 0.04f;

            // Yüz önce belirir, sonra büyüyerek ekranı kaplar
            faceAlpha = t < 0.15f ? 0f : Mathf.Clamp01((t - 0.15f) * 8f);
            faceScale = 1f + (t - 0.15f) * 0.9f;
            faceShake = Random.insideUnitCircle * 25f;
            yield return null;
        }

        // Kararma
        for (float f = 0f; f < 0.6f; f += Time.deltaTime)
        {
            blackAlpha = f / 0.6f;
            faceAlpha = 1f - blackAlpha;
            yield return null;
        }
        blackAlpha = 1f;
        faceAlpha = 0f;

        if (monster != null)
        {
            if (monster.rig) monster.rig.SetAttackPose(false);
            monster.TeleportFar();
            monster.RetreatFar();
        }
        player.Frozen = false;
        active = false;
        GameFlow.Instance.SetJumpscare(false);
        if (instead != null) instead();
        else GameManager.Instance.LoseHeart();

        yield return new WaitForSeconds(0.8f);
        for (float f = 0f; f < 1.5f; f += Time.deltaTime)
        {
            blackAlpha = 1f - f / 1.5f;
            yield return null;
        }
        blackAlpha = 0f;
    }

    void OnGUI()
    {
        GUI.depth = -100;
        float w = Screen.width, h = Screen.height;
        if (faceAlpha > 0f && face != null)
        {
            GUI.color = new Color(0f, 0f, 0f, faceAlpha);
            GUI.DrawTexture(new Rect(0, 0, w, h), Texture2D.whiteTexture);
            float size = Mathf.Max(w, h) * 0.9f * faceScale;
            var r = new Rect((w - size) / 2f + faceShake.x, (h - size) / 2f + faceShake.y, size, size);
            GUI.color = new Color(1f, 0.85f, 0.85f, faceAlpha);
            GUI.DrawTexture(r, face, ScaleMode.ScaleToFit, true);
            // Kırmızı yanıp sönme
            GUI.color = new Color(0.6f, 0f, 0f, faceAlpha * (Random.value < 0.5f ? 0.35f : 0f));
            GUI.DrawTexture(new Rect(0, 0, w, h), Texture2D.whiteTexture);
        }
        if (blackAlpha > 0f)
        {
            GUI.color = new Color(0f, 0f, 0f, blackAlpha);
            GUI.DrawTexture(new Rect(0, 0, w, h), Texture2D.whiteTexture);
        }
        GUI.color = Color.white;
    }
}
