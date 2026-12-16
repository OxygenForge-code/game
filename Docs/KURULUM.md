# Kurulum, Çalıştırma ve EXE Üretimi

## 1. Projeyi açmak (editörde oynamak)

1. **Unity Hub** → `Add` → `Add project from disk` → bu klasör.
2. **Unity 2022.3 LTS** (Unity 6 de olur) ile açın.
3. **Play**. Dünya ilk açılışta ~5–10 saniyede kurulur.

Sahne dosyası şart değil: `GameBootstrap` oyunu kendisi kurar.
Kalıcı sahne isterseniz menüden `Verdant Hollow → Create Playable Scene`.

## 2. EXE üretmek — üç yol

Bu depoda **derlenmiş exe yok**, çünkü exe'yi üreten şey Unity'nin kendisidir ve
bu proje Unity'nin kurulu olmadığı bir ortamda yazıldı. Üç yol var, hepsi tek tık:

### Yol A — Kendi bilgisayarınızda (en hızlı, 2 dakika)

1. Projeyi Unity ile açın.
2. Menü: **Verdant Hollow → Build Windows (x64)**
3. Çıktı: `Builds/Windows/VerdantHollow.exe` (+ `VerdantHollow_Data` klasörü).
   Linux için `Build Windows (x64)` yerine `Build Linux (x64)`, macOS için `Build macOS`.

Bu menü öğeleri `Assets/Editor/BuildScript.cs` içinde; istediğiniz gibi değiştirebilirsiniz.

### Yol B — GitHub Actions (exe'yi GitHub üretsin)

Depoda hazır bir iş akışı var: `.github/workflows/unity-build.yml`.
Unity'yi kurar, Windows ve Linux sürümlerini derler, artifact olarak yükler.

Tek gereken **lisans**. Ücretsiz Unity Personal lisansı yeterlidir:

1. game-ci belgelerini izleyerek `.ulf` lisans dosyanızı alın:
   <https://game.ci/docs/github/activation>
2. GitHub deposunda `Settings → Secrets and variables → Actions`:
   - `UNITY_LICENSE` = `.ulf` dosyasının içeriği
   - (alternatif olarak `UNITY_EMAIL`, `UNITY_PASSWORD`, `UNITY_SERIAL`)
3. `Actions` sekmesi → **Build standalone** → `Run workflow`.
4. Bitince `VerdantHollow-Windows` / `VerdantHollow-Linux` artifact'larını indirin.
   `v0.1.0` gibi bir tag atarsanız exe'ler otomatik olarak **Release**'e eklenir.

### Yol C — Kendi sunucunuzda / CI'da komut satırıyla

```bash
Unity -batchmode -quit -projectPath . \
  -executeMethod VerdantHollow.EditorTools.BuildScript.BuildWindowsCI
```

## 3. "Exe'yi repoya koy" konusunda dürüst not

Exe'yi **git'e commit etmedim**, çünkü:

- Burada Unity yok, dolayısıyla üretilecek gerçek bir exe de yok. Sahte/boş bir dosya koymak
  işe yaramaz.
- Derlenmiş bir Unity oyunu 100–300 MB tutar; her commit'te depoyu şişirir. Doğru yer
  **GitHub Releases** (Yol B'de otomatik) veya Git LFS.

Yani: `main`'e giren şey **kaynak proje**; exe ise Actions artifact'ı veya Release varlığı olarak
çıkıyor. İsterseniz `.gitattributes` + Git LFS ile exe'yi de depoya koyabiliriz, söyleyin.

## 4. GitHub deposu

- Depo: `OxygenForge-code/game`
- Varsayılan dal: `main`
- İş akışı: `main` korumalı kabul edilir; geliştirme dallarında çalışıp PR ile birleştirin.

## 5. İlk 10 dakika (oyun içi)

| Ne | Nerede |
|---|---|
| Çakmaktaşı + çıra | Sırt çantanızda (başlangıç kiti) |
| Kamp ateşi | Kampın ortasında, taş halka |
| Barınak iskeleti | Kampın 6 m doğusunda, çökmüş hâlde |
| Tabela | Barınağın altında, almayı unutmayın |
| Su | Nehir, kamptan ~25 m batıda; `E` ile matarayı doldurun |
| Balık | Nehirde, mızrak yapıp `R` ile |

İlk hedef: ateşi yak → su kaynat → iki alabalık tütsüle → barınağı kur.
Gece ateşsiz kalmak sizi sabaha hipotermiyle çıkarır.
