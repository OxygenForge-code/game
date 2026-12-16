# Verdant Hollow — The Warden's Vow

Sıfırdan yazılmış, gerçekçi bir birinci şahıs hayatta kalma / doğa korucusu oyunu.
Unity 2022.3 LTS (veya Unity 6) ile açılır, **hiçbir hazır asset, model, ses veya sahne dosyası
kullanmaz**: arazi, ağaçlar, taşlar, otlar, gökyüzü, sesler ve arayüz çalışma anında koddan üretilir.

---

## 1. Önce durum tespiti (dürüst olmak gerekirse)

İstediğiniz "Elderglen: The Verdant Oath" adlı oyunu indirip Unity'ye aktarma adımı **teknik olarak
mümkün değil**, üç ayrı sebeple:

1. **Böyle bir oyun yok.** Steam arama API'si 0 sonuç, itch.io 0 sonuç, GOG 0 sonuç, Wikipedia 0 sonuç
   döndürüyor. ("Elderglen Chronicles" gibi benzer isimler var ama "The Verdant Oath" diye bir yapım yok.)
2. **Yayınlanmış bir oyun Unity projesi olarak dağıtılmaz.** Steam/itch'ten inen şey derlenmiş bir
   çalıştırılabilir dosyadır; içindeki C# kodları, sahne dosyaları ve materyaller yoktur. Unity'ye
   "import" edilecek bir proje klasörü yoktur.
3. **Bu ortamda Unity Editor yok ve kurulamaz.** Unity lisans/aktivasyon ve GUI ister; buradaki
   konteyner başsız (headless) bir Linux kutusu.

Bu yüzden ikinci en iyi şeyi yaptım: **aynı türden, kendi oyunumuzu sıfırdan ürettim.**
İsim ve tema sizin istediğiniz yerden geliyor (yeşil vadi + yemin), geri kalan her şey özgün.
Gerçekçilik korunarak: sihir yok, uçan yaratık yok, "mana" yok. Sadece hava, su, ateş, açlık ve mesafe.

---

## 2. Oyun nedir?

**Verdant Hollow — The Warden's Vow.** Bir vadinin son korucusu olarak kampa uyanıyorsunuz.
Vadiye verdiğiniz yemin yarım kalmış; dört küçük, fiziksel iş var:

| # | Görev | Nasıl |
|---|-------|-------|
| 1 | Sırttaki işaret ateşini yak | Çıra + çakmaktaşı ile ocakta ateş yak |
| 2 | Nehir geçidini onar | 6 taş + 4 kütük taşı, kuru bir geçit kur |
| 3 | Günlüğe 5 tür yaz | Bitkileri incele/topla, hayvanları 2 saniye izle |
| 4 | Kuzey taş yığınına korucu tabelasını dik | Tabela kampta, çantada taşınır |

Dördü bitince yemin tamamlanır ve kapanış ekranı gelir. Baskı yok, süre yok, düşman yok.
Baskıyı vadi kuruyor: soğuk, ıslaklık, açlık ve karanlık.

Yanında dört sessiz sistem daha var:

- **Barınak**: kampın yanındaki çökmüş lean-to iskeletini 6 dal + 4 kabuk + 2 kütükle
  kurarsınız. Altında yağmur sizi ıslatmaz, rüzgâr kesilir, ateşsiz uyuyabilirsiniz.
- **Sakatlanma**: 3,4 m'den yüksek düşüş hasar verir; 4,5 m'den sonrası burkulma
  (10–16 saat %22 yavaşlık), 7 m'den sonrası kanama (pansuman gerekir).
- **Tütsüleme**: ateşe 2 çiğ alabalık asarsınız, 3 oyun saati sonra tütsülenmiş olur —
  72 saat dayanır, çiğ et 4 saatte bozulurken.
- **Pansuman**: yosun + ip ile lapası; kanamayı durdurur, ateşi keser.

### Gerçekçilik omurgası

Her sayı gerçek bir birimde: enerji **kcal**, su **litre**, vücut sıcaklığı **°C**.

- **Güneş gerçek yolda hareket eder.** 46.5° kuzey enlemi, 21 Haziran: doğuş 05:00,
  12:00'de 67° tepe, batış 19:00. Gölge, alacakaranlık ve gün uzunluğu bundan çıkar.
- **Metabolizma**: dinlenmede 71 kcal/saat, yürürken +150, koşarken +600 kcal/saat.
  Günlük ~2.500–3.000 kcal yakarsınız; bir alabalık 550 kcal. Günde 6–8 öğün yemek
  gerçekçi olan budur.
- **Su**: taban kayıp 55 ml/saat, koşarken +450 ml/saat, sıcakta ve ateşte daha fazla.
  Vücut tamponu 2,6 litre; susuzluk 8–10 saatte kritik olur.
