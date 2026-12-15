using System.Collections.Generic;
using UnityEngine;

/// <summary>Oyun içi ekran bilgileri: can, akçe, pil, pusula, görev, eşya çubuğu, mesajlar.</summary>
public class GameHUD : MonoBehaviour
{
    static GameHUD instance;

    string message;
    float messageUntil, hintUntil;
    readonly List<(string text, float until)> toasts = new List<(string, float)>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => instance = null;

    void Awake() => instance = this;

    public static void Show(string text, float seconds)
    {
        if (instance == null) return;
        instance.message = text;
        instance.messageUntil = Time.unscaledTime + seconds;
    }

    public static void Toast(string text, float seconds = 2.2f)
    {
        if (instance == null) return;
        instance.toasts.Add((text, Time.unscaledTime + seconds));
        if (instance.toasts.Count > 4) instance.toasts.RemoveAt(0);
    }

    public static void ShowControlsHint()
    {
        if (instance != null) instance.hintUntil = Time.unscaledTime + 14f;
    }

    /// <summary>Oyuncuya göre bir noktanın pusula yönü ("kuzeydoğu" gibi).</summary>
    public static string Direction(Vector3 worldPos)
    {
        var p = GameFlow.Instance != null && GameFlow.Instance.player ? GameFlow.Instance.player.transform.position : Vector3.zero;
        var d = worldPos - p;
        float ang = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
        string[] names = Loc.En ? new[] { "north", "northeast", "east", "southeast", "south", "southwest", "west", "northwest" }
                                 : new[] { "kuzey", "kuzeydoğu", "doğu", "güneydoğu", "güney", "güneybatı", "batı", "kuzeybatı" };
        int i = Mathf.RoundToInt(((ang + 360f) % 360f) / 45f) % 8;
        return names[i];
    }

    /// <summary>Cinli evde dedektörün göstergesi: doğru yere yaklaştıkça dolar ve kızarır.</summary>
    static void DrawDetector(float s, float w, float h)
    {
        float v = HauntedHouse.DetectorReading;
        if (v < 0f) return;
        float bw = 260 * s, bh = 16 * s, x = w / 2 - bw / 2, y = h - 250 * s;
        UI.Fill(new Rect(x - 3 * s, y - 3 * s, bw + 6 * s, bh + 6 * s), new Color(0, 0, 0, 0.6f));
        float pulse = 0.75f + Mathf.Sin(Time.time * (4f + v * 20f)) * 0.25f;
        UI.Fill(new Rect(x, y, bw * Mathf.Max(0.04f, v), bh), Color.Lerp(new Color(0.3f, 0.8f, 0.9f), new Color(1f, 0.25f, 0.2f), v) * pulse);
        UI.Shadowed(new Rect(0, y - 30 * s, w, 28 * s), Loc.T("DEDEKTÖR", "DETECTOR"), UI.LabelCenter, 2f);
    }

