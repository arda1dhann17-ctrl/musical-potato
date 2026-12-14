"""Jumpscare için ürkütücü canavar yüzü (prosedürel çizim)."""
import sys, math
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

out = sys.argv[1]
W = H = 768
rng = np.random.default_rng(13)

img = Image.new("RGBA", (W, H), (0, 0, 0, 0))
d = ImageDraw.Draw(img)

# Kafa: uzun, solgun, gölgeli
cx, cy = W // 2, H // 2 + 10
for i in range(40):
    k = i / 39
    rx, ry = 250 - k * 120, 340 - k * 150
    shade = int(40 + k * 150)
    col = (int(shade*0.85), int(shade * 0.86), int(shade * 0.78), 255)
    d.ellipse([cx - rx, cy - ry - k * 30, cx + rx, cy + ry - k * 30], fill=col)

# Elmacık kemikleri ve çökük yanaklar
for s in (-1, 1):
    for i in range(10):
        k = i / 9
        g = int(120 - k * 70)
        d.ellipse([cx + s * 135 - 60 * (1-k*0.5), cy - 20, cx + s * 135 + 60 * (1-k*0.5), cy + 120 - k * 30], fill=(g, g, int(g*0.9), 255))

# Göz çukurları: büyük, kara, çarpık
for s, (ox, oy, rx, ry) in zip((-1, 1), [(-0, 0, 85, 70), (0, 8, 78, 82)]):
    ex, ey = cx + s * 105 + ox, cy - 110 + oy
    for i in range(12):
        k = i / 11
        c = int(60 * (1 - k))
        d.ellipse([ex - rx * (1.25 - k * 0.3), ey - ry * (1.25 - k * 0.3), ex + rx * (1.25 - k * 0.3), ey + ry * (1.25 - k * 0.3)], fill=(c, int(c * 0.8), int(c * 0.8), 255))
    d.ellipse([ex - rx * 0.9, ey - ry * 0.9, ex + rx * 0.9, ey + ry * 0.9], fill=(3, 2, 2, 255))
    # Minik parlayan göz bebekleri
    d.ellipse([ex - 9, ey - 6, ex + 9, ey + 10], fill=(255, 235, 220, 255))
    d.ellipse([ex - 4, ey - 2, ex + 4, ey + 5], fill=(160, 10, 10, 255))
    # Kanlı gözyaşı
    x = ex + s * 20
    for j in range(140):
        x += rng.normal(0, 1.2)
        w = max(1, 6 - j // 30)
        d.ellipse([x - w, ey + 60 + j * 1.6 - w, x + w, ey + 60 + j * 1.6 + w], fill=(70, 0, 0, 255))

# Burun: iki yarık
for s in (-1, 1):
    d.polygon([(cx + s * 8, cy - 30), (cx + s * 26, cy + 10), (cx + s * 6, cy + 4)], fill=(10, 6, 6, 255))

# Ağız: dev, dikey açılmış
mx, my, mw, mh = cx, cy + 170, 175, 165
d.ellipse([mx - mw - 25, my - mh - 25, mx + mw + 25, my + mh + 25], fill=(45, 25, 25, 255))
d.ellipse([mx - mw, my - mh, mx + mw, my + mh], fill=(25, 0, 0, 255))
d.ellipse([mx - mw * 0.75, my - mh * 0.7, mx + mw * 0.75, my + mh * 0.75], fill=(5, 0, 0, 255))
# Dişler: üst ve alt, eğri büğrü sivri
def teeth(row_y, direction, count, span):
    for i in range(count):
        t = i / (count - 1)
        x = mx - span + t * span * 2
        curve = math.sqrt(max(0.0, 1 - ((x - mx) / (mw + 5)) ** 2))
        y0 = my + direction * -mh * curve * 0.95
        length = rng.uniform(45, 95) * (0.6 + 0.4 * curve)
        w = rng.uniform(10, 17)
        tip = (x + rng.normal(0, 6), y0 + direction * length)
        shade = int(rng.uniform(170, 225))
        d.polygon([(x - w, y0), (x + w, y0), tip], fill=(shade, int(shade * 0.93), int(shade * 0.75), 255))
        d.line([(x - w * 0.3, y0), tip], fill=(90, 70, 50, 255), width=2)
teeth(my, 1, 13, mw * 0.92)
teeth(my, -1, 12, mw * 0.88)

# Çatlaklar ve damarlar
for _ in range(26):
    x, y = cx + rng.normal(0, 150), cy + rng.normal(-60, 160)
    ang = rng.uniform(0, 2 * math.pi)
    pts = [(x, y)]
    for _ in range(int(rng.integers(8, 22))):
        ang += rng.normal(0, 0.5)
        x += math.cos(ang) * 8
        y += math.sin(ang) * 8
        pts.append((x, y))
    d.line(pts, fill=(int(rng.uniform(20, 70)), 8, 10, 255), width=int(rng.integers(1, 4)))

# Lekeler ve kan: ayrı katmanda, yumuşak karışım
over = Image.new("RGBA", (W, H), (0, 0, 0, 0))
od = ImageDraw.Draw(over)
for _ in range(35):
    x, y = cx + rng.normal(0, 120), cy + rng.normal(-60, 140)
    r0 = rng.uniform(8, 26)
    od.ellipse([x - r0, y - r0, x + r0, y + r0], fill=(40, 34, 30, 40))
for _ in range(14):  # ağızdan akan kan
    x = mx + rng.normal(0, 90)
    y = my + mh * 0.9 + rng.uniform(-10, 10)
    length = rng.uniform(30, 120)
    for j in range(int(length)):
        w = max(1.0, 5 - j / 30)
        od.ellipse([x - w, y + j - w, x + w, y + j + w], fill=(90, 0, 0, 170))
        x += rng.normal(0, 0.6)
over = over.filter(ImageFilter.GaussianBlur(2.5))
img = Image.alpha_composite(img, over)
img = img.filter(ImageFilter.GaussianBlur(1.6))
# Çarpıtma: yüz hafifçe bükülür
arr = np.asarray(img)
yy0, xx0 = np.mgrid[0:H, 0:W]
dx = (np.sin(yy0 / 47.0) * 9 + np.sin(yy0 / 13.0 + 2) * 2.5).astype(int)
dy = (np.sin(xx0 / 61.0 + 1) * 7).astype(int)
arr = arr[np.clip(yy0 + dy, 0, H - 1), np.clip(xx0 + dx, 0, W - 1)]
img = Image.fromarray(arr)
a = np.asarray(img).astype(np.float32)

# Doku: gren, leke
grain = rng.normal(0, 18, (H, W, 1))
a[..., :3] = np.clip(a[..., :3] + grain, 0, 255)
# Kırmızımsı ton
a[..., 0] *= 1.08
a[..., 2] *= 0.85
# Kenarlarda koyulaşan, saydamlaşan çerçeve
yy, xx = np.mgrid[0:H, 0:W]
r = np.sqrt(((xx - W / 2) / (W / 2)) ** 2 + ((yy - H / 2) / (H / 2)) ** 2)
vign = np.clip(1.25 - r * 0.9, 0, 1)
a[..., :3] *= vign[..., None]
alpha = np.clip((1.15 - r) * 2.2, 0, 1) * 255
a[..., 3] = np.maximum(a[..., 3] * vign, alpha * 0.85)
Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)).save(out)
print("ok", out)
