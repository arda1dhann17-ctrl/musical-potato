"""Karaçam jumpscare yüzü v2: "Kabuk Yüz".

Fikir: canavar karaçam ormanının kendisinden çıkmış gibi. Yüzü çatlak kara çam
kabuğuyla kaplı, göz çukurlarında hayvan gözü gibi feneri yansıtan iki parlak
nokta var, çenesi yerinden çıkmış gibi yana kaymış, kan yerine reçine akıyor.
Işık, oyuncunun elindeki fenerden, aşağıdan geliyor.

Kullanım: python3 gen_face_kabuk.py <yuz.png> <goz.png> [tohum]
  yuz.png : tam yüz (fenerle aydınlanmış)
  goz.png : aynı yüz ama sadece karanlıkta parlayan gözler (ilk an)
"""
import sys, math
import numpy as np
from PIL import Image, ImageFilter

out_face, out_eyes = sys.argv[1], sys.argv[2]
seed = int(sys.argv[3]) if len(sys.argv) > 3 else 7
W = H = 768
rng = np.random.default_rng(seed)

# Koordinatlar: x sağa, y aşağı, ikisi de yaklaşık -1..1
yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)
X = (xx - W / 2) / (W / 2)
Y = (yy - H / 2) / (H / 2)

def gauss(cx, cy, sx, sy, rot=0.0):
    c, s = math.cos(rot), math.sin(rot)
    dx, dy = X - cx, Y - cy
    u, v = dx * c + dy * s, -dx * s + dy * c
    return np.exp(-((u / sx) ** 2 + (v / sy) ** 2))

def fbm(octaves=5, base=6, aspect=1.0):
    """Katmanlı gürültü: küçük rastgele ızgaraları büyütüp üst üste koyar."""
    acc = np.zeros((H, W), np.float32)
    amp, tot = 1.0, 0.0
    for o in range(octaves):
        n = base * 2 ** o
        g = rng.random((max(2, int(n * aspect)), n)).astype(np.float32)
        im = Image.fromarray((g * 255).astype(np.uint8)).resize((W, H), Image.BICUBIC)
        acc += amp * (np.asarray(im, np.float32) / 255.0)
        tot += amp
        amp *= 0.5
    return acc / tot

# ---------- 1) Kafanın şekli (yükseklik haritası) ----------
# Uzun, dar, aşağıya doğru incelen bir kafa. Genişlik y'ye göre değişiyor.
wx = 0.50 - 0.16 * np.clip((Y + 0.1) / 1.0, 0, 1) ** 1.3
head = np.clip(1 - (X / wx) ** 2 - ((Y + 0.02) / 0.93) ** 2, 0, 1)
h = np.sqrt(head) * 0.9

h += 0.10 * gauss(0, -0.33, 0.42, 0.07)                    # kaş kemiği çıkıntısı
for s in (-1, 1):
    h += 0.11 * gauss(s * 0.27, 0.05, 0.12, 0.08)           # elmacık kemikleri
    h -= 0.10 * gauss(s * 0.24, 0.30, 0.10, 0.16)           # çökük yanaklar
# Göz çukurları: derin, biraz eğri ve birbirinden farklı (asimetri doğal durmuyor = rahatsız ediyor)
eyeL = (-0.185, -0.17, 0.115, 0.095, 0.25)
eyeR = (0.195, -0.15, 0.10, 0.11, -0.15)
for (cx, cy, sx, sy, r) in (eyeL, eyeR):
    h -= 0.42 * gauss(cx, cy, sx, sy, r)
# Burun yok: sadece iki ince yarık
for s in (-1, 1):
    h -= 0.16 * gauss(s * 0.035, 0.08, 0.018, 0.07, s * 0.35)
# Ağız: çene yerinden çıkmış gibi sağa kaymış, uzun ve dar bir yarık
MCX, MCY, MSX, MSY, MROT = 0.03, 0.50, 0.16, 0.37, -0.10
mouth = gauss(MCX, MCY, MSX, MSY, MROT)
h -= 0.55 * mouth
# Ağzın etrafı kabarık (dudak yok, gerilmiş kabuk)
h += 0.06 * gauss(MCX, MCY, MSX * 1.6, MSY * 1.15, MROT) * (1 - mouth)