    void OnGUI()
    {
        var state = GameFlow.State;
        if (state != FlowState.Playing && state != FlowState.Jumpscare) return;
        UI.Init();
        var gm = GameManager.Instance;
        var player = GameFlow.Instance.player;
        if (gm == null || player == null) return;
        float s = UI.S, w = Screen.width, h = Screen.height;

        // Korku: kenarlar kararır ve kızarır
        UI.DrawVignette(0.55f + player.Fear * 0.45f, Color.black);
        if (player.Fear > 0.3f) UI.DrawVignette((player.Fear - 0.3f) * 0.9f * (0.75f + Mathf.Sin(Time.time * 7f) * 0.25f), new Color(0.5f, 0f, 0f));
        if (GameSettings.Brightness < 1f) UI.Fill(new Rect(0, 0, w, h), new Color(0, 0, 0, (1f - GameSettings.Brightness) * 0.5f));
        UI.DrawGrain(0.045f);

        if (state == FlowState.Jumpscare) return;

        DrawStats(gm, player, s);
        DrawCompass(player, s, w);
        DrawObjective(gm, player, s, w);
        DrawHotbar(gm, player, s, w, h);
        DrawDetector(s, w, h);

        // Çimenlikte saklanma
        if (player.InTallGrass)
        {
            string t = player.HiddenInGrass ? "<color=#9fc07a>" + Loc.T("SAKLANIYORSUN", "HIDDEN") + "</color>"
                     : player.Crouching ? Loc.T("Fenerin açık, seni görebilirler (F)", "Your flashlight is on, they can see you (F)")
                     : Loc.T("Uzun çimenlik: çömel (C) ve saklan", "Tall grass: crouch (C) to hide");
            UI.Shadowed(new Rect(0, h - 210 * s, w, 34 * s), t, UI.LabelCenter, 2f);
        }

        // Nişangâh ve etkileşim yazısı
        bool hasTarget = player.CurrentTarget != null;
        float cs = hasTarget ? 8 * s : 4 * s;
        UI.Fill(new Rect(w / 2 - cs / 2, h / 2 - cs / 2, cs, cs), new Color(1f, 1f, 1f, hasTarget ? 0.9f : 0.45f));
        if (hasTarget)
        {
            var r = new Rect(w * 0.15f, h * 0.58f, w * 0.7f, 50 * s);
            UI.Shadowed(r, player.CurrentTarget.Prompt, UI.LabelCenter, 2f);
        }

        // Mesaj
        if (Time.unscaledTime < messageUntil && !string.IsNullOrEmpty(message))
        {
            float a = Mathf.Clamp01((messageUntil - Time.unscaledTime) * 2f);
            var st = UI.LabelCenter;
            var col = st.normal.textColor;
            st.normal.textColor = new Color(col.r, col.g, col.b, a);
            UI.Shadowed(new Rect(w * 0.15f, h * 0.70f, w * 0.7f, 100 * s), message, st, 2f);
            st.normal.textColor = col;
        }

        // Bildirimler
        toasts.RemoveAll(t => t.until < Time.unscaledTime);
        for (int i = 0; i < toasts.Count; i++)
            UI.Shadowed(new Rect(0, 110 * s + i * 34 * s, w, 34 * s), toasts[i].text, UI.LabelCenter, 2f);

        // Kontroller
        if (Time.unscaledTime < hintUntil)
        {
            bool touch = GameSettings.TouchMode;
            var r = touch ? new Rect(30 * s, 300 * s, 520 * s, 230 * s) : new Rect(w - 520 * s, h - 330 * s, 500 * s, 230 * s);
            UI.Panel(r);
            GUI.Label(new Rect(r.x + 20 * s, r.y + 12 * s, r.width - 40 * s, r.height - 20 * s), touch
                ? Loc.T("<b>KONTROLLER</b>\nSol alt: parmakla yürü\nSağda kaydır: etrafa bak\nETKİLEŞ: al / onar · FENER\nEŞYA: seç · KULLAN · II: duraklat", "<b>CONTROLS</b>\nBottom left: drag to walk\nSwipe right side: look around\nACT: take / repair · LIGHT\nITEM: select · USE · II: pause")
                : Loc.T("<b>KONTROLLER</b>\nWASD yürü · Shift koş · C çömel (çimenlikte saklanır)\nE etkileşim · F fener · J defter\n1-9 / tekerlek eşya seç · Q kullan\nEsc duraklat", "<b>CONTROLS</b>\nWASD walk · Shift run · C crouch (hide in tall grass)\nE interact · F flashlight · J journal\n1-9 / wheel select item · Q use\nEsc pause"), UI.LabelSmall);
        }
    }

