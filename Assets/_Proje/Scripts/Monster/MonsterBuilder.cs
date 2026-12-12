using System.Collections.Generic;
using UnityEngine;

/// <summary>Canavarın görünüşünü basit şekillerden kurar.</summary>
public static class MonsterBuilder
{
    public class Mats
    {
        public Material skin, bone, teeth, mouth, eye, cloth, socket;
    }

    public static Monster Build(Vector3 position, Mats m)
    {
        var root = new GameObject("Canavar");
        root.transform.position = position;
        root.transform.localScale = Vector3.one * 1.1f;
        var rig = root.AddComponent<MonsterRig>();
        var monster = root.AddComponent<Monster>();
        monster.rig = rig;

        var body = Shapes.Group(root.transform, "Gövde Kökü", Vector3.zero);
        rig.body = body;

        // ---------- Bacaklar ----------
        for (int side = -1; side <= 1; side += 2)
        {
            var thigh = Shapes.Group(body, side < 0 ? "Uyluk L" : "Uyluk R", new Vector3(side * 0.17f, 1.15f, 0f));
            Shapes.Capsule(thigh, new Vector3(0, -0.3f, 0), new Vector3(0.17f, 0.34f, 0.17f), m.skin);
            Shapes.Ball(thigh, new Vector3(0, -0.6f, 0.02f), Vector3.one * 0.13f, m.bone); // diz kemiği
            var shin = Shapes.Group(thigh, "Baldır", new Vector3(0, -0.6f, 0));
            Shapes.Capsule(shin, new Vector3(0, -0.28f, 0), new Vector3(0.12f, 0.32f, 0.12f), m.skin);
            Shapes.Box(shin, new Vector3(0, -0.04f - 0.28f, 0.05f), new Vector3(0.03f, 0.4f, 0.03f), m.bone); // kaval kemiği çıkıntısı
            // Ayak: uzun, pençeli
            Shapes.Box(shin, new Vector3(0, -0.56f, 0.1f), new Vector3(0.12f, 0.06f, 0.32f), m.skin);
            for (int t = -1; t <= 1; t++)
                Shapes.Box(shin, new Vector3(t * 0.04f, -0.57f, 0.3f), new Vector3(0.02f, 0.03f, 0.1f), m.bone, new Vector3(15f, t * 10f, 0));
            if (side < 0) { rig.thighL = thigh; rig.shinL = shin; } else { rig.thighR = thigh; rig.shinR = shin; }
        }

        // ---------- Gövde ----------
        var torso = Shapes.Group(body, "Gövde", new Vector3(0f, 1.15f, 0f));
        rig.torso = torso;
        Shapes.Capsule(torso, new Vector3(0, 0.45f, 0), new Vector3(0.42f, 0.5f, 0.28f), m.skin);
        Shapes.Ball(torso, new Vector3(0, 0.05f, 0), new Vector3(0.36f, 0.25f, 0.26f), m.skin); // kalça
        // Çıkık kaburgalar
        for (int i = 0; i < 6; i++)
        {
            float y = 0.32f + i * 0.085f;
            float w = 0.36f + Mathf.Sin(i / 5f * Mathf.PI) * 0.06f;
            Shapes.Box(torso, new Vector3(0, y, 0.12f), new Vector3(w, 0.025f, 0.05f), m.bone, new Vector3(0, 0, 0));
            Shapes.Box(torso, new Vector3(-w * 0.45f, y - 0.02f, 0.06f), new Vector3(0.025f, 0.025f, 0.14f), m.bone, new Vector3(0, 30, 0));
            Shapes.Box(torso, new Vector3(w * 0.45f, y - 0.02f, 0.06f), new Vector3(0.025f, 0.025f, 0.14f), m.bone, new Vector3(0, -30, 0));
        }
        Shapes.Box(torso, new Vector3(0, 0.5f, 0.14f), new Vector3(0.04f, 0.5f, 0.03f), m.bone); // göğüs kemiği
        // Omurga çıkıntıları
        for (int i = 0; i < 9; i++)
            Shapes.Ball(torso, new Vector3(0, 0.12f + i * 0.1f, -0.14f - Mathf.Sin(i / 8f * Mathf.PI) * 0.04f), new Vector3(0.07f, 0.06f, 0.07f), m.bone);
        // Kürek kemikleri
        Shapes.Box(torso, new Vector3(-0.13f, 0.78f, -0.12f), new Vector3(0.14f, 0.18f, 0.03f), m.bone, new Vector3(10, 20, 10));
        Shapes.Box(torso, new Vector3(0.13f, 0.78f, -0.12f), new Vector3(0.14f, 0.18f, 0.03f), m.bone, new Vector3(10, -20, -10));

        // Yırtık paçavralar
        var clothList = new List<Transform>();
        for (int i = 0; i < 7; i++)
        {
            float a = (i / 6f - 0.5f) * 2.6f;
            var pivot = Shapes.Group(torso, "Paçavra", new Vector3(Mathf.Sin(a) * 0.22f, 0.85f, Mathf.Cos(a) * -0.05f - 0.06f));
            float len = Random.Range(0.6f, 1.1f);
            Shapes.Box(pivot, new Vector3(0, -len * 0.5f, 0), new Vector3(Random.Range(0.08f, 0.16f), len, 0.01f), m.cloth, new Vector3(0, a * 30f, Random.Range(-6f, 6f)));
            clothList.Add(pivot);
        }
        rig.cloth = clothList.ToArray();

        // ---------- Kollar ----------
        for (int side = -1; side <= 1; side += 2)
        {
            var upper = Shapes.Group(torso, side < 0 ? "Kol L" : "Kol R", new Vector3(side * 0.27f, 0.85f, 0f));
            Shapes.Ball(upper, Vector3.zero, Vector3.one * 0.15f, m.bone); // omuz
            Shapes.Capsule(upper, new Vector3(0, -0.38f, 0), new Vector3(0.1f, 0.42f, 0.1f), m.skin);
            Shapes.Ball(upper, new Vector3(0, -0.76f, 0), Vector3.one * 0.1f, m.bone); // dirsek
            var fore = Shapes.Group(upper, "Önkol", new Vector3(0, -0.76f, 0));
            Shapes.Capsule(fore, new Vector3(0, -0.4f, 0), new Vector3(0.08f, 0.44f, 0.08f), m.skin);
            Shapes.Box(fore, new Vector3(0, -0.4f, -0.04f), new Vector3(0.02f, 0.7f, 0.02f), m.bone);
            // El ve uzun parmaklar
            var hand = Shapes.Group(fore, "El", new Vector3(0, -0.83f, 0));
            Shapes.Box(hand, new Vector3(0, -0.05f, 0), new Vector3(0.12f, 0.12f, 0.05f), m.skin);
            var fingers = new Transform[4];
            for (int f = 0; f < 4; f++)
            {
                var fp = Shapes.Group(hand, "Parmak", new Vector3((f - 1.5f) * 0.035f, -0.1f, 0));
                Shapes.Capsule(fp, new Vector3(0, -0.15f, 0), new Vector3(0.025f, 0.15f, 0.025f), m.skin);
                Shapes.Box(fp, new Vector3(0, -0.33f, 0.01f), new Vector3(0.015f, 0.08f, 0.02f), m.teeth, new Vector3(-20, 0, 0)); // pençe
                fingers[f] = fp;
            }
            if (side < 0) { rig.upperArmL = upper; rig.foreArmL = fore; rig.fingersL = fingers; }
            else { rig.upperArmR = upper; rig.foreArmR = fore; rig.fingersR = fingers; }
        }

        // ---------- Boyun ve kafa ----------
        var neck = Shapes.Group(torso, "Boyun", new Vector3(0f, 0.95f, 0.04f));
        rig.neck = neck;
        neck.localRotation = Quaternion.Euler(-30f, 0f, 0f); // eğik gövdeye rağmen ileri bakar
        Shapes.Cyl(neck, new Vector3(0, 0.15f, 0), 0.1f, 0.32f, m.skin);
        for (int i = 0; i < 3; i++) Shapes.Ball(neck, new Vector3(0, 0.05f + i * 0.1f, -0.05f), Vector3.one * 0.06f, m.bone);

        var head = Shapes.Group(neck, "Kafa", new Vector3(0f, 0.32f, 0f));
        rig.head = head;
        Shapes.Ball(head, new Vector3(0, 0.14f, 0.02f), new Vector3(0.3f, 0.4f, 0.34f), m.bone);          // kafatası
        Shapes.Ball(head, new Vector3(0, 0.26f, -0.04f), new Vector3(0.28f, 0.26f, 0.3f), m.bone);
        Shapes.Box(head, new Vector3(0, 0.22f, 0.15f), new Vector3(0.26f, 0.04f, 0.06f), m.bone, new Vector3(-10, 0, 0)); // kaş çıkıntısı
        // Çökük göz çukurları ve sönük kırmızı gözler
        for (int side = -1; side <= 1; side += 2)
        {
            Shapes.Ball(head, new Vector3(side * 0.07f, 0.17f, 0.15f), new Vector3(0.09f, 0.08f, 0.06f), m.socket);
            Shapes.Ball(head, new Vector3(side * 0.07f, 0.17f, 0.175f), Vector3.one * 0.018f, m.eye);
            Shapes.Box(head, new Vector3(side * 0.12f, 0.08f, 0.13f), new Vector3(0.02f, 0.12f, 0.02f), m.socket, new Vector3(0, 0, side * 15f)); // kara gözyaşı izi
        }
        // Burun delikleri
        Shapes.Ball(head, new Vector3(-0.02f, 0.09f, 0.18f), new Vector3(0.025f, 0.04f, 0.02f), m.socket);
        Shapes.Ball(head, new Vector3(0.02f, 0.09f, 0.18f), new Vector3(0.025f, 0.04f, 0.02f), m.socket);
        // Üst dişler (çarpık sıra)
        Shapes.Box(head, new Vector3(0, 0.03f, 0.13f), new Vector3(0.2f, 0.03f, 0.1f), m.mouth);
        for (int i = 0; i < 9; i++)
        {
            float x = (i - 4) * 0.022f;
            float len = 0.035f + (i % 3 == 0 ? 0.03f : 0f);
            Shapes.Box(head, new Vector3(x, 0.015f - len * 0.5f, 0.17f - Mathf.Abs(i - 4) * 0.008f), new Vector3(0.012f, len, 0.012f), m.teeth, new Vector3(0, 0, Random.Range(-12f, 12f)));
        }
        // Çene
        var jaw = Shapes.Group(head, "Çene", new Vector3(0f, 0.03f, 0f));
        rig.jaw = jaw;
        Shapes.Box(jaw, new Vector3(0, -0.06f, 0.08f), new Vector3(0.2f, 0.05f, 0.2f), m.bone);
        Shapes.Box(jaw, new Vector3(0, -0.03f, 0.08f), new Vector3(0.17f, 0.03f, 0.17f), m.mouth);
        for (int i = 0; i < 8; i++)
        {
            float x = (i - 3.5f) * 0.022f;
            float len = 0.03f + (i % 3 == 1 ? 0.03f : 0f);
            Shapes.Box(jaw, new Vector3(x, -0.03f + len * 0.5f, 0.165f - Mathf.Abs(i - 3.5f) * 0.008f), new Vector3(0.012f, len, 0.012f), m.teeth, new Vector3(0, 0, Random.Range(-12f, 12f)));
        }

        return monster;
    }
}