# ---------- 2) Çam kabuğu dokusu: dikey uzamış plakalar ve çatlaklar ----------
pts = rng.random((200, 2)).astype(np.float32) * [W, H]
d1 = np.full((H, W), 1e9, np.float32)
d2 = np.full((H, W), 1e9, np.float32)
cell = np.zeros((H, W), np.int32)
SY = 0.22  # dikeyde basık mesafe -> plakalar dikey uzar (karaçam kabuğu gibi)
for i, (px, py) in enumerate(pts):
    dd = (xx - px) ** 2 + ((yy - py) * SY) ** 2
    closer = dd < d1
    d2 = np.where(closer, d1, np.minimum(d2, dd))
    cell = np.where(closer, i, cell)
    d1 = np.where(closer, dd, d1)
edge = np.sqrt(d2) - np.sqrt(d1)              # plaka kenarına uzaklık
cw = 2.0 + 3.5 * fbm(3, 5)                     # çatlak kalınlığı yer yer değişir
crack = np.exp(-(edge / cw) ** 2)              # 1 = çatlağın tam üstü
plate_tone = rng.random(len(pts)).astype(np.float32)[cell]
fine = fbm(5, 8, aspect=0.5)                  # ince lif dokusu (dikey)
grain = fbm(4, 40, aspect=0.25)

# Kabuk göz ve ağız çevresinde soyulmuş: altından solgun, kemiksi deri görünür
peel = np.clip(1.6 * (gauss(*eyeL[:2], 0.20, 0.17) + gauss(*eyeR[:2], 0.19, 0.18)
                      + gauss(MCX, MCY, 0.22, 0.45, MROT)) - 0.35, 0, 1)
peel = np.clip(peel + (fbm(4, 10) - 0.5) * 0.8, 0, 1)
bark = 1 - peel
h += bark * (0.045 * (1 - crack) * (0.6 + 0.4 * plate_tone) - 0.06 * crack + 0.015 * grain)
h += peel * 0.008 * fine

# ---------- 3) Işık: aşağıdan gelen fener ----------
k = 1.0 / (W / 2)
gx = np.gradient(h, axis=1) / k
gy = np.gradient(h, axis=0) / k
n = np.stack([-gx * 0.9, -gy * 0.9, np.ones_like(h)], -1)
n /= np.linalg.norm(n, axis=-1, keepdims=True)

Z = h
def point_light(lx, ly, lz):
    L = np.stack([lx - X, ly - Y, lz - Z], -1)
    dist = np.linalg.norm(L, axis=-1, keepdims=True)
    L = L / dist
    return np.clip((n * L).sum(-1), 0, 1), dist[..., 0]

lan, dist = point_light(0.14, 1.05, 0.85)       # fener: altta, hafif sağda
lan = lan * (1.0 / (0.25 + 0.7 * dist ** 2.2))
rim, _ = point_light(-1.6, -1.4, -0.2)          # soğuk ay ışığı, arkadan sol üst
rim = rim ** 2 * 0.55

# Basit gölgelik: çukurlar daha karanlık
blur = np.asarray(Image.fromarray(((h - h.min()) / (np.ptp(h) + 1e-6) * 255).astype(np.uint8))
                  .filter(ImageFilter.GaussianBlur(14)), np.float32) / 255 * np.ptp(h) + h.min()
ao = np.clip(1 - (blur - h) * 6.0, 0.15, 1)

# ---------- 4) Renkler ----------
bark_col = np.array([0.17, 0.145, 0.125], np.float32)
bark_col = bark_col[None, None] * (0.65 + 0.7 * plate_tone[..., None]) * (0.7 + 0.6 * fine[..., None])
bark_col *= (1 - 0.75 * crack[..., None])
skin = np.array([0.56, 0.53, 0.47], np.float32)[None, None] * (0.8 + 0.4 * fine[..., None])
albedo = bark_col * bark[..., None] + skin * peel[..., None]

