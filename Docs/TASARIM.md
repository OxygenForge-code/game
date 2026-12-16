# Tasarım Dokümanı — Verdant Hollow

## 1. Hedef

Gerçekçiliği bozmadan, küçük ama tamamlanmış bir hayatta kalma deneyimi.
Kural: **oyundaki her baskı, gerçek dünyada karşılığı olan bir şeyden gelir.**
Sihir, canavar, seviye atlama, sayısal hasar yok.

Tasarım kısıtları:

- Tek bir vadi, yaklaşık 800 m × 800 m, yürüyerek 10 dakikada bir uçtan diğerine.
- Düşman yok; tehlike çevre koşulları.
- Öğrenme eğrisi envanterde değil, bilgide: hangi mantar yenir, su nasıl içilir, ateş nasıl yanar.
- Tüm içerik koddan üretilir; projede tek bir ikili asset yok.

## 2. Dünya üretimi

| Parametre | Değer | Nerede |
|---|---|---|
| Harita boyu | 800 m | `WorldBuilder.Build` |
| Arazi ızgarası | 384 × 384 (2.08 m hücre) | `HeightField` |
| Çarpışma ızgarası | 192 × 192 (yarı çözünürlük) | `WorldBuilder.BuildCollisionMesh` |
| Nehir | `x = 44·sin(0.0072z) + 17·sin(0.0205z+1.3) − 30` | `HeightField.RiverCenterX` |
| Nehir yatağı | −0.95 m ± 0.55 gürültü, su seviyesi +0.6 m → 1.1–1.4 m derinlik | `RawHeight` |
| Çevre dağları | merkezden 0.58–0.98 yarıçapta 150 m'ye kadar yükselir | `RawHeight` |
| Kamp terası | kamp merkezine 9 m içinde tam düz, 30 m'de doğal hâline döner | `HeightAt` |
| Ağaç | 1500 (orman yoğunluğu gürültüsüne göre) | `Scatter.Build` |
| Kaya / ot öbeği | 320 / 7200 | `Scatter.Build` |
| Toplanabilir nesne | ~230 adet (çalı, mantar, yosun, eğrelti, dal, taş, kütük) | `Scatter.SpawnForage` |

Arazi albedo ve normal map 1024², detay dokusu 512² olarak açılışta pişirilir.
Normal map, yükseklik alanının Sobel türevinden üretilir; böylece görünen kabartma
gerçek geometriyle tutarlıdır.

## 3. Atmosfer

```
güneş yüksekliği = asin( sin δ sin φ + cos δ cos φ cos H )
δ = 23.44° · sin(2π (284 + 172)/365)      φ = 46.5°      H = (saat − 12) · 15°
```

21 Haziran, 46.5° kuzey: doğuş 05:00, tepe 12:00'de 67°, batış 19:00.
Işık rengi ufukta (1.0, 0.52, 0.28) → 30° üstünde (1.0, 0.96, 0.90) arasında geçer.
Ortam ışığı gündüz/gece arasında, sis yoğunluğu nem + yağmur + gece ile artar.

Hava durumu bir Markov zinciri: Açık → Bulutlu → Kapalı → Yağmur → Fırtına, ayrıca Sis.
Her 2–6 dakikada bir durum değişir, hedefler yumuşak geçişle takip edilir.

Sıcaklık:

```
T = 15.5 + 7.5·sin((saat − 9)/24·2π) − 0.0062·rakım − 4.2·yağmur − 2.4·rüzgâr − 1.2·bulutluluk
```

## 4. Fizyoloji (gerçek birimler)

Vücut üç durum değişkeniyle modellenir: **enerji (kcal)**, **su (litre)**,
**çekirdek sıcaklık (°C)**. Açlık/susuzluk/üşüme bunların türevidir, kendileri bir bar değil.

### Enerji

| Etkinlik | kcal/saat |
|---|---|
| Dinlenme (bazal) | 71 |
| Yürüme | +150 |
| Koşma | +600 |
| Suda yürüme | +250 |
| Titreme (36,2 °C altı) | +260 |

