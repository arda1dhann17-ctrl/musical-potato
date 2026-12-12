using UnityEngine;

/// <summary>
/// Canavarın iskeleti ve hareketleri. Kemikler basit şekillerden kurulur,
/// yürüme, saldırı, donup bakma ve seğirme hareketleri kodla yapılır.
/// </summary>
public class MonsterRig : MonoBehaviour
{
    public Transform body, torso, neck, head, jaw;
    public Transform upperArmL, upperArmR, foreArmL, foreArmR;
    public Transform thighL, thighR, shinL, shinR;
    public Transform[] fingersL, fingersR;
    public Transform[] cloth;

    float phase, twitchTimer, attack;
    Quaternion twitch = Quaternion.identity, twitchTarget = Quaternion.identity;
    bool attackPose;

    /// <summary>Jumpscare için ağzı sonuna kadar açık, kollar iki yana açılmış duruş.</summary>
    public void SetAttackPose(bool on) => attackPose = on;

    public void Animate(float speed01, bool aggressive, bool stunned, bool watching, Transform lookTarget)
    {
        float dt = Time.deltaTime;
        phase += dt * Mathf.Lerp(2f, 9f, speed01) * (speed01 > 0.02f ? 1f : 0f);
        attack = Mathf.MoveTowards(attack, attackPose ? 1f : aggressive ? 0.6f : 0f, dt * (attackPose ? 12f : 3f));
        float s = Mathf.Sin(phase), c = Mathf.Cos(phase);
        float stride = Mathf.Clamp01(speed01 * 1.4f);

        // Gövde: ileri eğik, koşarken daha da eğilir; sersemleyince titrer
        if (torso)
        {
            float lean = 25f + stride * 20f - attack * 15f;
            var shake = stunned ? new Vector3(Random.Range(-6f, 6f), Random.Range(-6f, 6f), Random.Range(-8f, 8f)) : Vector3.zero;
            torso.localRotation = Quaternion.Euler(lean + Mathf.Abs(s) * 4f * stride + shake.x, s * 6f * stride + shake.y, shake.z);
        }
        if (body) body.localPosition = new Vector3(0f, Mathf.Abs(c) * 0.08f * stride, 0f);

        // Bacaklar
        if (thighL) thighL.localRotation = Quaternion.Euler(s * 38f * stride - 10f, 0f, 0f);
        if (thighR) thighR.localRotation = Quaternion.Euler(-s * 38f * stride - 10f, 0f, 0f);
        if (shinL) shinL.localRotation = Quaternion.Euler(20f + Mathf.Max(0f, c) * 50f * stride, 0f, 0f);
        if (shinR) shinR.localRotation = Quaternion.Euler(20f + Mathf.Max(0f, -c) * 50f * stride, 0f, 0f);

        // Kollar: yürürken sarkar ve sallanır, saldırırken öne uzanır
        float armSwing = -s * 30f * stride;
        float reach = Mathf.Lerp(0f, -95f, attack);
        float spread = Mathf.Lerp(8f, 45f, attackPose ? 1f : 0f);
        float jitter = aggressive ? Mathf.Sin(Time.time * 40f) * 3f : 0f;
        if (upperArmL) upperArmL.localRotation = Quaternion.Euler(armSwing + reach + jitter, 0f, -spread);
        if (upperArmR) upperArmR.localRotation = Quaternion.Euler(-armSwing + reach - jitter, 0f, spread);
        if (foreArmL) foreArmL.localRotation = Quaternion.Euler(Mathf.Lerp(-25f, -10f, attack), 0f, 0f);
        if (foreArmR) foreArmR.localRotation = Quaternion.Euler(Mathf.Lerp(-25f, -10f, attack), 0f, 0f);
        CurlFingers(fingersL, attack);
        CurlFingers(fingersR, attack);

        // Kafa: hedefe bakar, ara sıra ani ve doğal olmayan seğirmeler
        twitchTimer -= dt;
        if (twitchTimer <= 0f)
        {
            twitchTimer = Random.Range(watching ? 0.25f : 0.6f, watching ? 0.9f : 2.5f);
            twitchTarget = Quaternion.Euler(Random.Range(-15f, 15f), Random.Range(-25f, 25f), Random.Range(-35f, 35f) * (watching ? 1.4f : 1f));
        }
        twitch = Quaternion.Slerp(twitch, twitchTarget, dt * 25f); // çok hızlı = seğirme
        if (head)
        {
            Quaternion look = Quaternion.identity;
            if (lookTarget && head.parent)
            {
                var dirLocal = head.parent.InverseTransformDirection(lookTarget.position - head.position);
                if (dirLocal.sqrMagnitude > 0.01f) look = Quaternion.LookRotation(dirLocal.normalized, Vector3.up);
            }
            head.localRotation = Quaternion.Slerp(head.localRotation, look * twitch, dt * 6f);
        }

        // Çene
        if (jaw)
        {
            float open = attackPose ? 50f : aggressive ? 22f + Mathf.Sin(Time.time * 17f) * 6f : watching ? 8f : 3f + Mathf.Sin(Time.time * 1.3f) * 2f;
            jaw.localRotation = Quaternion.Slerp(jaw.localRotation, Quaternion.Euler(open, 0f, 0f), dt * 18f);
        }

        // Paçavralar
        if (cloth != null)
            for (int i = 0; i < cloth.Length; i++)
                if (cloth[i]) cloth[i].localRotation = Quaternion.Euler(Mathf.Sin(Time.time * 2.1f + i) * 8f + stride * 25f, 0f, Mathf.Cos(Time.time * 1.7f + i * 2f) * 6f);
    }

    static void CurlFingers(Transform[] fingers, float attack)
    {
        if (fingers == null) return;
        for (int i = 0; i < fingers.Length; i++)
            if (fingers[i]) fingers[i].localRotation = Quaternion.Euler(Mathf.Lerp(35f, -10f, attack), 0f, (i - 1.5f) * Mathf.Lerp(6f, 18f, attack));
    }
}
