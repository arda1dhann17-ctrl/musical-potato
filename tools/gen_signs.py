"""Tabela ve kayıp ilanı dokuları (prosedürel).

Kullanım: python3 tools/gen_signs.py Assets/_Proje/Textures/Tabelalar
Yazılar burada; değiştirip yeniden çalıştırabilirsin.
"""
import os, sys, math
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont, ImageOps

OUT = sys.argv[1] if len(sys.argv) > 1 else "Assets/_Proje/Textures/Tabelalar"
os.makedirs(OUT, exist_ok=True)
FONTS = "/usr/share/fonts/truetype"
SERIF_B = f"{FONTS}/dejavu/DejaVuSerif-Bold.ttf"
SERIF = f"{FONTS}/dejavu/DejaVuSerif.ttf"
SANS_B = f"{FONTS}/dejavu/DejaVuSans-Bold.ttf"
SANS = f"{FONTS}/dejavu/DejaVuSans.ttf"
HAND = f"{FONTS}/liberation/LiberationSerif-Italic.ttf"
rng = np.random.default_rng(7)


def font(path, size):
    return ImageFont.truetype(path, size)


def fit_font(path, text, max_w, max_h, start=400):
    """Yazıyı verilen kutuya sığdıran en büyük yazı boyutu."""
    size = start
    while size > 6:
        f = font(path, size)
        x0, y0, x1, y1 = f.getbbox(text)
        if x1 - x0 <= max_w and y1 - y0 <= max_h:
            return f
        size -= 2
    return font(path, 6)