Tank 2.600 kcal, başlangıç 2.100 kcal. Bir porsiyon: alabalık 550, porçini 90,
yemlik 45, yaban mersini 45 kcal. Günlük ihtiyaç ~2.500–3.000 kcal → 6–8 öğün.

### Su

| Kaynak | ml/saat |
|---|---|
| Bazal | 55 |
| Koşma | +450 |
| Yürüme | +140 |
| Suda yürüme | +120 |
| Hava > 18 °C | +32 / derece |
| Ateş | +280 |
| Titreme | +60 |

Tampon 2,6 L. Kaynatılmış su 0,55 L, çiğ dere suyu 0,50 L.

### Çekirdek sıcaklık

```
etkin = hava − 2.6·rüzgâr − 7·ıslaklık − 12·(suda) + 16·ateş + 5·meşale + 2.5·güneş + kas ısısı
kas ısısı = 6 (koşarken) / 3.5 (yürürken) / 0 (dururken)
hedef = 37 − (13 − etkin)·0.14     (etkin < 13 ise)
      = 37 + (etkin − 28)·0.10     (etkin > 28 ise)
çekirdek → hedef, 0.32 °C/saat hızla
```

| Sıcaklık | Etki |
|---|---|
| 36,2 °C altı | Titreme, +260 kcal/saat, yavaşlama |
| 35 °C altı | Hipotermi: hız ×0,60, stamina toparlanması ×0,25 |
| 33 °C altı | Sağlık −(33 − T)·1.4 /saat |
| 38,2 °C üstü | Isı yorgunluğu: stamina ×0,60 |
| 40 °C üstü | Sağlık −(T − 40)·2 /saat |

Doğrulama (simülasyon): 6 °C gece, rüzgâr 0,5, ateşsiz 8 saat → 35,4 °C (COLD).
Aynı gece ateş başında → 36,6 °C. Islak + rüzgârlı gecede 4 saat → 35,7 °C.

### Bozulma

Raf ömrü 15 °C'de tanımlıdır; sıcaklıkla ölçeklenir (`Lerp(0.55, 1.7)` 2–28 °C arası).

| Yiyecek | Raf ömrü (15 °C) | 18 °C'de gerçek |
|---|---|---|
| Çiğ alabalık | 5 saat | ~4 saat |
| Pişmiş alabalık | 18 saat | ~14 saat |
| Yemlik / porçini | 18 saat | ~14 saat |
| Yaban mersini | 30 saat | ~24 saat |
| Kaynatılmış su | 60 saat | ~48 saat |

Bozulmuş yemek: kalorinin %40'ı, risk +0,55 (tavan 0,90).

## 5. Envanter, üretim, araçlar

24 kg taşıma sınırı; yük hızı %22'ye kadar düşürür ve hayvanlara duyulma mesafesini
%35 artırır. Her yığın kendi yaşını taşır, `G` ile atılır.

| Sonuç | Girdi |
|---|---|
| Çıra ×2 | Kabuk ×1 |
| İp ×1 | Kabuk ×2 |
| Meşale | Dal + Kabuk + Çıra |
| Balık mızrağı | Dal + Çakmaktaşı + İp |
| Yosun lapası | Yosun ×2 + İp |

Meşale 1 oyun saati yanar, sonra kül olur. Ateş: çiğ alabalık → pişmiş, dere suyu → kaynamış.
Yağmurda odun 2,2 katı hızla tükenir.

### Hayvan algısı

```
gürültü = koşma 30 / yürüme 15 / çömelme 6 metre
        × (1 + yük·0.35)      // dolu çanta
        × (1 − rüzgâr·0.30)   // rüzgâr sesi maskeler
koku    = 26 metre, eğer hayvan rüzgâr altındaysa (nokta çarpımı > 0.35)
algı    = max(gürültü, koku)
```

Geyik ve karga şafak (07:00) ve alacakaranlık (19:00) tepelerinde aktiftir; öğlen
`ActivityFactor < 0.35` olunca yatarlar ve izlemek kolaylaşır.

