"""korkuOyn için prosedürel ses üretici. Çıktı: 16-bit mono WAV."""
import sys, os
import numpy as np
from scipy import signal
from scipy.io import wavfile

OUT = sys.argv[1]
os.makedirs(OUT, exist_ok=True)
rng = np.random.default_rng(7)

def t_(dur, sr): return np.arange(int(dur * sr)) / sr

def lp(x, f, sr, order=2):
    b, a = signal.butter(order, f / (sr / 2), 'low'); return signal.lfilter(b, a, x)
def hp(x, f, sr, order=2):
    b, a = signal.butter(order, f / (sr / 2), 'high'); return signal.lfilter(b, a, x)
def bp(x, lo, hi, sr, order=2):
    b, a = signal.butter(order, [lo / (sr / 2), hi / (sr / 2)], 'band'); return signal.lfilter(b, a, x)

def brown(n):
    w = rng.standard_normal(n); b = np.cumsum(w); b = hp(b, 20, 44100); return b / (np.abs(b).max() + 1e-9)

def norm(x, peak=0.9):
    return x / (np.abs(x).max() + 1e-9) * peak

def fade(x, sr, fin=0.01, fout=0.05):
    n_in, n_out = int(fin * sr), int(fout * sr)
    if n_in: x[:n_in] *= np.linspace(0, 1, n_in)
    if n_out: x[-n_out:] *= np.linspace(1, 0, n_out)
    return x

def loopify(x, sr, xf=2.0):
    """Sonu başa çapraz geçişle bağlar, kesintisiz döngü olur."""
    n = int(xf * sr)
    head, tail = x[:n].copy(), x[-n:].copy()
    ramp = np.linspace(0, 1, n)
    body = x[n:-n].copy() if len(x) > 2 * n else x[n:].copy()
    joined = tail * (1 - ramp) + head * ramp
    return np.concatenate([joined, body])

def save(name, x, sr, peak=0.9):
    x = norm(np.nan_to_num(x), peak)
    wavfile.write(os.path.join(OUT, name + '.wav'), sr, (x * 32767).astype(np.int16))
    print(f'{name}.wav  {len(x)/sr:.1f}s  {sr}Hz')

def env_adsr(n, sr, a, d, s, r):
    e = np.ones(n) * s
    na, nd, nr = int(a * sr), int(d * sr), int(r * sr)
    e[:na] = np.linspace(0, 1, na)
    e[na:na + nd] = np.linspace(1, s, nd)
    e[-nr:] = np.linspace(s, 0, nr)
    return e

def saw(phase): return 2 * (phase % 1.0) - 1

# ---------- 1. Ortam (rüzgar + derin uğultu + uzak gıcırtılar) ----------
sr = 22050; dur = 48
t = t_(dur, sr); n = len(t)
wind = np.zeros(n)
noise = rng.standard_normal(n)
# Rüzgârın şiddeti ve tınısı yavaşça değişir
lfo1 = 0.5 + 0.5 * np.sin(2 * np.pi * t / 11.0 + 1.0) * np.sin(2 * np.pi * t / 7.3)
for lo, hi, g in [(150, 400, 1.0), (300, 900, 0.5), (60, 180, 0.8)]:
    wind += bp(noise, lo, hi, sr) * g
wind *= 0.35 + 0.65 * lfo1
drone = sum(np.sin(2 * np.pi * f * t + p) * g for f, p, g in
            [(41.2, 0, 1), (41.6, 1, 0.8), (61.7, 2, 0.4), (82.0, 0.5, 0.25), (87.3, 3, 0.12)])
drone *= 0.6 + 0.4 * np.sin(2 * np.pi * t / 13)
amb = wind * 0.9 + drone * 0.35
# Uzak gıcırtılar (eski ahşap / kapı)
for c in rng.uniform(3, dur - 5, 5):
    cd = rng.uniform(0.8, 1.8); ct = t_(cd, sr)
    f0 = rng.uniform(300, 700)
    fm = f0 * (1 + 0.3 * np.sin(2 * np.pi * rng.uniform(2, 6) * ct)) * np.linspace(1, rng.uniform(0.7, 1.3), len(ct))
    ph = np.cumsum(fm) / sr
    creak = signal.square(2 * np.pi * ph, 0.2) * (np.sin(np.pi * ct / cd) ** 2)
    creak = bp(creak, 400, 2500, sr) * 0.12
    i = int(c * sr); amb[i:i + len(creak)] += creak
amb = lp(amb, 5000, sr)
save('ortam', loopify(amb, sr, 3.0), sr, 0.7)

# ---------- 2. Çığlık (jumpscare) ----------
sr = 44100; dur = 2.2
t = t_(dur, sr); n = len(t)
pitch = np.interp(t, [0, 0.15, 0.6, 1.6, 2.2], [380, 1100, 950, 620, 300])
scream = np.zeros(n)
for k, det in enumerate([1.0, 1.013, 0.987, 1.5, 0.5]):
    vib = 1 + 0.04 * np.sin(2 * np.pi * (7 + k) * t) + 0.02 * rng.standard_normal(n).cumsum() / np.sqrt(n)
    ph = np.cumsum(pitch * det * vib) / sr
    scream += saw(ph) * (0.6 if k < 3 else 0.35)