- **Çekirdek sıcaklık**: 37 °C. Hava sıcaklığı, rüzgâr, ıslak giysi (yedi dereceye kadar
  kayıp), suda yürüme (on iki derece), ateş (+16) ve güneş (+2,5) ile dengelenir.
  Yürürken kaslarınız sizi ısıtır (+3,5), dururken ısıtmaz.
  - 36,2 °C altı: üşüme, titreme → ekstra kalori yakımı
  - 35 °C altı: hipotermi → %40 yavaşlama, stamina toparlanması dibe vurur
  - 33 °C altı: sağlık düşmeye başlar
  - Islak + rüzgârlı gecede ateşsiz kalmak sizi sabaha 35 °C'de bulur. Ateş bunu çözer.
- **Islaklık**: yağmurda artar, suda yürürken hızla artar, ateş ve meşale başında kurur.
  Islak giysi yalıtımı %55'e kadar kaybeder.
- **Su içmek öldürebilir.** Dereden doldurduğunuz su %32 ihtimalle hasta eder;
  bir dakika kaynatmak sıfırlar. Kamp ateşinde kaynatırsınız.
- **Yiyecek bozulur.** Çiğ alabalık 18 °C'de 4 saatte, 5 °C'de 9 saatte bozulur
  (raf ömrü sıcaklıkla ölçeklenir). Bozulmuş yemek %90 ihtimalle ateş çıkarır ve
  kalorisinin %60'ını kaybeder. Her yığın kendi yaşını taşır.
- **Mantar toplamak kumar.** *Cantharellus cibarius* (yemlik) güvenli;
  *Hygrophoropsis aurantiaca* (yalancı yemlik) %85 ihtimalle hasta eder. Günlükte farkı yazılı.
- **Ağırlık gerçek**: 24 kg üstü taşımak hızınızı düşürür, dolu çanta ayrıca **gürültülüdür**
  (hayvanlar sizi %35 daha uzaktan duyar).
- **Hayvanlar sizi duyar ve kokunuzu alır.** Koşarken 30 m, yürürken 15 m, çömelirken 6 m.
  Rüzgâr sesi maskeler; ama hayvan sizin **rüzgâr altınızdaysa** kokunuzu 26 m'den alır.
  Geyik ve karga şafak/alacakaranlık hayvanıdır: öğlen yatarlar, izlemesi kolaydır.
- **Meşale yanar ve biter.** Bir oyun saati ışık verir, sonra kül olur. Gece gözünüz
  karanlığa ~50 oyun dakikasında alışır; o yüzden gece ilk dakikalar gerçekten karanlıktır.
- **Hızlar gerçek**: yürüme 1,5 m/s (5,4 km/s), koşma 3,4 m/s, çömelme 0,95 m/s,
  suda 0,6 katı. Koşu stamina bütçesi ~22 saniye.
- **Yağmur ateşi yer.** Yağmurda odun 2,5 katı hızla tükenir; barınak altındaki ateş muaf.
- **Barınak gerçekten korur**: bir saatlik yağmurda dışarıda ıslaklık 0,72'ye çıkarken
  lean-to altında 0,00 kalır.
- **Düşüş gerçekten acıtır**: 2,5 m hiçbir şey; 5,2 m → 13 hasar + burkulma; 8 m → kanama.
- **Tütsüleme bozulmayı yener**: 18 °C'de 24 saat sonra pişmiş alabalık bozulur,
  tütsülenmiş olan sağlam kalır.

---

## 3. Nasıl açılır (kendi bilgisayarınızda)

1. **Unity Hub** kurun, **Unity 2022.3 LTS** (veya Unity 6) sürümünü ekleyin.
2. Hub → `Add` → `Add project from disk` → bu klasörü seçin.
3. Proje açılınca **Play**'e basın. Hepsi bu.

Sahne dosyası gerekmiyor: `GameBootstrap` oyun açılır açılmaz dünyayı kurar.
İlk Play'de arazi, doku ve mesh üretimi **~5–10 saniye** sürer (tek seferlik).

Kalıcı bir sahne isterseniz: menü `Verdant Hollow → Create Playable Scene`.

**EXE üretmek** için: menü `Verdant Hollow → Build Windows (x64)`
(veya GitHub Actions ile, depoda hazır iş akışı var). Ayrıntılar: [`Docs/KURULUM.md`](Docs/KURULUM.md).

---

## 4. Kontroller