## 6. Görev akışı (yemin)

1. **Sinyal ateşi** — kamptan 117 m, 33 m yukarıda bir sırt düzlüğü. Çıra + çakmaktaşı gerekir.
2. **Geçit** — kamptan ~30 m, nehir ortasında. 6 taş + 4 kütük. Kuru geçit + çarpışma kutusu.
3. **Günlük** — 5 tür. Bitkiler E ile, hayvanlar 16 m'den 1.8 saniye izlenerek.
4. **Tabela** — kamptan 185 m, kuzeydeki taş yığını. Tabela kampta, çantada taşınır.

## 7. Kod haritası

| Dosya | Sorumluluk |
|---|---|
| `Core/HeightField.cs` | Yükseklik alanı, nehir, eğim, normal |
| `Core/MeshBuilder.cs` | Üçgen çorbası inşaatçısı (silindir, blob, kutu) |
| `Core/ProcMesh.cs` | Ağaç, kaya, ot, mantar, eşyalar |
| `Core/ProcTexture.cs` | Albedo, normal, kabuk, taş, detay dokuları |
| `World/WorldBuilder.cs` | Dünyayı kuran tek giriş noktası |
| `World/Atmosphere.cs` | Zaman, güneş, hava, sıcaklık, rüzgâr yönü, gece adaptasyonu |
| `World/Shelter.cs` | Lean-to: yağmur/rüzgâr koruması, ateşsiz uyku |
| `Player/PlayerController.cs` | Karakter kontrolü, stamina, ayak sesi |
| `Player/PlayerVitals.cs` | kcal, litre, çekirdek sıcaklık, hastalık, sakatlık, ölüm |
| `UI/Hud.cs` | Pusula, göstergeler, günlük, üretim, duraklatma |
| `Audio/Sound.cs` | Rüzgâr, yağmur, ayak sesi, kuş, gök gürültüsü sentezi |

## 8. Barınak, sakatlık, tütsüleme

### Barınak (lean-to)

Kampın 6 m doğusunda çökmüş iskelet. Maliyet: 6 dal + 4 kabuk + 2 kütük.
Etkileri (yarıçap 2,7 m, yükseklik 2,6 m):

| Etki | Değer |
|---|---|
| Yağmurla ıslanma | ×0,15 |
| Rüzgâr üşütmesi | ×0,35 |
| Ateşsiz uyuma | izinli |
| Yağmurda ateş tüketimi | ceza yok |

### Sakatlık

| Düşüş | Sonuç |
|---|---|
| < 3,4 m | yok |
| 3,4–4,5 m | (düşüş − 3,4) × 7 hasar |
| > 4,5 m | + burkulma, 10–16 oyun saati, hız ×0,78, stamina ×0,85 |
| > 7 m | + kanama, saatte 0,8 sağlık kaybı, pansuman gerekir |

Pansuman (yosun ×2 + ip) kanamayı durdurur ve ateşi keser.

### Tütsüleme

Ateşe 2 çiğ alabalık asılır; ateş yanarken 3 oyun saati sonra 2 tütsülenmiş alabalık olur.
Tütsülenmiş: 620 kcal, 72 saat raf ömrü (pişmiş 18 saat, çiğ 5 saat).

## 9. Genişletme fikirleri (gerçekçiliği bozmadan)

- **Barınak inşası**: kütük + yaprak ile yağmurdan korunma; ıslaklık artışını durdurur.
- **İz takibi**: karda/çamurda ayak izi, geyik rotalarını öğrenme.
- **Kurutma**: ateş yanında ıslak giysi kurutma, hipotermi çemberini kırmak için tek yol.
- **Tuzak**: tavşan kapanı; yeni bir protein kaynağı ama yine gerçekçi.
- **Hava tahmini**: bulut yönüne bakarak ertesi günü okuma (günlükte ipuçları).
- **Korucu defteri**: vadiye dair notlar; oyunun "hikâye" katmanı tamamen yazılı metin.
