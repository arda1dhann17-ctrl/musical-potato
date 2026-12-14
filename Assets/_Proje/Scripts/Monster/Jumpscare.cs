using System.Collections;
using UnityEngine;

/// <summary>
/// Canavar yakalayınca: kamera canavara döner, önce karanlıkta sadece iki parlak göz
/// görünür (hırıltı), sonra fener titreyerek yüzü aydınlatır, çığlık çalar ve yüz
/// ekranı kaplar. Sonra ekran kararır ve köy meydanında uyanırsın.
/// Eski yüz: Assets/_Proje/Arsiv/canavar_yuz_eski.png
/// </summary>
public class Jumpscare : MonoBehaviour
{
    public static Jumpscare Instance { get; private set; }
    public static bool Active => Instance != null && Instance.active;

    [Tooltip("Ekrana gelen yüz (Resources/Gorsel/canavar_yuz).")]
    public Texture2D face;
    [Tooltip("İlk an: karanlıkta sadece parlayan gözler (Resources/Gorsel/canavar_goz). Boşsa bu adım atlanır.")]
    public Texture2D eyes;
    public float faceDuration = 1.3f;
    [Tooltip("Gözlerin karanlıkta tek başına göründüğü süre. Uzarsa gerilim artar ama yakalanma yavaşlar.")]
    public float eyesTime = 0.3f;
    [Tooltip("Resmin hangi yüksekliği ekranın ortasına gelsin (0 = üst, 1 = alt). 0.58: gözlerle ağzın arası. Küçülürse alın, büyürse çene ortalanır.")]
    [Range(0f, 1f)] public float focusY = 0.58f;

    bool active;
    float faceAlpha, eyesAlpha, blackAlpha, faceScale = 1f;
    Vector2 faceShake;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => Instance = null;

    void Awake()
    {
        Instance = this;
        if (face == null) face = Resources.Load<Texture2D>("Gorsel/canavar_yuz");
        if (eyes == null) eyes = Resources.Load<Texture2D>("Gorsel/canavar_goz");
    }

    public void Begin(Monster monster)
    {
        if (active) return;
        StartCoroutine(Run(monster));
    }

    IEnumerator Run(Monster monster)
    {
        active = true;
        var player = GameFlow.Instance.player;
        player.Frozen = true;
        GameFlow.Instance.SetJumpscare(true);

        // Oyuncuyu canavara döndür, canavarı tam önüne getir
        Vector3 dir = monster.transform.position - player.transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.01f) dir = player.transform.forward;
        dir.Normalize();
        player.transform.rotation = Quaternion.LookRotation(dir);
        monster.transform.position = Shapes.OnGround(player.transform.position + dir * 1.0f);
        monster.transform.rotation = Quaternion.LookRotation(-dir);
        if (monster.rig) monster.rig.SetAttackPose(true);

        // Önce sessizliğe yakın bir hırıltı: çığlık, yüz göründüğü an gelecek
        AudioManager.Play2D("hirlama", 0.8f, 0.85f);
        player.Flicker(1.7f);

        var camT = player.cam.transform;
        Vector3 camBase = camT.position;
        float eyesStart = 0.1f;                               // kamera dönerken kısa boşluk
        float reveal = eyes != null ? eyesStart + eyesTime : 0.15f;  // yüzün ilk göründüğü an
        bool screamed = false;
        float t = 0f;
        while (t < faceDuration)
        {
            t += Time.deltaTime;
            // Kamera canavarın kafasına kilitlenir, canavar ileri atılır
            Vector3 headPos = monster.rig && monster.rig.head ? monster.rig.head.position : monster.transform.position + Vector3.up * 2f;
            monster.transform.position = Vector3.Lerp(monster.transform.position,
                Shapes.OnGround(player.transform.position + dir * 0.55f), Time.deltaTime * 6f);
            camT.rotation = Quaternion.Slerp(camT.rotation, Quaternion.LookRotation(headPos - camT.position), Time.deltaTime * 20f);
            camT.position = camBase + Random.insideUnitSphere * 0.04f;
            if (monster.rig) monster.rig.Animate(0f, true, false, false, camT);

            if (!screamed && t >= reveal)
            {
                screamed = true;
                AudioManager.Play2D("cigilik", 1f);
                AudioManager.Play2D("gerilim", 0.7f, 0.8f);
                player.Shake(1.2f, 0.12f);
            }

            // 1) Karanlıkta sadece gözler: hızlı belirir, neredeyse kıpırdamaz
            eyesAlpha = eyes == null || t < eyesStart ? 0f : Mathf.Clamp01((t - eyesStart) * 10f);

            // 2) Fener titreyerek yüzü gösterir: yan, sön, yan. Sonra yüz büyüyerek ekranı kaplar
            float r = t - reveal;
            bool lit = r >= 0f && !(r > 0.05f && r < 0.11f);
            faceAlpha = lit ? 1f : 0f;
            faceScale = 1f + Mathf.Max(0f, r) * 0.9f;
            faceShake = Random.insideUnitCircle * (r < 0f ? 4f : 25f);
            yield return null;
        }

        // Kararma
        for (float f = 0f; f < 0.6f; f += Time.deltaTime)
        {
            blackAlpha = f / 0.6f;
            faceAlpha = 1f - blackAlpha;
            eyesAlpha = faceAlpha;
            yield return null;
        }
        blackAlpha = 1f;
        faceAlpha = 0f;
        eyesAlpha = 0f;

        if (monster.rig) monster.rig.SetAttackPose(false);
        monster.TeleportFar();
        monster.RetreatFar();
        player.Frozen = false;
        active = false;
        GameFlow.Instance.SetJumpscare(false);
        GameManager.Instance.LoseHeart();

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
        float cover = Mathf.Max(faceAlpha, eyesAlpha);
        if (cover > 0f && (face != null || eyes != null))
        {
            GUI.color = new Color(0f, 0f, 0f, cover);
            GUI.DrawTexture(new Rect(0, 0, w, h), Texture2D.whiteTexture);
            float size = Mathf.Max(w, h) * 0.9f * faceScale;
            float lift = (focusY - 0.5f) * size;   // geniş ekranda ağız alttan taşmasın diye yüzü biraz yukarı al
            var r = new Rect((w - size) / 2f + faceShake.x, (h - size) / 2f - lift + faceShake.y, size, size);
            if (faceAlpha > 0f && face != null)
            {
                GUI.color = new Color(1f, 1f, 1f, faceAlpha);
                GUI.DrawTexture(r, face, ScaleMode.ScaleToFit, true);
                // Fener titremesi: yüz bir an kararıp geri gelir (eski kırmızı yanıp sönme yerine)
                GUI.color = new Color(0f, 0f, 0f, faceAlpha * (Random.value < 0.25f ? 0.55f : 0f));
                GUI.DrawTexture(new Rect(0, 0, w, h), Texture2D.whiteTexture);
            }
            else if (eyes != null)
            {
                GUI.color = new Color(1f, 1f, 1f, eyesAlpha);
                GUI.DrawTexture(r, eyes, ScaleMode.ScaleToFit, true);
            }
        }
        if (blackAlpha > 0f)
        {
            GUI.color = new Color(0f, 0f, 0f, blackAlpha);
            GUI.DrawTexture(new Rect(0, 0, w, h), Texture2D.whiteTexture);
        }
        GUI.color = Color.white;
    }
}
