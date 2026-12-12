# korkuOyn

Bir köyde geçen, birinci şahıs bir korku oyunu. Erzak toplayıp köyü
geliştiriyorsun; "hayalet"ler seni korkutup ilerlemeni zorlaştırıyor.
Ayrıntılar: [docs/oyun-fikri.md](docs/oyun-fikri.md)

**Motor:** Unity 6.7 LTS · **Görünüm:** birinci şahıs · **Paylaşım:** tarayıcı (WebGL)

## Projeyi bilgisayarında açmak
1. Repoyu bilgisayarına indir (GitHub Desktop ile "Clone" en kolayı ya da
   `git clone https://github.com/arda1dhann17-ctrl/musical-potato.git`).
2. Unity Hub'ı aç: **Projects > Add > Add project from disk** ve indirdiğin
   klasörü seç.
3. Hub farklı bir sürüm uyarısı verirse bilgisayarındaki Unity 6.7 LTS
   sürümünü seç. İlk açılış birkaç dakika sürebilir; Unity eksik ayar
   dosyalarını kendisi oluşturur.
4. Açıldıktan sonra Unity'nin oluşturduğu `ProjectSettings`, `Packages` ve
   `.meta` dosyalarını repoya gönder (commit + push). `Library` klasörü
   gönderilmez, `.gitignore` bunu engeller.

## Klasör düzeni
```
Assets/_Proje/
  Scripts/    C# kodları
  Scenes/     sahneler
  Prefabs/    hazır nesneler (erzak, hayalet...)
  Materials/  malzemeler
  Audio/      sesler
docs/         oyun fikri ve notlar
```

## Prototipi denemek
1. Projeyi Unity'de aç ve kodların derlenmesini bekle.
2. Üst menüden **korkuOyn > Prototip sahnesini oluştur**'a tıkla.
   Sahne `Assets/_Proje/Scenes/Prototip.unity` olarak kaydedilir.
3. **Play** düğmesine bas.

**Kontroller:** WASD yürü · Shift koş · Fare bak · E etkileşim · F fener ·
Esc fareyi serbest bırak

**Oyun:** Köyde 20 erzak var. Kuyu (4), fener direği (3) ve yıkık ev (6)
erzakla onarılır. Hayalet seni görünce kovalar; fenerini 1,5 saniye
üstünde tutarsan kaçar. Yakalarsa ekran kızarır ve 2 erzağın etrafa saçılır.
Her onarımdan sonra hayalet biraz hızlanır.

Ayarları (hızlar, gereken erzak sayısı vb.) sahnedeki nesneleri seçip
Inspector'dan değiştirebilirsin.
