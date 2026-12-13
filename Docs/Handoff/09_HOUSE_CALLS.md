# House Calls · 0.12 · Hazırlıq və qəbul

## Başlanğıc

5edc589 versiyasında dörd rol və kənd var. Aktiv sifariş, maşınla daşınma və dəfn yoxdur. Səkkiz kottec tək blokdur. [İlk sifarişin dizaynı](../SIFARIS_IDEYASI.md) bələdçidir. Köhnə Odd Jobs, kassalar, kubok və digər ayrı mini oyunları geri qaytarma. Hər seçimin nəticəsi eyni mərhumla bağlı olsun.

## Tətbiq promptları

1. **Sifariş.** $riverhill-house-calls ilə gecə növbəsi yarat. İki zəngdən birini seç. Hər ünvanın qiymətini, riski və mərhumun vərdişini əvvəlcədən göstər. Eyni ünvanla eyni xasiyyəti dalbadal vermə. Gecə bitəndə hesabı çıxar və yeni gecəyə davam et. Sifariş sayına son hədd qoyma.
2. **Komanda.** Sürücü, izçi, daşıyıcı və mərasimçi üçün həm öz üstünlüyünü, həm də dostu xilas etmək imkanı qur. Əşyadan istifadə, tutma, xərək, kəmər, hərəkətli maşın, kilsədə son arzu və qəbirdə iki qayış bir-birinə bağlı olsun. Səhvdən sonra həmin işi düzəltmək mümkün olsun. Tək adam ilişib qalmasın.
3. **Səhnə.** $riverhill-props ilə real ölçüdə ev interyerləri, peşə atributları, təkərli xərək və dəfn avadanlığı hazırla. Korpus, təkər, qapaq, tutacaq və əllər eyni koordinatlarda hərəkət etsin. Ekranın ortasını açıq saxla. Hər dəfə yalnız yaxın məqsədi və onun idarəsini göstər. İşıqla yanaşı yazı və səs də ver.
4. **Yoxlama.** Bir neçə gecəni ardıcıl bitir. Ən azı 10 000 təklif üzərində təkrar, əlçatmaz ünvan və səhv hesablamaları yoxla. Tək oyunçu və LAN prosesləri ilə yoxla. Səhnələşdirilmiş sınaqları real insan nəticələrindən ayır. Nəticəni və qalan məhdudiyyətləri qeyd et.

5. **İnterfeys.** Girişdə kəndi və fənərli işçini önə çıxar. Menyuda solda sadə mətn, lobbidə personajların yanında adlar və rolun real üstünlüyü görünsün. Blankda qiymət, xasiyyət, risk, birbaşa avadanlıq seçimi və klaviatura alternativləri olsun. Səhnənin ortasını açıq saxla. Növbəti addımı həmişə göstər. Tam sifariş Tab ilə açılsın.

## İşlər

- HC1 · Sonsuz ardıcıllıq, qiymət, təkrar gəlir mühafizəsi.
- HC2 · Fiziki yol, evdən çıxarma, kilsə və qəbir. Eyni vaxtda bir sifariş.
- HC3 · Blender mənbələri, hərəkətlər və vizual sınaq.
- HC4 · Windows QA, GitHub mənbələri, müqayisə və paket.


## Tətbiq

- `Core/Dispatch.cs` eyni toxum və sıra nömrəsindən iki təklif hazırlayır. Son ünvanı, peşəni və qəbri hər iki təklifdən çıxarır. Çətinlik dörd pillədə dayanır. Kombinasiyalar sonradan qayıda bilir.
- `CallOrders.cs` oyunçunun kimliyini, məsafəsini, görünüş xəttini, sifariş və mərhələni yoxlayır. `CallSimulation.cs` marşrutu, tutma anını, xərəyi və qazıntını hostda hesablayır. `CallStage.cs` bu vəziyyəti Unity səhnəsinə tətbiq edir.
- `OrderBook.cs` və `CompanyYard.cs` blankları, hesabı, seçimləri və hədəfləri göstərir. `CallsExercise.cs` yalnız QA paketinə düşür.
- Kilsədə vağzal rəisi, soprano və skripkaçı melodiya istəyir. Qapıçı ilə saat ustası vaxtı yoxlayır. Çilingər və illüziyaçı yaddaşı sınayır. Fotoqraf komanda pozaları istəyir.
- Xəritə və siluetlər əvvəlki kəndin üzərində qurulub. Əsas ünsürlər yeni Blender modelləridir. Kənd sabitdir. Sürüşdə dönmə və parklanma avtomatikdir. Real foto çəkilmir. Sifariş sözləri ekrandan oxunur. Ailə səsləri, tam sərbəst sükan, yeni kəndlərin generasiyası və yarımçıq reysin diskdən bərpası bu sınaqda yoxdur.
- `Tools/Gameplay/NightCrew.json` ölçüləri və üçbucaq sayını saxlayır. `Tools/World/verify.py` qapıları, hər iki tərəfdə məktub və şəxsi əşya mövqelərini, maşın yollarını və dəfn keçidlərini yoxlayır.
