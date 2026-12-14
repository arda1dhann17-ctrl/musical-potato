# korkuOyn

Karanlık bir dağ köyünde geçen, birinci şahıs bir korku oyunu. Erzak ve
eşya toplayıp köyü onarıyorsun; karanlıkta dolaşan canavarlar seni
korkutup ilerlemeni zorlaştırıyor. Ayrıntılar: [docs/oyun-fikri.md](docs/oyun-fikri.md)

**Motor:** Unity 6.7 LTS · **Görünüm:** birinci şahıs · **Paylaşım:** tarayıcı (WebGL)

## Projeyi açmak / güncellemek
1. Bu dalın ZIP'ini indir ve aç.
2. Unity'de **Project** penceresinde `Assets/_Proje` klasörünü sil
   (eski dosyalar yenileriyle çakışmasın diye).
3. ZIP'teki `Assets/_Proje` klasörünü projenin `Assets` klasörüne kopyala.
4. Unity kodları derlesin (alt köşedeki dönen simge durana kadar bekle).
5. Üst menüden **korkuOyn > Oyun sahnesini oluştur (köy)**. Köy birkaç
   saniyede kurulur ve `Assets/_Proje/Scenes/Oyun.unity` olarak kaydedilir.
6. **Play**'e bas, **Game** sekmesine tıkla.

## Kontroller
| Tuş | İş |
| --- | --- |
| WASD | Yürü |
| Shift | Koş (nefesin biter, canavarlar duyar) |
| C / Ctrl | Çömel (sessiz) |
| Fare | Bak |
| E | Al / onar / dükkân |
| F | Fener aç-kapat (pil harcar) |
| 1-9, tekerlek | Eşya seç |
| Q | Seçili eşyayı kullan (tuzak kur, pil tak, tütsü yak...) |
| Esc / P | Duraklat |

**Telefonda** (şimdilik kapalı; açmak için `GameSettings.PhoneSupport = true`. Açıkken oyun başında "TELEFON" seçilir): sol altta parmağını
sürükleyerek yürü, ekranın sağında kaydırarak bak. Düğmeler: ETKİLEŞ, FENER,
KOŞ (basılı tut), ÇÖMEL, EŞYA (sıradaki eşya), KULLAN, II (duraklat).

## Oyun
- **Ana menü:** BAŞLA (kayda isim verilir), KAYITLAR (yükle / sil), AYARLAR
  (dil, ses, fare hassasiyeti, parlaklık). **Dil:** Türkçe / English (ana menüdeki
  dil düğmesi veya Ayarlar). İngilizce hikâye: `Resources/Hikaye/hikaye_en.txt`. Oyun her dakika ve her onarımda
  kendiliğinden kaydedilir.
- **Hikâye** yeni oyunun başında bir kez gösterilir. Metni
  `Assets/_Proje/Resources/Hikaye/hikaye.txt` dosyasından değiştirebilirsin;
  sayfaları tek başına `---` yazan satırlarla ayır.
- **Onarılacak 8 yer:** kuyu, 3 fener direği, 2 yıkık ev, değirmen ve şapel
  çanı. Her biri erzak ve bazı eşyalar ister. Onarılan yerler ışık saçar ve
  canavarlar o ışığa giremez.
- **Dükkân (Yaşlı Hüsnü):** tuzak, tuzak ip, el feneri, pil, tamir çantası,
  çivi, çekiç, halat, tütsü, ilk yardım. Erzak da satabilirsin.
- **Canavarlar:** karanlıkta dolaşır, koşarsan seni duyar, arkandan sinsice
  yaklaşır (sinsice gelirken ayak sesi çıkarmaz). Sadece fener ışığı onu
  durdurur: ışığı üstüne tutunca donar ve karanlığa çekilir, fenersiz bakarsan
  üstüne gelir. Kovalarken fenerini uzun süre tutarsan sendeler. **2 onarımdan
  sonra ışığa alışırlar:** fener artık onları durdurmaz; tütsü, tuzak ve ışıklı
  güvenli yerler gerekir. **Saklanmak:** sadece uzun çimenlikte, çömelip feneri
  kapatınca canavarlar seni göremez (çok yakındaysa yine yakalar). Tuzaklar tek kullanımlık: kurulunca geri alınamaz,
  canavarı yaralayıp kaçırır ve kırılır. Yakalarsa:
  jumpscare, 1 can ve erzaklarının bir kısmı gider. Her 3 onarımda bir yeni
  canavar gelir.
- **Ölüm:** canın biterse kayıt silinir ve oyun hikâyeden, en baştan başlar.

## Klasörler
```
Assets/_Proje/
  Scripts/Core      oyun akışı, kayıt, ayarlar, eşyalar, sesler
  Scripts/Player    oyuncu ve tuşlar
  Scripts/Monster   canavar yapay zekâsı, görünüşü, jumpscare
  Scripts/World     erzak, onarım noktaları, tuzaklar, dükkân
  Scripts/UI        menüler, hikâye, ekran bilgileri, dükkân penceresi
  Scripts/Editor    sahneyi kuran araç (korkuOyn menüsü)
  Resources/Audio   ses dosyaları (.wav)
  Resources/Gorsel  jumpscare yüzü
  Resources/Hikaye  giriş hikâyesi
tools/              sesleri ve yüz resmini üreten Python betikleri
docs/               oyun fikri ve notlar
```

Ayarların çoğu (hızlar, fiyatlar, gerekenler, sis, ışık) sahnedeki
nesneleri seçip **Inspector**'dan değiştirilebilir.