# Gırtlak formantları
form = bp(scream, 700, 1300, sr) * 1.2 + bp(scream, 2200, 3600, sr) * 0.9 + bp(scream, 250, 600, sr) * 0.6
noise = bp(rng.standard_normal(n), 1500, 7000, sr) * np.interp(t, [0, 0.05, 0.5, 2.2], [0, 1.2, 0.6, 0.2])
x = form + noise * 0.5
x = np.tanh(x * 3.5)  # bozulma
x *= env_adsr(n, sr, 0.008, 0.25, 0.75, 0.7)
# Darbe (vuruş) başlangıçta
boom_t = t_(0.5, sr)
boom = np.sin(2 * np.pi * np.cumsum(np.interp(boom_t, [0, 0.5], [90, 35])) / sr) * np.exp(-boom_t * 6)
x[:len(boom)] += boom * 1.2
save('cigilik', x, sr, 0.98)

# ---------- 3. Canavar nefesi (döngü) ----------
sr = 22050; dur = 4.0
t = t_(dur, sr); n = len(t)
cycle = np.sin(np.pi * (t % 2.0) / 2.0) ** 3
inhale = (t % 2.0) < 1.1
breath = bp(rng.standard_normal(n), 300, 2400, sr) * cycle * np.where(inhale, 0.5, 1.0)
growl_f = 55 + 8 * np.sin(2 * np.pi * 0.7 * t)
growl = saw(np.cumsum(growl_f) / sr) * (0.5 + 0.5 * rng.standard_normal(n).clip(-1, 1))
growl = lp(growl, 400, sr) * cycle * np.where(inhale, 0.2, 0.8)
save('nefes', loopify(breath + growl * 0.6, sr, 0.3), sr, 0.8)

# ---------- 4. Hırlama (seni fark ettiğinde) ----------
sr = 44100; dur = 1.8
t = t_(dur, sr); n = len(t)
f = np.interp(t, [0, 0.3, 1.2, 1.8], [70, 110, 90, 50])
g = saw(np.cumsum(f * (1 + 0.08 * rng.standard_normal(n))) / sr)
g = g * (0.6 + 0.4 * np.abs(np.sin(2 * np.pi * 23 * t)))  # pürüzlü
g = lp(g, 900, sr) + bp(rng.standard_normal(n), 200, 1200, sr) * 0.4
g = np.tanh(g * 2.5) * env_adsr(n, sr, 0.05, 0.3, 0.8, 0.6)
save('hirlama', g, sr, 0.9)

# ---------- 5. Kalp atışı (döngü, 1 saniye) ----------
sr = 22050; dur = 1.0
t = t_(dur, sr); n = len(t)
hb = np.zeros(n)
for start, amp in [(0.0, 1.0), (0.28, 0.7)]:
    bt = t_(0.18, sr)
    thump = np.sin(2 * np.pi * np.cumsum(np.interp(bt, [0, 0.18], [70, 40])) / sr) * np.exp(-bt * 28)
    i = int(start * sr); hb[i:i + len(thump)] += thump * amp
save('kalp', lp(hb, 200, sr), sr, 0.9)

# ---------- 6. Oyuncu adımları (3 çeşit) ----------
sr = 22050
for k in range(3):
    dur = 0.22; t = t_(dur, sr); n = len(t)
    crunch = bp(rng.standard_normal(n), 300 + k * 80, 3000, sr) * np.exp(-t * (25 + k * 4))
    grains = (rng.random(n) < 0.02) * rng.standard_normal(n) * np.exp(-t * 18)
    thud = np.sin(2 * np.pi * 80 * t) * np.exp(-t * 40)
    save(f'adim{k+1}', crunch + grains * 0.8 + thud * 0.6, sr, 0.6)

# ---------- 7. Canavar adımı ----------
sr = 22050; dur = 0.5; t = t_(dur, sr); n = len(t)
thud = np.sin(2 * np.pi * np.cumsum(np.interp(t, [0, 0.5], [60, 30])) / sr) * np.exp(-t * 12)
scrape = bp(rng.standard_normal(n), 800, 4000, sr) * np.exp(-((t - 0.12) ** 2) / 0.004) * 0.6
save('canavar_adim', thud + scrape, sr, 0.9)

# ---------- 8. Erzak toplama ----------
sr = 22050; dur = 0.45; t = t_(dur, sr); n = len(t)
rustle = bp(rng.standard_normal(n), 1500, 6000, sr) * (np.sin(np.pi * t / dur) ** 2)
thump = np.sin(2 * np.pi * 120 * t) * np.exp(-((t - 0.25) ** 2) / 0.002) * 0.7
save('topla', rustle * 0.7 + thump, sr, 0.6)

# ---------- 9. Para ----------
sr = 44100; dur = 0.6; t = t_(dur, sr)
coin = sum(np.sin(2 * np.pi * f * t) * np.exp(-t * d) for f, d in [(2637, 9), (3951, 12), (5274, 16), (6200, 20)])
coin2 = np.zeros_like(coin); i = int(0.07 * sr); coin2[i:] = coin[:-i] * 0.6
save('para', coin + coin2, sr, 0.5)