    void DrawStats(GameManager gm, PlayerController player, float s)
    {
        float x = 30 * s, y = 26 * s;
        // Canlar
        // Kalpler doku olarak çizilir: tarayıcı (WebGL) yazı tipinde ♥ işareti yok.
        float hs = 34 * s;
        var old = GUI.color;
        for (int i = 0; i < gm.maxHealth; i++)
        {
            var hr = new Rect(x + i * (hs + 6 * s), y - 2 * s, hs, hs);
            GUI.color = new Color(0f, 0f, 0f, 0.7f);
            GUI.DrawTexture(new Rect(hr.x + 2f, hr.y + 2f, hr.width, hr.height), UI.Heart);
            GUI.color = i < gm.Health ? new Color(0.72f, 0.08f, 0.08f) : new Color(0.17f, 0.13f, 0.13f);
            GUI.DrawTexture(hr, UI.Heart);
        }
        GUI.color = old;
        y += 50 * s;

        UI.Shadowed(new Rect(x, y, 400 * s, 36 * s), $"<color=#e0b84a>{Loc.T("Akçe", "Coins")}</color>  <b>{gm.Coins}</b>", UI.Label, 2f);
        y += 44 * s;

        // Pil
        float b = gm.Battery / 100f;
        var bc = Color.Lerp(new Color(0.8f, 0.15f, 0.1f), new Color(0.75f, 0.7f, 0.35f), b * 2f);
        string lightLabel = !player.FlashlightOn ? Loc.T("Fener (kapalı)", "Light (off)")
                          : player.WeakLight ? Loc.T("Fener (zayıf)", "Light (weak)")
                          : Loc.T("Fener", "Light");
        GUI.Label(new Rect(x, y - 6 * s, 140 * s, 30 * s), lightLabel, UI.LabelSmall);
        UI.Bar(new Rect(x + 150 * s, y, 180 * s, 16 * s), b, bc);
        if (player.Charging)
            GUI.Label(new Rect(x + 340 * s, y - 6 * s, 200 * s, 30 * s), $"<color=#e0c46a>{Loc.T("şarj oluyor", "charging")} ({Mathf.RoundToInt(gm.safeChargeCap)}%)</color>", UI.LabelSmall);
        y += 28 * s;

        if (player.Stamina01 < 0.999f)
        {
            GUI.Label(new Rect(x, y - 6 * s, 140 * s, 30 * s), Loc.T("Nefes", "Breath"), UI.LabelSmall);
            UI.Bar(new Rect(x + 150 * s, y, 180 * s, 12 * s), player.Stamina01, new Color(0.6f, 0.65f, 0.7f));
        }
    }

    void DrawCompass(PlayerController player, float s, float w)
    {
        float yaw = player.transform.eulerAngles.y;
        var r = new Rect(w / 2 - 260 * s, 24 * s, 520 * s, 44 * s);
        UI.Fill(r, new Color(0f, 0f, 0f, 0.35f));
        string[] marks = Loc.En ? new[] { "N", "NE", "E", "SE", "S", "SW", "W", "NW" } : new[] { "K", "KD", "D", "GD", "G", "GB", "B", "KB" };
        for (int i = 0; i < 8; i++)
        {
            float delta = Mathf.DeltaAngle(yaw, i * 45f);
            if (Mathf.Abs(delta) > 90f) continue;
            float x = w / 2 + delta / 90f * 250 * s;
            var st = i % 2 == 0 ? UI.LabelCenter : UI.LabelSmall;
            var col = st.normal.textColor;
            st.normal.textColor = new Color(col.r, col.g, col.b, 1f - Mathf.Abs(delta) / 95f);
            GUI.Label(new Rect(x - 40 * s, r.y + 2 * s, 80 * s, 40 * s), i == 0 ? "<color=#c8463a>" + marks[0] + "</color>" : marks[i], new GUIStyle(st) { alignment = TextAnchor.MiddleCenter });
            st.normal.textColor = col;
        }
        UI.Fill(new Rect(w / 2 - 1, r.yMax - 8 * s, 2, 8 * s), UI.Bone);
    }

