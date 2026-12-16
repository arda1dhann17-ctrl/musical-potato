using UnityEngine;

/// <summary>Dükkân penceresi: eşya satın alma ve yiyecek satma.</summary>
public class ShopUI : MonoBehaviour
{
    [Tooltip("1 yiyecek kaç akçeye satılır.")]
    public int foodSellPrice = 2;

    Vector2 scroll;
    string lastMessage;
    float messageUntil;

    static readonly string[] Greetings =
    {
        "\"Gece uzun evlat... Ne lazımsa al.\"",
        "\"Işığını eksik etme. Onlar karanlığı sever.\"",
        "\"Koşma. Koşanı duyarlar.\"",
        "\"Deden de bu tezgâhtan alışveriş ederdi.\"",
    };
    static readonly string[] GreetingsEn =
    {
        "\"The night is long, child... Take whatever you need.\"",
        "\"Never run out of light. They love the dark.\"",
        "\"Don't run. They hear those who run.\"",
        "\"Your grandfather used to shop at this very counter.\"",
    };
    int greeting;

    void OnGUI()
    {
        if (GameFlow.State != FlowState.Shop) { greeting = -1; return; }
        if (greeting < 0) greeting = Random.Range(0, Greetings.Length);
        UI.Init();
        var gm = GameManager.Instance;
        float s = UI.S, w = Screen.width, h = Screen.height;

        UI.Fill(new Rect(0, 0, w, h), new Color(0f, 0f, 0f, 0.6f));
        var area = UI.Centered(Mathf.Min(1300 * s, w - 40), Mathf.Min(900 * s, h - 40));
        UI.Panel(area);
        float x = area.x + 40 * s, y = area.y + 26 * s, cw = area.width - 80 * s;

        string keeper = GameFlow.Instance.CurrentShop != null ? GameFlow.Instance.CurrentShop.shopkeeperName : "Hüsnü";
        GUI.Label(new Rect(x, y, cw, 60 * s), Loc.T(keeper.ToUpper() + "'NÜN DÜKKÂNI", "OLD HÜSNÜ'S SHOP"), UI.Header);
        GUI.Label(new Rect(x, y + 58 * s, cw, 36 * s), (Loc.En ? GreetingsEn : Greetings)[greeting], UI.Subtitle);
        GUI.Label(new Rect(x, y + 8 * s, cw, 50 * s), $"<color=#e0b84a>{Loc.T("Akçe", "Coins")}: <b>{gm.Coins}</b></color>", UI.LabelRight);
        y += 110 * s;

        float listH = area.yMax - y - 110 * s;
        float rowH = 92 * s;
        var items = ItemDB.ShopOrder;
        scroll = GUI.BeginScrollView(new Rect(x, y, cw, listH), scroll, new Rect(0, 0, cw - 24 * s, items.Length * rowH));
        var nameStyle = new GUIStyle(UI.Label) { fontStyle = FontStyle.Bold };
        var iconStyle = new GUIStyle(UI.LabelCenter) { fontSize = (int)(24 * s), fontStyle = FontStyle.Bold };
        for (int i = 0; i < items.Length; i++)
        {
            var info = ItemDB.Get(items[i]);
            var row = new Rect(0, i * rowH, cw - 24 * s, rowH - 8 * s);
            UI.Fill(row, new Color(1f, 1f, 1f, i % 2 == 0 ? 0.04f : 0.02f));

            var icon = new Rect(row.x + 10 * s, row.y + 8 * s, row.height - 16 * s, row.height - 16 * s);
            UI.Fill(icon, new Color(info.color.r, info.color.g, info.color.b, 0.3f));
            GUI.Label(icon, info.icon, iconStyle);

            float tx = icon.xMax + 18 * s;
            string owned = info.permanent ? (gm.StrongFlashlight ? "  <color=#8fbf6a>" + Loc.T("(sende var)", "(owned)") + "</color>" : "")
                                          : gm.HasItem(items[i]) ? $"  <color=#8f8a80>({Loc.T("sende", "owned")}: {gm.ItemCount(items[i])})</color>" : "";
            string pack = info.packSize > 1 ? $" x{info.packSize}" : "";
            GUI.Label(new Rect(tx, row.y + 4 * s, row.width * 0.55f, 40 * s), info.name + pack + owned, nameStyle);
            GUI.Label(new Rect(tx, row.y + 40 * s, row.width * 0.62f, 44 * s), info.description, UI.LabelSmall);

            GUI.Label(new Rect(row.xMax - 410 * s, row.y + 22 * s, 170 * s, 40 * s), $"<color=#e0b84a>{info.price} {Loc.T("akçe", "coins")}</color>", UI.LabelRight);
            bool can = gm.CanBuy(items[i]);
            bool lockedByHouses = gm.SolvedHouses < info.housesRequired;
            string label = lockedByHouses ? Loc.T($"{info.housesRequired} EV GEREK", $"NEED {info.housesRequired} HOUSES")
                         : !can && info.tool && gm.HasItem(items[i]) ? Loc.T("VAR", "OWNED") : !can && info.permanent && gm.StrongFlashlight ? Loc.T("VAR", "OWNED") : Loc.T("SATIN AL", "BUY");
            // Kilitli yazısı uzun; düğmeye sığsın diye küçük yazıyla göster.
            var btnStyle = lockedByHouses ? new GUIStyle(UI.ButtonSmall) { fontSize = (int)(19 * s), wordWrap = true } : UI.ButtonSmall;
            if (UI.Btn(new Rect(row.xMax - 220 * s, row.y + 16 * s, 200 * s, 54 * s), label, btnStyle, can))
            {
                gm.Buy(items[i]);
                AudioManager.Play2D("para", 0.7f, 0.9f);
                Say(Loc.T($"{info.name} aldın.", $"You bought {info.name}."));
            }
        }
        GUI.EndScrollView();

        float by = area.yMax - 86 * s;
        if (UI.Btn(new Rect(x, by, 360 * s, 58 * s), Loc.T($"1 YİYECEK SAT (+{foodSellPrice})", $"SELL 1 FOOD (+{foodSellPrice})"), UI.ButtonSmall, gm.HasItem(ItemType.Yiyecek)))
        {
            gm.RemoveItem(ItemType.Yiyecek, 1);
            gm.AddCoins(foodSellPrice);
            AudioManager.Play2D("para", 0.6f, 1.1f);
            Say(Loc.T("Hüsnü yiyeceği tarttı ve akçeyi uzattı.", "Hüsnü weighed the food and handed over the coins."));
        }
        if (UI.Btn(new Rect(area.xMax - 40 * s - 240 * s, by, 240 * s, 58 * s), Loc.T("KAPAT (Esc)", "CLOSE (Esc)"), UI.ButtonSmall))
            GameFlow.Instance.CloseShop();

        if (Time.unscaledTime < messageUntil)
            GUI.Label(new Rect(x + 380 * s, by, cw - 640 * s, 58 * s), lastMessage, new GUIStyle(UI.LabelSmall) { alignment = TextAnchor.MiddleCenter });
    }

    void Say(string text)
    {
        lastMessage = text;
        messageUntil = Time.unscaledTime + 2.5f;
    }
}