warm = np.array([1.0, 0.70, 0.42], np.float32)
cool = np.array([0.30, 0.42, 0.55], np.float32)
col = albedo * (lan[..., None] * warm * 1.7 + rim[..., None] * cool + 0.015) * ao[..., None]
shape = np.clip(np.asarray(Image.fromarray((np.clip(head * 5, 0, 1) * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(4)), np.float32) / 255, 0, 1)
col *= shape[..., None]

# Ağzın içi: dipsiz karanlık
inner = np.clip((mouth - 0.45) * 3.0, 0, 1)
col *= (1 - 0.97 * inner[..., None])
for (cx, cy, sx, sy, r) in (eyeL, eyeR):
    col *= (1 - 0.9 * np.clip((gauss(cx, cy, sx, sy, r) - 0.5) * 2.5, 0, 1))[..., None]

img = np.clip(col, 0, 1)

# ---------- 5) Dişler: ince, uzun, çam iğnesi gibi ----------
teeth = Image.new("RGBA", (W, H), (0, 0, 0, 0))
from PIL import ImageDraw
td = ImageDraw.Draw(teeth)
c, s = math.cos(MROT), math.sin(MROT)
def to_px(u, v):
    x = MCX + u * c - v * s
    y = MCY + u * s + v * c
    return ((x + 1) * W / 2, (y + 1) * H / 2)
for side in (-1, 1):
    for i in range(21):
        v = -0.66 + i * 0.066 + rng.normal(0, 0.012)
        edge_u = side * math.sqrt(max(0.0, 0.70 - v * v))   # ağzın karanlık kenarı
        base = (edge_u * MSX, v * MSY)
        length = rng.uniform(0.3, 0.6) * MSX * (0.5 + 0.5 * math.sqrt(max(0.0, 1 - v * v)))
        if rng.random() < 0.15:
            continue  # eksik diş
        tip = (base[0] - side * length, base[1] + 0.35 * length * (1 if v > 0 else -1) + rng.normal(0, 0.01))
        wdt = rng.uniform(0.006, 0.012)
        p0 = to_px(base[0], base[1] - wdt)
        p1 = to_px(base[0], base[1] + wdt)
        pt = to_px(*tip)
        # fener aşağıdan: alttaki dişler daha aydınlık
        lit = 0.45 + 0.55 * (i / 20)
        sh = int(235 * lit)
        td.polygon([p0, p1, pt], fill=(sh, int(sh * 0.83), int(sh * 0.58), 255))
teeth = teeth.filter(ImageFilter.GaussianBlur(0.7))

# ---------- 6) Reçine damlaları (kan yerine) ----------
resin = Image.new("RGBA", (W, H), (0, 0, 0, 0))
rd = ImageDraw.Draw(resin)
starts = []
for (cx, cy, sx, sy, r) in (eyeL, eyeR):
    for _ in range(1):
        starts.append((cx + rng.normal(0, 0.04), cy + sy * 0.8, rng.uniform(0.15, 0.45)))
for _ in range(3):
    starts.append((MCX + rng.normal(0, 0.06), MCY + MSY * 0.75, rng.uniform(0.15, 0.4)))
for (sx0, sy0, length) in starts:
    x, y = (sx0 + 1) * W / 2, (sy0 + 1) * H / 2
    steps = int(length * H / 2)
    for j in range(steps):
        w = 3.4 - 1.8 * j / steps
        rd.ellipse([x - w, y - w, x + w, y + w], fill=(125, 62, 9, 225))
        x += rng.normal(0, 0.7)
        y += 1
    rd.ellipse([x - 4, y - 3, x + 4, y + 6], fill=(120, 60, 10, 230))  # damla ucu
resin = resin.filter(ImageFilter.GaussianBlur(1.0))
ra = np.asarray(resin, np.float32) / 255
# reçinenin parlaması: fener ışığını yansıtır
gloss = np.asarray(resin.split()[3].filter(ImageFilter.GaussianBlur(2)), np.float32) / 255
gloss = np.clip(gloss - np.asarray(resin.split()[3].filter(ImageFilter.GaussianBlur(4)).transform(
    (W, H), Image.AFFINE, (1, 0, -2, 0, 1, 3)), np.float32) / 255, 0, 1)
light_amt = np.clip(lan * 1.8, 0.05, 1)[..., None]
resin_rgb = ra[..., :3] * (0.2 + 0.8 * light_amt) + gloss[..., None] * np.array([1, 0.8, 0.45]) * 0.8
img = img * (1 - ra[..., 3:]) + resin_rgb * ra[..., 3:]

ta = np.asarray(teeth, np.float32) / 255
img = img * (1 - ta[..., 3:]) + ta[..., :3] * ta[..., 3:]

# ---------- 7) Gözler: karanlıkta feneri yansıtan hayvan gözü ----------
eyes_layer = np.zeros((H, W, 3), np.float32)
eye_specs = [(eyeL[0] + 0.012, eyeL[1] + 0.01, 0.037), (eyeR[0] - 0.008, eyeR[1] + 0.012, 0.029)]
for (ex, ey, er) in eye_specs:
    d = np.sqrt(((X - ex) / er) ** 2 + ((Y - ey) / (er * 1.15)) ** 2)
    disc = np.clip(1.15 - d, 0, 1) ** 0.6
    slit = np.exp(-((X - ex) / (er * 0.16)) ** 2) * (d < 0.95)
    core = disc * (1 - 0.85 * slit)
    eyes_layer += core[..., None] * np.array([0.95, 1.0, 0.62], np.float32)
glow = np.asarray(Image.fromarray((np.clip(eyes_layer, 0, 1) * 255).astype(np.uint8))
                  .filter(ImageFilter.GaussianBlur(18)), np.float32) / 255
eyes_layer = np.clip(eyes_layer + glow * np.array([1.4, 1.5, 0.8]), 0, 1.5)
img = np.clip(img + eyes_layer, 0, 1)

# ---------- 8) Kafanın üstünde çam iğneleri (siluet) ----------
needles = Image.new("L", (W, H), 0)
nd = ImageDraw.Draw(needles)
for _ in range(0):  # iğneler kaldırıldı: saç gibi duruyordu
    a = rng.uniform(-2.6, -0.55)          # kafanın üst yarısı
    ex = math.cos(a) * 0.47 * (1 + rng.normal(0, 0.03))
    ey = math.sin(a) * 0.90 - 0.02
    if ey > -0.35:
        continue
    x0, y0 = (ex + 1) * W / 2, (ey + 1) * H / 2
    ang = a + rng.normal(0, 0.45)
    L = rng.uniform(25, 75)
    nd.line([(x0, y0), (x0 + math.cos(ang) * L, y0 + math.sin(ang) * L)], fill=255, width=2)
na = np.asarray(needles.filter(ImageFilter.GaussianBlur(0.6)), np.float32) / 255
needle_col = np.array([0.03, 0.03, 0.025]) + rim[..., None] * cool * 0.3
img = img * (1 - na[..., None]) + needle_col * na[..., None]

# ---------- 9) Film greni, ton, kenar saydamlığı ----------
img += rng.normal(0, 0.025, (H, W, 1))
img = np.clip(img, 0, 1)
img = img ** 0.92

r = np.sqrt((X / 1.0) ** 2 + (Y / 1.0) ** 2)
head_mask = np.clip(np.asarray(Image.fromarray((np.clip(head * 6, 0, 1) * 255).astype(np.uint8))
                               .filter(ImageFilter.GaussianBlur(10)), np.float32) / 255, 0, 1)
alpha = np.clip(np.maximum(head_mask, na, ) + 0.0, 0, 1)
alpha = np.maximum(alpha, np.clip(glow.max(-1) * 2, 0, 1))

def save(rgb, path):
    out = np.dstack([np.clip(rgb, 0, 1), alpha[..., None]])
    Image.fromarray((out * 255).astype(np.uint8), "RGBA").save(path)

save(img, out_face)

# Sadece gözler: yüz neredeyse görünmez, gözler ve çok hafif ay ışığı kalır
dark = col * 0.04 + rim[..., None] * cool * albedo * 0.5
eyes_only = np.clip(dark + eyes_layer, 0, 1) ** 0.92
save(eyes_only, out_eyes)
print("ok", out_face, out_eyes)