    void DrawObjective(GameManager gm, PlayerController player, float s, float w)
    {
        UpgradeStation next = null;
        float best = float.MaxValue;
        foreach (var st in UpgradeStation.All)
        {
            if (st.Done) continue;
            float d = Vector3.Distance(st.transform.position, player.transform.position);
            if (d < best) { best = d; next = st; }
        }
        string text = $"<b>{Loc.T("KÖYÜ ONAR", "REPAIR THE VILLAGE")}  {gm.CompletedUpgrades}/{gm.TotalUpgrades}</b>";
        if (gm.TotalHouses > 0) text += $"   <b>{Loc.T("EVLER", "HOUSES")}  {gm.SolvedHouses}/{gm.TotalHouses}</b>";
        text += $"   <b>{Loc.T("SAYFALAR", "PAGES")}  {gm.LetterCount}/{Letters.Count}</b>";
        // Görev zinciri: sıradaki ev ve açılması için gereken onarım
        string quest = QuestLine(gm, player, s, ref next);
        var mansion = MansionFinal.Instance;
        if (MansionFinal.SiegeRemaining >= 0f)
        {
            // Final: gün doğana kalan süre, ekranın üst ortasında büyük
            float r = Mathf.Max(0f, MansionFinal.SiegeRemaining);
            var big = new GUIStyle(UI.LabelCenter) { fontSize = (int)(40 * s), fontStyle = FontStyle.Bold };
            big.normal.textColor = Color.Lerp(new Color(1f, 0.8f, 0.5f), new Color(1f, 0.35f, 0.25f), Mathf.PingPong(Time.time, 1f) * 0.5f);
            UI.Shadowed(new Rect(0, 60 * s, w, 60 * s), Loc.T("GÜN DOĞANA KADAR DAYAN", "SURVIVE UNTIL DAWN") + $"  {(int)r / 60}:{(int)r % 60:00}", big, 3f);
            next = null;
        }
        else if (mansion != null && quest == null && gm.LetterCount >= Letters.Count)
        {
            float md = Vector3.Distance(mansion.transform.position, player.transform.position);
            text += $"\n{Loc.T("Dedenin konağına git", "Go to grandfather's mansion")} ({Direction(mansion.transform.position)}, {Mathf.RoundToInt(md)} m)";
            next = null;
        }
        if (quest != null) text += "\n" + quest;
        else if (next != null)
            text += $"\n{Loc.T("En yakın", "Nearest")}: {next.DisplayName} ({Direction(next.transform.position)}, {Mathf.RoundToInt(best)} m)\n<size={(int)(18 * s)}>{Loc.T("Gerekli", "Needs")}: {NeedText(next)}</size>";
        UI.Shadowed(new Rect(w - 700 * s, 24 * s, 670 * s, 170 * s), text, UI.LabelRight, 2f);
    }

