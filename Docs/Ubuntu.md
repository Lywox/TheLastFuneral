# Ubuntu x86-64 ilə LAN oyununa qoşulmaq

## Windows playtest buraxılışı ilə oynamaq

Windows hostu README-dəki v0.1.0-test versiyasından istifadə edirsə, Ubuntu-da həmin versiyanı Wine ilə sınayın. Unity Editor lazım deyil. Layihənin əsas qovluğunda terminal açın.

```bash
sudo apt update
sudo apt install curl unzip wine wine64
bash Tools/Ubuntu/play.sh
```

Skripti adi istifadəçi kimi başladın. İlk açılışda skript GitHub-dan Windows arxivini endirir, SHA-256 cəmini yoxlayır və oyunu ayrıca Wine mühitində Direct3D 11 ilə açır. Fayllar standart olaraq ~/.local/share/the-last-funeral qovluğunda qalır. Sonrakı açılışlar üçün yalnız son əmri təkrarlayın. Wine uyğunluğu videokart və sürücüdən asılıdır.

## Linux versiyasını yığmaq

1. Windows və Ubuntu oyunçuları üçün eyni commit-dən istifadə edin. Unity Hub vasitəsilə Unity 6000.3.5f2 quraşdırın. Linux Build Support (Mono) ayrıca göstərilirsə, onu seçin.
2. Layihəni açın. Paketlər yükləndikdən sonra File → Build Profiles bölməsində Linux platformasını və Player rejimini seçin. Lazım gəlsə Switch Platform düyməsini basın.
3. Funeral → Build Linux x86_64 seçin. Windows üçün eyni mənbədən Funeral → Build Windows istifadə edin. Linux oyunçusuna Builds/Linux qovluğunu bütün faylları ilə birlikdə verin.
4. Ubuntu-da həmin qovluqda terminal açın.

```bash
chmod +x TheLastFuneral.x86_64
./TheLastFuneral.x86_64
```

## Bağlantını yoxlamaq

- Hər iki cihaz eyni etibarlı yerli şəbəkədə olmalıdır. Windows-da Host a shift seçin. ipconfig əmrindən aktiv Wi-Fi və ya Ethernet bağlantısının IPv4 ünvanını götürün.
- Ubuntu-da ünvan sahəsinə hostun IPv4 ünvanını yazın və Join seçin. 127.0.0.1 yalnız eyni kompüter üçündür. Portu ünvana əlavə etməyin.
- Hər iki oyunçu fərqli rol seçsin. Host oyunu başlatsın. Ubuntu oyunçusunun hərəkətini və tabutu götürüb qoymasını hostun ekranında yoxlayın.
- Qoşulma alınmırsa, hostda boş yer olduğunu, qonaq Wi-Fi şəbəkəsinin cihazları ayırmadığını və Windows Firewall-un özəl şəbəkədə oyun üçün UDP 7777 trafikinə icazə verdiyini yoxlayın. Routerdə portu internetə açmağa ehtiyac yoxdur.

Wine ilə oyun, Linux build-i və iki cihaz arasında bağlantı hələ real oyun sınağı tələb edir.
