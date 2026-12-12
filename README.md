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