def noise(w, h, scale, seed):
    r = np.random.default_rng(seed)
    small = r.random((max(2, h // scale), max(2, w // scale)))
    return np.asarray(Image.fromarray((small * 255).astype(np.uint8)).resize((w, h), Image.BICUBIC), dtype=np.float32) / 255.0


def wood(w, h, base=(78, 56, 38), seed=1, planks=1):
    """Damarlı, yıpranmış tahta."""
    y = np.linspace(0, 1, h)[:, None]
    x = np.linspace(0, 1, w)[None, :]
    n1 = noise(w, h, 40, seed)
    n2 = noise(w, h, 6, seed + 1)
    grain = np.sin((y * 38 + n1 * 5.0 + x * 0.6) * math.pi) * 0.5 + 0.5
    val = 0.72 + grain * 0.22 + (n2 - 0.5) * 0.18
    val *= 0.85 + noise(w, h, 120, seed + 2) * 0.25
    img = np.stack([val * base[0], val * base[1], val * base[2]], axis=-1)
    if planks > 1:
        for i in range(1, planks):
            yy = int(h * i / planks)
            img[max(0, yy - 2):yy + 2] *= 0.35
    # Kenarlar koyu
    edge = np.minimum(np.minimum(x, 1 - x) * w, np.minimum(y, 1 - y) * h)
    img *= np.clip(edge / 10.0, 0.45, 1.0)[..., None]
    return Image.fromarray(np.clip(img, 0, 255).astype(np.uint8), "RGB")


def paint_text(img, text, box, fnt, color, wear=0.35, seed=3, shadow=True):
    """Tahtaya boyanmış, yer yer dökülmüş yazı."""
    w, h = img.size
    layer = Image.new("L", (w, h), 0)
    d = ImageDraw.Draw(layer)
    x0, y0, x1, y1 = box
    tb = fnt.getbbox(text)
    tx = x0 + (x1 - x0 - (tb[2] - tb[0])) / 2 - tb[0]
    ty = y0 + (y1 - y0 - (tb[3] - tb[1])) / 2 - tb[1]
    d.text((tx, ty), text, font=fnt, fill=255)
    mask = np.asarray(layer, dtype=np.float32) / 255.0
    chips = noise(w, h, 5, seed) * 0.6 + noise(w, h, 22, seed + 9) * 0.4
    mask *= np.clip((chips - wear * 0.6) * 3.0 + 0.55, 0, 1)
    arr = np.asarray(img, dtype=np.float32)
    if shadow:
        sh = np.asarray(layer.filter(ImageFilter.GaussianBlur(3)), dtype=np.float32) / 255.0
        sh = np.roll(np.roll(sh, 3, 0), 3, 1)
        arr *= (1 - sh * 0.45)[..., None]
    col = np.array(color, dtype=np.float32)
    arr = arr * (1 - mask[..., None]) + col * mask[..., None]
    return Image.fromarray(np.clip(arr, 0, 255).astype(np.uint8), "RGB")


def nails(img, pts, r=6):
    d = ImageDraw.Draw(img)
    for (x, y) in pts:
        d.ellipse([x - r, y - r, x + r, y + r], fill=(38, 34, 32))
        d.ellipse([x - r + 2, y - r + 2, x + r - 3, y + r - 3], fill=(70, 64, 58))
    return img


def save(img, name):
    img.save(os.path.join(OUT, name + ".png"), optimize=True)  # küçük dosya için
    print("yazıldı:", name)


CREAM = (214, 198, 160)
RED = (122, 26, 20)

TEXT = {
    "": dict(shop="DÜKKÂN", shop_sub="Erzak · Hırdavat · Gaz yağı", pop="NÜFUS: ", arrows=["ŞAPEL", "DEĞİRMEN", "ORMAN"],
             board="KAYIPLAR", missing="KAYIP", age="{} yaşında", seen="Son görüldüğü yer: {}",
             footer="Gören, Hüsnü'nün dükkânına haber versin.", dont="BENİ ARAMAYIN",
             notice="DUYURU", notice_lines=["Akşam ezanından sonra", "kimse sokağa çıkmasın.", "Kapılarınızı iki kez kilitleyin.", "Işıkları söndürmeyin!"],
             sign="— Muhtar",
             people=[("AYŞE DEMİR", "9", "Kuyu başı", "Üstünde kırmızı yün hırka vardı."),
                     ("MEHMET KAYA", "34", "Değirmen yolu", "Fenerini alıp ormana girdi."),
                     ("ELİF YILMAZ", "16", "Şapel arkası", "Gece yarısı çanı çaldığını söyledi.")]),
    "_en": dict(shop="SHOP", shop_sub="Supplies · Hardware · Lamp oil", pop="POPULATION: ", arrows=["CHAPEL", "MILL", "FOREST"],
                board="MISSING", missing="MISSING", age="Age {}", seen="Last seen: {}",
                footer="If seen, tell Hüsnü at the shop.", dont="DON'T LOOK FOR ME",
                notice="NOTICE", notice_lines=["After the evening call to prayer,", "nobody goes outside.", "Lock your doors twice.", "Never put out the lights!"],
                sign="— Headman",
                people=[("AYŞE DEMİR", "9", "by the well", "She wore a red wool cardigan."),
                        ("MEHMET KAYA", "34", "the mill road", "He took his lantern into the forest."),
                        ("ELİF YILMAZ", "16", "behind the chapel", "She said the bell rang at midnight.")]),
}
SLUGS = ["sapel", "degirmen", "orman"]


def build_signs(sfx, t):
    # ---------- DÜKKÂN tabelası (2.6 x 0.6 m) ----------
    W, H = 1040, 240
    img = wood(W, H, (70, 48, 32), seed=11)
    img = paint_text(img, t["shop"], (60, 14, W - 60, 168), fit_font(SERIF_B, t["shop"], W - 160, 140), CREAM, 0.3, 21)
    img = paint_text(img, t["shop_sub"], (60, 168, W - 60, 226), fit_font(SERIF, t["shop_sub"], W - 300, 42), (190, 170, 130), 0.35, 22, False)
    save(nails(img, [(22, 22), (W - 22, 22), (22, H - 22), (W - 22, H - 22)]), "dukkan" + sfx)

    # ---------- Köy girişi KARAÇAM (3.2 x 0.7 m) ----------
    W, H = 1024, 224
    img = wood(W, H, (58, 42, 30), seed=31, planks=2)
    img = paint_text(img, "KARAÇAM", (40, 8, W - 40, 150), fit_font(SERIF_B, "KARAÇAM", W - 140, 128), CREAM, 0.4, 41)
    full = t["pop"] + "142"
    f = fit_font(SANS_B, full, 360, 40)
    pre_w = f.getlength(t["pop"])
    num_w = f.getlength("142")
    total = f.getlength(full) + 70
    sx = (W - total) / 2
    img = paint_text(img, full, (sx, 156, sx + f.getlength(full), 214), f, (185, 170, 135), 0.45, 42, False)
    d = ImageDraw.Draw(img)
    nx = sx + pre_w
    d.line([(nx - 4, 196), (nx + num_w + 4, 176)], fill=RED, width=7)
    d.line([(nx - 4, 178), (nx + num_w + 4, 196)], fill=RED, width=6)
    d.text((nx + num_w + 18, 150), "0", font=font(HAND, 60), fill=RED)
    save(nails(img, [(20, 20), (W - 20, 20), (20, H - 20), (W - 20, H - 20)]), "karacam" + sfx)

    # ---------- Yön okları (1.3 x 0.3 m) ----------
    W, H = 624, 144
    for i, name in enumerate(t["arrows"]):
        for side in ("sag", "sol"):
            img = wood(W, H, (84, 62, 42), seed=50 + i)
            d = ImageDraw.Draw(img)
            tip = W - 18 if side == "sag" else 18
            back = tip - 70 if side == "sag" else tip + 70
            d.polygon([(tip, H / 2), (back, 22), (back, H - 22)], fill=(40, 28, 20))
            txt_box = (24, 10, W - 110, H - 10) if side == "sag" else (110, 10, W - 24, H - 10)
            img = paint_text(img, name, txt_box, fit_font(SERIF_B, name, txt_box[2] - txt_box[0] - 20, 92), CREAM, 0.35, 60 + i)
            save(img, f"ok_{SLUGS[i]}_{side}{sfx}")

    # ---------- İlan tahtası başlığı (1.6 x 0.22 m) ----------
    W, H = 800, 110
    img = wood(W, H, (50, 36, 26), seed=70)
    img = paint_text(img, t["board"], (10, 6, W - 10, H - 6), fit_font(SERIF_B, t["board"], W - 200, 80), (170, 40, 30), 0.3, 71)
    save(img, "ilan_baslik" + sfx)


# ---------- Eski fotoğraf portreleri ----------
def portrait(w, h, kind, seed):
    r = np.random.default_rng(seed)
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    bg = 150 + 50 * (yy / h) + (noise(w, h, 30, seed) - 0.5) * 40
    img = Image.fromarray(np.clip(bg, 0, 255).astype(np.uint8), "L").convert("RGB")
    d = ImageDraw.Draw(img)
    cx = w / 2 + r.uniform(-8, 8)
    head_w = w * (0.36 if kind == "cocuk" else 0.4)
    head_h = head_w * 1.28
    hy = h * 0.40
    cloth = int(r.uniform(30, 70))
    # Omuzlar ve boyun
    d.ellipse([cx - w * 0.55, h * 0.72, cx + w * 0.55, h * 1.45], fill=(cloth, cloth, cloth))
    d.rectangle([cx - head_w * 0.22, hy + head_h * 0.3, cx + head_w * 0.22, h * 0.8], fill=(118, 118, 118))
    # Saç (arka)
    hair = int(r.uniform(22, 55))
    if kind in ("kiz", "cocuk"):
        d.ellipse([cx - head_w * 0.68, hy - head_h * 0.6, cx + head_w * 0.68, hy + head_h * 0.95], fill=(hair,) * 3)
        if kind == "cocuk":
            for s in (-1, 1):
                d.ellipse([cx + s * head_w * 0.62 - 18, hy + head_h * 0.35, cx + s * head_w * 0.62 + 18, hy + head_h * 0.95], fill=(hair,) * 3)
    # Yüz: radyal gölgeli
    for i in range(24):
        k = i / 23
        g = int(95 + k * 75)
        rx, ry = head_w / 2 * (1 - k * 0.55), head_h / 2 * (1 - k * 0.55)
        d.ellipse([cx - rx - k * 6, hy - ry - k * 10, cx + rx - k * 6, hy + ry - k * 10], fill=(g, g, g))
    # Saç (ön)
    if kind == "adam":
        d.chord([cx - head_w * 0.54, hy - head_h * 0.62, cx + head_w * 0.54, hy + head_h * 0.1], 180, 360, fill=(hair,) * 3)
        d.rectangle([cx - head_w * 0.3, hy + head_h * 0.28, cx + head_w * 0.3, hy + head_h * 0.34], fill=(70, 70, 70))  # bıyık
    else:
        d.chord([cx - head_w * 0.6, hy - head_h * 0.66, cx + head_w * 0.6, hy + head_h * 0.02], 180, 360, fill=(hair,) * 3)
        d.pieslice([cx - head_w * 0.6, hy - head_h * 0.5, cx + head_w * 0.1, hy + head_h * 0.1], 180, 280, fill=(hair,) * 3)
    # Gözler, kaşlar, burun, ağız
    ey = hy - head_h * 0.05
    for s in (-1, 1):
        ex = cx + s * head_w * 0.2
        d.line([ex - 14, ey - 16 - s, ex + 14, ey - 18 + s], fill=(45, 45, 45), width=4)
        d.ellipse([ex - 11, ey - 6, ex + 11, ey + 6], fill=(205, 205, 205))
        d.ellipse([ex - 5, ey - 5, ex + 5, ey + 5], fill=(25, 25, 25))
    d.line([cx, ey + 6, cx - 6, ey + head_h * 0.2], fill=(110, 110, 110), width=3)
    d.line([cx - 16, hy + head_h * 0.25, cx + 6, hy + head_h * 0.27], fill=(60, 60, 60), width=3)
    img = img.filter(ImageFilter.GaussianBlur(2.2))
    arr = np.asarray(img, dtype=np.float32)[..., 0]
    arr += (r.random((h, w)) - 0.5) * 34
    vig = 1 - (((xx - w / 2) / (w * 0.7)) ** 2 + ((yy - h / 2) / (h * 0.7)) ** 2) * 0.9
    arr *= np.clip(vig, 0.25, 1)
    # Çizikler
    for _ in range(r.integers(3, 8)):
        x = r.uniform(0, w)
        arr[:, int(x):int(x) + 1] += r.uniform(30, 70)
    arr = np.clip(arr, 0, 255) / 255.0
    sep = np.stack([arr * 236, arr * 214, arr * 172], axis=-1)
    return Image.fromarray(np.clip(sep, 0, 255).astype(np.uint8), "RGB")


def paper(w, h, seed, tint=(206, 196, 168)):
    n = noise(w, h, 18, seed) * 0.6 + noise(w, h, 3, seed + 1) * 0.4
    yy, xx = np.mgrid[0:h, 0:w].astype(np.float32)
    stain = noise(w, h, 90, seed + 2)
    val = 0.86 + (n - 0.5) * 0.12 - np.clip(stain - 0.6, 0, 1) * 0.6
    edge = np.minimum(np.minimum(xx, w - xx), np.minimum(yy, h - yy))
    val *= np.clip(edge / 18, 0.7, 1)
    arr = np.stack([val * tint[0], val * tint[1], val * tint[2]], axis=-1)
    return Image.fromarray(np.clip(arr, 0, 255).astype(np.uint8), "RGB")


def centered(d, y, text, fnt, fill, w):
    bb = d.textbbox((0, 0), text, font=fnt)
    d.text(((w - (bb[2] - bb[0])) / 2 - bb[0], y), text, font=fnt, fill=fill)


INK = (36, 30, 26)


def build_posters(sfx, t):
    rng = np.random.default_rng(7)
    files = ["ilan_ayse", "ilan_mehmet", "ilan_elif"]
    kinds = ["cocuk", "adam", "kiz"]
    posters = [(files[i], n, t["age"].format(a), t["seen"].format(wh), note, kinds[i], False) for i, (n, a, wh, note) in enumerate(t["people"])]
    posters.append(("ilan_bilinmeyen", "????", "", "", "", "adam", True))
    W, H = 384, 512
    for i, (fname, name, age, where, note, kind, cursed) in enumerate(posters):
        img = paper(W, H, 100 + i)
        d = ImageDraw.Draw(img)
        centered(d, 30, t["missing"], fit_font(SERIF_B, t["missing"], W - 60, 60, 54), RED, W)
        px0, py0, pw, ph = 72, 98, 240, 240
        d.rectangle([px0 - 8, py0 - 8, px0 + pw + 8, py0 + ph + 8], fill=(232, 226, 210))
        photo = portrait(pw, ph, kind, 200 + i)
        img.paste(photo, (px0, py0))
        d = ImageDraw.Draw(img)
        if cursed:
            for k in range(26):
                x = px0 + 70 + rng.uniform(-30, 120)
                y = py0 + 40 + rng.uniform(-10, 90)
                d.line([x, y, x + rng.uniform(-60, 60), y + rng.uniform(20, 80)], fill=(20 + int(rng.uniform(0, 30)), 14, 12), width=int(rng.uniform(3, 7)))
            centered(d, py0 + ph + 22, name, font(SERIF_B, 40), INK, W)
            hf = fit_font(HAND, t["dont"], W - 50, 60, 44)
            layer = Image.new("RGBA", (W, H), (0, 0, 0, 0))
            ld = ImageDraw.Draw(layer)
            hb = ld.textbbox((0, 0), t["dont"], font=hf)
            ld.text(((W - (hb[2] - hb[0])) / 2, py0 + ph + 78), t["dont"], font=hf, fill=(130, 14, 10, 235))
            layer = layer.rotate(-6, resample=Image.BICUBIC, center=(W / 2, H * 0.8))
            img = Image.alpha_composite(img.convert("RGBA"), layer).convert("RGB")
        else:
            centered(d, py0 + ph + 16, name, font(SERIF_B, 34), INK, W)
            centered(d, py0 + ph + 56, age, font(SERIF, 24), INK, W)
            centered(d, py0 + ph + 92, where, fit_font(SANS, where, W - 30, 24, 17), INK, W)
            centered(d, py0 + ph + 116, note, fit_font(HAND, note, W - 30, 28, 21), INK, W)
            centered(d, H - 36, t["footer"], font(SANS, 14), (70, 60, 52), W)
        d = ImageDraw.Draw(img)
        d.ellipse([W / 2 - 9, 4, W / 2 + 9, 22], fill=(150, 20, 20))
        d.ellipse([W / 2 - 4, 8, W / 2 + 1, 13], fill=(230, 120, 110))
        save(img, fname + sfx)

    # ---------- Muhtar duyurusu (0.34 x 0.26 m) ----------
    W, H = 420, 320
    img = paper(W, H, 140, (214, 206, 182))
    d = ImageDraw.Draw(img)
    centered(d, 16, t["notice"], font(SERIF_B, 40), INK, W)
    for k, ln in enumerate(t["notice_lines"]):
        centered(d, 80 + k * 44, ln, fit_font(HAND, ln, W - 30, 40, 30), INK, W)
    d.text((W - 170, H - 46), t["sign"], font=font(HAND, 26), fill=INK)
    d.ellipse([W / 2 - 8, 4, W / 2 + 8, 20], fill=(40, 60, 130))
    save(img, "ilan_duyuru" + sfx)


for sfx, t in TEXT.items():
    build_signs(sfx, t)
    build_posters(sfx, t)