| Tuş | İşlev |
|-----|-------|
| `W A S D` | Yürü |
| `Shift` | Koş (stamina harcar) |
| `Ctrl` | Çömel (yavaş, sessiz, balık tutarken avantaj) |
| `Space` | Zıpla (küçük) |
| `E` | Kullan / topla / ateşe odun at / su doldur |
| `Q` | Seçili yiyecek/içeceği tüket (spoiled uyarısına dikkat) |
| `G` | Seçili eşyayı at |
| `F` | Meşaleyi yak/söndür (meşale seçiliyken) |
| `R` | Mızrakla balık tut (suya bakarken, kıpırdamadan) |
| `Z` | Ateş yanındayken uyu (sabaha kadar) |
| `1–9` / tekerlek | Sıcak çubuk |
| `Tab` | Saha günlüğü (görevler + türler) |
| `C` | Üretim menüsü |
| `F5` / `F9` | Kaydet / yükle |
| `Esc` | Duraklat, hassasiyet, kaydet, çık |

---

## 5. Teknik yapı

```
Assets/
  Scripts/
    Core/      Noise, HeightField, MeshBuilder, ProcMesh, ProcTexture, Mats, Game, GameDirector, GameBootstrap
    World/     Valley, WorldBuilder, Scatter, Atmosphere, RainFx, Campfire, Forageable, Sites, Shelter
    Player/    PlayerController, PlayerVitals, PlayerInteractor
    Systems/   Items, Inventory, Interaction, Quests, Wildlife, SaveSystem
    UI/        Hud
    Audio/     Sound
  Resources/Shaders/   VerdantLit, VerdantTerrain, VerdantFoliage, VerdantWater, VerdantRain, VerdantFlame
  Editor/    VerdantTools (sahne), BuildScript (exe üretimi)
```

Öne çıkanlar:

- **Arazi**: 800 m × 800 m, 384×384 ızgara (148k tepe noktası), değer gürültüsü + nehir oyuntusu +
  çevre dağları. Albedo ve normal map, yükseklik alanından 1024² olarak pişirilir.
- **Bitki örtüsü**: 1500 ağaç, 320 kaya, 7200 ot öbeği tek tek mesh'e birleştirilir → birkaç draw call.
- **Ses**: tamamı sentezlenir (filtrelenmiş gürültü = rüzgâr/yağmur, geçici sinyaller = ayak sesi,
  sinüs taramaları = kuş). Ses dosyası yok.
- **Arayüz**: IMGUI, tek bir beyaz doku ile çizilir. Canvas, font, sprite yok.
- **Kayıt**: `Application.persistentDataPath/verdant_hollow_save.json`.
- **Shader'lar** `Resources/Shaders` altında; böylece build'e de dahil olurlar ve `Shader.Find`
  çalışır.

### Doğrulama durumu

Bu proje Unity Editor olmayan bir ortamda yazıldı. Yapılanlar:

- Tüm C# kodu (runtime + editor) **Roslyn ile derlendi**, sıfır hata/uyarı.
- Dünya üretimi sayısal olarak test edildi: yükseklik aralığı −0.8…180 m, kamp eğimi 0.00,
  nehir derinliği 1.1–1.4 m (geçilebilir), görev noktaları kamptan 117 m ve 185 m,
  güneş yükseklikleri gerçekçi (12:00 → 67°).
- Fizyoloji **24 oyun saati boyunca simüle edildi** (kafa kafaya, Unity'siz):
  yürüyerek 14 saatte 2.100 kcal ve 2,2 L su tüketimi, gece ateşsiz 8 saatte çekirdek
  sıcaklık 35,4 °C (hipotermi), aynı gece ateş başında 36,6 °C, ıslak-rüzgârlı gecede
  4 saatte 35,7 °C, çiğ alabalık 18 °C'de 4 saatte bozulma, meşale 1,00 oyun saati,
  geyik algı yarıçapı rüzgâr yönüne göre 14 m ↔ 26 m.
- Barınak, sakatlanma ve tütsüleme de simülasyonda doğrulandı:
  yağmurda içeride 0,00 / dışarıda 0,72 ıslaklık; 5,2 m düşüş → burkulma (hız ×0,78);
  8 m düşüş → kanama, pansumanla duruyor; 2 alabalık 3 saatte tütsüleniyor ve
  18 °C'de 24 saat bozulmuyor.

Yapılamayan: Unity'de gerçek Play testi. İlk açılışta görsel ince ayar (ışık yoğunluğu, sis
yoğunluğu, ot yoğunluğu) isteyebilirsiniz; hepsi tek tek sabitlerden ayarlanır:
`Atmosphere.ApplyLighting`, `Scatter.Build`, `Mats.Init`.

---

## 6. GitHub

Depo: `OxygenForge-code/game` (dal: `main`).

- Kaynak proje `main`'de; derlenmiş oyun **Releases** veya Actions artifact olarak çıkar.
- Windows/Linux exe: `.github/workflows/unity-build.yml` (game-ci). Tek gereken
  `UNITY_LICENSE` secret'ı. Adımlar: [`Docs/KURULUM.md`](Docs/KURULUM.md).
- Yerel tek tık: `Verdant Hollow → Build Windows (x64)`.

## 7. Lisans

Özgün çalışma, MIT. `LICENSE` dosyasına bakın.
