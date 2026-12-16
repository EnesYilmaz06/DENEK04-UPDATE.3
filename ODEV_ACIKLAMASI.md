# DENEK 04 — Can sistemi ve ses efektleri

Bu sürümde açık uçlu lazer PNG'si de Engel prefabına bağlanmıştır. Görsel ve çarpışma alanının bağlantısı `LAZER_NOTLARI.md` dosyasında açıklanır.

## Ödeve eklenenler

Oyun 3 canla başlar. Engel temasında bir can eksilir; ilk iki hasardan sonra oyun devam eder. Üçüncü geçerli hasar canı sıfıra indirir ve mevcut oyun sonu ekranını açar. Ekranın sol üstündeki `CAN: 3 / 3` göstergesi her can kaybında güncellenir; son can kırmızı görünür.

Hasar aldıktan sonra 1,2 saniyelik koruma vardır. Bu sırada karakterin saydamlığı değişerek koruma durumunu gösterir. Oyuncunun fizik çarpıştırıcısı açık kalır; böylece karakter zeminde durmaya ve para toplamaya devam eder. Temas edilen engel kaldırıldığı için aynı engel yeniden can götürmez.

Zıplama, para toplama, hasar, oyun sonu ve düğme tıklaması için toplam beş kısa WAV efekti eklenmiştir. Sesler bu proje için matematiksel olarak üretilmiştir; dışarıdan alınmış kayıt veya müzik örneği içermez.

## Kodlar ne yapıyor?

| Dosya | Görevi |
|---|---|
| `Assets/Scripts/PlayerLives.cs` | Can sayısını ve bir sonraki hasarın kabul edileceği zamanı tutar. |
| `Assets/Scripts/PlayerController.cs` | Zıplama, engel teması, can yazısı, hasar görünümü ve ölüm akışını yönetir. |
| `Assets/Scripts/GameAudio.cs` | Sesleri Resources klasöründen yükler ve tek bir AudioSource üzerinden çalar. |
| `Assets/Scripts/Coin.cs` | Para toplamada sayacı ve sesi tetikler; aynı paranın iki kez sayılmasını engeller. |
| `Assets/Scripts/GameOverManager.cs` | Mevcut yeniden başlatma düğmesini çalıştırır ve oyun hızını normale döndürür. |
| `Assets/Scripts/MainMenuController.cs` | Başla düğmesini sesle birlikte çalıştırır. |
| `Assets/Editor/AssignmentChecks.cs` | Unity Editor içindeki isteğe bağlı can/ses kontrol menüsüdür. |

### Can azaltma

`PlayerLives.TryTakeDamage()` önce canın bitip bitmediğini ve koruma süresini kontrol eder. Uygun bir temasta canı yalnızca bir azaltır. Temas kabul edilmediyse `false` döndürür; bu durumda hasar sesi ve can azalması tekrar tetiklenmez.

```csharp
if (IsDead || IsProtected(gameTime))
    return false;

CurrentLives--;
nextDamageTime = gameTime + ProtectionDuration;
return true;
```

Bu sınıf Unity nesnelerine bağlı değildir. Bu nedenle üç canın azalması, koruma sınırı ve yeniden başlatma gibi durumlar ayrı kontrol edilebilir. Karakter her yeni sahne yüklemesinde yeni bir `PlayerLives` nesnesi oluşturur.

### Sesleri çalma

`GameAudio`, Resources klasöründen `Jump`, `Coin`, `Hit`, `GameOver` ve `Click` kliplerini yükler. Örneğin başarılı zıplama `GameAudio.Instance.PlayJump()` çağrısını yapar. Sesler 2D olarak çalınır; kameraya olan mesafeden etkilenmez.

Ses kaynağı para nesnesinin üzerinde değildir. Böylece para nesnesi toplandıktan sonra silindiğinde ses kaynağı varlığını sürdürür. `PlayOneShot` mevcut klipleri durdurmadan yeni ses çalabilir. Kaynak, sahne geçişinde korunmak üzere `DontDestroyOnLoad` ile tutulur. [Unity PlayOneShot belgesi](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/AudioSource.PlayOneShot.html), [Unity DontDestroyOnLoad belgesi](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Object.DontDestroyOnLoad.html).

### Oyun sonu ve yeniden başlatma

Son can bittiğinde karakterin önceki düşme hareketi çalışır ve oyun sonu sesi çalınır. `WaitForSecondsRealtime(1.2f)` sonrasında oyun sonu yazısı ve yeniden başlatma düğmesi gösterilir; oyun zamanı durdurulur. Yeniden başlatma düğmesi zamanı `1` yapar ve oyun sahnesini yeniden açar. Böylece canlar 3'e, para sayacı sıfıra döner.

Normal oyun zamanına bağlı `WaitForSeconds`, `Time.timeScale = 0` olduğunda ilerlemez. Bu nedenle oyun sonu arayüzüne geçiş için gerçek zamana bağlı bekleme kullanılmıştır. [Unity zaman ölçeği belgesi](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Time-timeScale.html).

## Sahne bağlantıları

`SampleScene` içindeki Canvas'a `LivesCounter` adlı TextMeshPro nesnesi eklenmiştir. Karakterin `livesText` alanı bu nesneye bağlıdır. Mevcut para sayacı sağ üstte, can sayacı sol üsttedir. Mevcut oyun sonu ve yeniden başlatma bağlantıları korunmuştur. Ana menü sahnesi derleme listesinin başına alınmıştır.

## Hocaya kısa anlatım

> “Oyuna üç can sistemi ekledim. Engel temasını kontrol edip canı bir azaltıyorum; can sıfır olduğunda oyunu bitiriyorum. Aynı temasta bütün canların gitmemesi için 1,2 saniyelik koruma süresi kullanıyorum. TextMeshPro ile kalan canı ekranda gösteriyorum. Zıplama, para toplama, hasar, oyun sonu ve düğme işlemleri için AudioSource üzerinden ses efekti çalıyorum. Yeniden başlatmada can ve para bilgileri başlangıç değerlerine dönüyor.”

## Doğrulama durumu

Hazırlık sırasında C# sözdizimi, sahne nesne referansları, mevcut script GUID'lerinin korunması, ses kaynaklarının adları ve WAV biçimleri kontrol edilmiştir. Unity Editor bu ortamda bulunmadığından derleme, gerçek çarpışma, ekrandaki yerleşim ve duyulan sesler burada test edilmemiştir.

Unity'de Play kapalıyken **Tools → DENEK-04 → Can ve Ses Kontrolu** menüsü, can sınıfı ve içe aktarılan varlıklar üzerinde 16 kontrol çalıştırır. Bu menü bu ortamda çalıştırılmamıştır; kendi Unity kurulumunda çalıştırıldığında gerçek sonucu gösterir. Son olarak oyunu oynayarak üç can kaybını ve yeniden başlatmayı doğrula.