    /// <summary>Sıradaki görev yazısı. Görev bir onarımsa "next" o onarım olur (gerekenler altta yazar).</summary>
    static string QuestLine(GameManager gm, PlayerController player, float s, ref UpgradeStation next)
    {
        if (MansionFinal.SiegeRemaining >= 0f) return null;
        HouseEvent cur = null;
        foreach (var h in HouseEvent.All)
            if (!h.Solved && h.questOrder > 0 && (cur == null || h.questOrder < cur.questOrder)) cur = h;
        string g = Loc.T("GÖREV", "QUEST");
        if (cur != null)
        {
            var st = cur.RequiredStation;
            if (st != null && !st.Done)
            {
                next = null;
                float d = Vector3.Distance(st.transform.position, player.transform.position);
                return $"<color=#e0b84a>{g}:</color> {Loc.T($"{st.DisplayName} onar", $"Repair: {st.DisplayName}")} » {Loc.T($"{cur.Title} açılır", $"{cur.Title} opens")}\n"
                     + $"({Direction(st.transform.position)}, {Mathf.RoundToInt(d)} m)  <size={(int)(18 * s)}>{Loc.T("Gerekli", "Needs")}: {NeedText(st)}</size>";
            }
            float hd = Vector3.Distance(cur.transform.position, player.transform.position);
            next = null;
            return $"<color=#e0b84a>{g}:</color> {Loc.T($"{cur.Title}: içeri gir ve sırrını çöz", $"{cur.Title}: go inside and solve it")}\n({Direction(cur.transform.position)}, {Mathf.RoundToInt(hd)} m)";
        }
        // Bütün evler bitti: kalan onarımlar (değirmen), sonra konak
        foreach (var st in UpgradeStation.All)
            if (!st.Done)
            {
                next = null;
                float d = Vector3.Distance(st.transform.position, player.transform.position);
                return $"<color=#e0b84a>{g}:</color> {Loc.T($"{st.DisplayName} onar » dedenin konağı açılır", $"Repair: {st.DisplayName} » grandfather's mansion opens")}\n"
                     + $"({Direction(st.transform.position)}, {Mathf.RoundToInt(d)} m)  <size={(int)(18 * s)}>{Loc.T("Gerekli", "Needs")}: {NeedText(st)}</size>";
            }
        return null;
    }

    static string NeedText(UpgradeStation st)
    {
        var parts = new List<string>();
        foreach (var r in st.requiredItems) parts.Add($"{r.count} {ItemDB.Get(r.item).name.ToLower()}");
        foreach (var t in st.requiredTools) parts.Add(ItemDB.Get(t).name.ToLower());
        return string.Join(", ", parts);
    }

    void DrawHotbar(GameManager gm, PlayerController player, float s, float w, float h)
    {
        var owned = gm.OwnedItems();
        if (owned.Count == 0) return;
        float gap = 8 * s;
        float slot = Mathf.Min(74 * s, (w - 40 * s) / owned.Count - gap); // çok eşya varsa kutular küçülür
        float total = owned.Count * slot + (owned.Count - 1) * gap;
        float x = (w - total) / 2f, y = h - slot - 30 * s;
        var big = new GUIStyle(UI.LabelCenter) { fontSize = (int)(24 * s), fontStyle = FontStyle.Bold };
        var small = new GUIStyle(UI.LabelSmall) { alignment = TextAnchor.LowerRight, fontSize = (int)(18 * s) };
        small.normal.textColor = UI.Bone;
        var key = new GUIStyle(UI.LabelSmall) { alignment = TextAnchor.UpperLeft, fontSize = (int)(15 * s) };

        for (int i = 0; i < owned.Count; i++)
        {
            var info = ItemDB.Get(owned[i]);
            var r = new Rect(x + i * (slot + gap), y, slot, slot);
            bool sel = i == player.SelectedSlot;
            UI.Fill(r, sel ? new Color(0.35f, 0.05f, 0.05f, 0.8f) : new Color(0f, 0f, 0f, 0.55f));
            UI.Fill(new Rect(r.x + 8 * s, r.y + 8 * s, r.width - 16 * s, r.height - 16 * s), new Color(info.color.r, info.color.g, info.color.b, 0.25f));
            GUI.Label(r, info.icon, big);
            GUI.Label(new Rect(r.x, r.y, r.width - 6 * s, r.height - 2 * s), "x" + gm.ItemCount(owned[i]), small);
            if (i < 9) GUI.Label(new Rect(r.x + 5 * s, r.y + 2 * s, 20 * s, 20 * s), (i + 1).ToString(), key);
        }
        var selInfo = ItemDB.Get(owned[Mathf.Clamp(player.SelectedSlot, 0, owned.Count - 1)]);
        UI.Shadowed(new Rect(0, y - 40 * s, w, 34 * s), selInfo.name + (selInfo.usable ? Loc.T("   [Q] kullan", "   [Q] use") : ""), UI.LabelCenter, 2f);
    }
}