# ---------- 10. Çekiç (onarım) ----------
sr = 22050; dur = 1.4; t = t_(dur, sr); n = len(t)
ham = np.zeros(n)
for s in [0.0, 0.42, 0.84]:
    bt = t_(0.35, sr)
    hit = (np.sin(2 * np.pi * 180 * bt) * 0.8 + bp(rng.standard_normal(len(bt)), 1000, 5000, sr) * 0.6
           + np.sin(2 * np.pi * 1900 * bt) * 0.25) * np.exp(-bt * 22)
    i = int(s * sr); ham[i:i + len(hit)] += hit
save('cekic', ham, sr, 0.8)

# ---------- 11. Zil (tuzak ipi) ----------
sr = 44100; dur = 2.5; t = t_(dur, sr)
bell = sum(np.sin(2 * np.pi * f * t) * np.exp(-t * d) * a for f, a, d in
           [(523, 1, 1.5), (1243, 0.6, 2.2), (1715, 0.4, 3), (2290, 0.3, 4), (3360, 0.2, 6)])
bell2 = np.zeros_like(bell); i = int(0.18 * sr); bell2[i:] = bell[:-i] * 0.8
save('zil', bell + bell2, sr, 0.8)

# ---------- 12. Kapan ----------
sr = 44100; dur = 0.8; t = t_(dur, sr); n = len(t)
snap = bp(rng.standard_normal(n), 2000, 9000, sr) * np.exp(-t * 60)
clang = sum(np.sin(2 * np.pi * f * t) * np.exp(-t * d) for f, d in [(410, 7), (1130, 9), (2650, 12)])
save('kapan', snap * 1.5 + clang * 0.6, sr, 0.9)

# ---------- 13. Gerilim vuruşu (canavar görününce) ----------
sr = 44100; dur = 3.0; t = t_(dur, sr); n = len(t)
cluster = np.zeros(n)
for f in [220, 233.1, 246.9, 311.1, 329.6, 110, 116.5]:
    ph = np.cumsum(f * (1 + 0.003 * np.sin(2 * np.pi * 5.5 * t + f))) / sr
    cluster += saw(ph)
cluster = lp(cluster, 2500, sr)
st = cluster * np.interp(t, [0, 0.02, 0.4, 3.0], [0, 1, 0.5, 0])
low = np.sin(2 * np.pi * 45 * t) * np.exp(-t * 2)
save('gerilim', st + low * 1.5, sr, 0.95)

# ---------- 14. Fısıltı ----------
sr = 22050; dur = 2.6; t = t_(dur, sr); n = len(t)
w = np.zeros(n); src = rng.standard_normal(n)
syll = (np.sin(2 * np.pi * 3.1 * t) ** 2) * (np.sin(np.pi * t / dur) ** 1.5)
for lo, hi in [(600, 1100), (1600, 2600), (2800, 4200)]:
    w += bp(src, lo * (1 + 0.2 * np.sin(2 * np.pi * 1.3 * t[0])), hi, sr)
save('fisilti', w * syll, sr, 0.5)

# ---------- 15. Arayüz tıkı ----------
sr = 22050; dur = 0.12; t = t_(dur, sr)
save('tik', np.sin(2 * np.pi * 900 * t) * np.exp(-t * 60) + np.sin(2 * np.pi * 1800 * t) * np.exp(-t * 90) * 0.4, sr, 0.5)

# ---------- 16. Ana menü müziği (bozuk müzik kutusu + koyu pad, döngü) ----------
sr = 22050; dur = 32.0; t = t_(dur, sr); n = len(t)
pad = sum(np.sin(2 * np.pi * f * t + p) for f, p in [(55, 0), (65.4, 1), (82.4, 2), (55.3, 3)])
pad = lp(pad * (0.6 + 0.4 * np.sin(2 * np.pi * t / 16)), 400, sr) * 0.5
box = np.zeros(n)
melody = [69, 72, 76, 74, 72, 71, 72, 69, 68, 71, 74, 72, 71, 69, 68, 64]  # La minör, hafif ürkütücü
step = 2.0
for i, m in enumerate(melody):
    f = 440 * 2 ** ((m - 69) / 12) * (1 + rng.uniform(-0.012, 0.012))  # biraz akortsuz
    nt = t_(1.9, sr)
    note = (np.sin(2 * np.pi * f * nt) + 0.4 * np.sin(2 * np.pi * f * 2.01 * nt) + 0.2 * np.sin(2 * np.pi * f * 3.98 * nt)) * np.exp(-nt * 2.2)
    s = int(i * step * sr)
    seg = box[s:s + len(note)]; seg += note[:len(seg)]
box = lp(box, 3500, sr)
# Kaset/kutu gibi yavaşlayıp hızlanma: basit dalgalanma efekti
mus = pad + box * 0.6
save('menu_muzik', loopify(mus, sr, 1.5), sr, 0.6)
