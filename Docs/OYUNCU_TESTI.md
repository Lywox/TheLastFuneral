# The Last Funeral • Oyunçu təcrübəsi
## Odd Jobs 0.10.0 · 13 dekabr 2026

**İlk dəyişəcəyim şey komandanın bir-birinə ehtiyacıdır.** Dörd nəfərlik sınaqda iki iştirakçı fəsillərin nəticəsinə birbaşa təsir etmədən qələbəyə qədər gəldi. Üçüncü və dördüncü adamın oyunda qalmaq üçün səbəbi zəifdir. Yeni fəsillərin sayını artırmazdan əvvəl mövcud işləri dostların bir-birini güldürə və xilas edə biləcəyi vəziyyətlərə çevirmək daha vacibdir.

### Necə sınadım

- **Adi Windows oyunu.** Menyudan lobbi yaratdım, Bone Hunter seçdim, Play solo basdım, ilk səhnəni izlədim. Oyunu əvvəldən tanıdığım üçün bunu yeni oyunçularla kor sınaq saymıram. Avtomatlaşdırma pəncərəsi klik və kamera hərəkətini ötürdü. Klaviatura düymələrini uzun müddət basılı saxlaya bilmədi. Buradan klaviaturanın real oyunçuda işləmədiyi qənaətinə gəlmək olmaz. İlk dəfə lobbi açanda Windows şəbəkə icazəsi soruşdu. Bu, tək oynamaq üçün əlavə maneə yaradır.
- **Hərəkət ölçümü.** Aşağıdakı ayrıca sınaq klaviatura və siçan hadisələrini Unity-nin giriş sisteminə verir. Oyunçuya və rəqiblərə yer dəyişdirmə əmri vermir. Hədəf mövqelərini oxuduğuna görə təcrübəsiz insanın axtarış müddətini ölçmür.
- **Funksiya sınaqları.** Ssenariləşdirilmiş sessiyalarda məsafələr qısaldıldı. Dörd oyunçu bir Windows kompüterində ayrı proseslər idi. Qrup əyləncəsini, dostların öz aralarında danışığını, real şəbəkə gecikməsini və ya insanların neçə dəfə yenidən oynayacağını bu üsulla ölçmək olmur. [Texniki nəticələr](TEST_RESULTS.md)

### İlk dəqiqədə nə baş verir

| Oyun saatı | Gördüyüm | İstifadəçiyə təsiri |
|---|---|---|
| 21:59 | İlk nişan A, 9 m. Şübhə 0%. | Hədəf görünür, toru hansı məsafədən işlətmək aydın deyil. |
| 21:51 | Nişan C, 8 m. Önümdə A və B görünür. | Yaxınlıq dəyişəndə oyun başqa hədəf göstərir. A-nı seçdiyimi yadda saxlamır. |
| 21:46 | Şübhə 10%. | İlk tutmadan əvvəl cərimə gəldi. |
| 21:31 | Şübhə 20%. Qonaqların skelet gördüyü barədə yazı çıxdı. | Hansı skelet olduğunu və kimə tərəf qaçmalı olduğumu yazıdan anlamadım. |
| 20:13 | Şübhə 70%. Heç bir tutma yoxdur. | Hərəkətsiz oyunçu üçün 22 dəqiqəlik sayğac təhlükəni düzgün ifadə etmir. |
| 19:25 | Nəticə ekranında 155 saniyə, 100% şübhə, 0 səhv, F qiyməti. | Səhvin hansı davranış olduğunu öyrətmək əvəzinə “You had one job” yazılır. Lobbi seçdiyim rolu saxladı. |

Bu, hərəkətsiz qalma sınağıdır. Aktiv komandada eyni sürətlə məğlubiyyət gözləmək düzgün olmaz. Kodda qonağın gördüyü sərbəst skelet 10 xal, rəqs edən B 20 xal şübhə yarada bilir. Təkrar xəbər üçün fasilə 16 saniyədir. B kilsəyə tərəf gedə bildiyi üçün ilk məqsəddə təhlükə ilə nişan arasında fərq yaranır.

### Növbənin tempi

İki ayrı sınaqda Bone Hunter rolunu seçən test proqramı klaviatura və siçan hadisələrindən istifadə etdi. Xəritə, alət seçimi və kamera keçidi də yoxlanıldı. Ekrandakı işarələrin nə demək olduğunu öyrənməyə vaxt sərf etmədi. Qapıçıya qarşı atışda hədəf qapının mərkəzinə döndü. Süni zəka və insanın müqayisəli gücünə qiymət vermək üçün bu məlumat kifayət etmir.

| Mərhələnin sonu | A marşrutu, startdan keçən saniyə | B marşrutu, startdan keçən saniyə |
|---|---:|---:|
| Birinci tutma | 4,0 | 3,8 |
| Üç tabut bağlı | 8,9 | 8,2 |
| Üç foto hazır | 21,8 | 24,4 |
| Üç fənər qayıdıb | 45,9 | 48,3 |
| Dörd jest hazır | 51,6 | 54,0 |
| Üç dəfn bitib | 79,0 | 77,9 |
| Üç qol vurulub | 83,8 | 87,4 |
| Körpüdən çıxış | 93,1 | 96,8 |

A marşrutunda 464 metr, B marşrutunda 507,6 metr yol qət edildi. Hər iki sınaqda şübhə sıfırda qaldı. Rəqib oyunçunu tutmadı. R ilə yayındırma girişindən istifadə edən sınaq proqramı ürəklə birbaşa körpüyə qaçdı. Məşq 5,7 saniyə, futbol 4,8 saniyə çəkdi. Bunlar 22 dəqiqəlik həddin oyunun davametmə müddətinə zəmanət vermədiyini göstərir. İki fəsli birlikdə keçmək bir tabutu uzaq qəbrə daşımaq qədər qısa ola bilər. Oyunu süni uzatmaq üçün qaçışı yavaşıtmağı təklif etmirəm. Əsas itki seçimlərin və dostların müdaxilə imkanlarının azlığıdır.

**Qapıçı və Kollektor.** Sürətli qaçışda fənər daşıyanın hesablanmış maksimum düz xətt sürəti 8,42 m/s-dir. Kollektor oğurluq zamanı 5,7 m/s, ürəklə qaçanda 7,4 m/s, əlavə möhürdən sonra 8,9 m/s gedir. Bu rəqəmlər sürət parametrlərindən hesablanıb, faktiki məkan ölçümü deyil. Oyunçu yolunu bilirsə, Kollektor onu arxadan tutmaya bilər. Sürəti artırmazdan əvvəl görünən alternativ yol və qabağa keçib qapını müvəqqəti bağlama davranışı sınanmalıdır. Hədəf adamı təqibdən qurtulmaq üçün bir dəfə yoldaşına ötürməyi və ya yan yola dönməyi düşünməyə sövq etməkdir.

**Fəsillər arasında əlaqə.** Portret işində çəkdiyim ruhun kimliyi növbəti fəsildə heç nəyi dəyişmir. Dəfndən sonra futbol qəfildən başlayır. Ruhun şəklində köhnə komanda nişanı görünsün. Tabutun içindən həmin nişanlı top düşsün. Onda qəribə futbol işi kənddə yaşayan konkret adamın yarımçıq qalan arzusuna çevriləcək. Bu, yeni model yaratmadan sınaqdan keçirilə bilən hekayə dəyişikliyidir.

**Yoxlanmalı texniki məsələ.** Birinci solo sınaqda üçüncü qəbir qazma vəziyyətində qaldı. Sonrakı sınaqlarda komandanın təsdiqini gözləyən yoxlama üç qəbrin də 100%-ə çatdığını göstərdi. Səbəb təsdiqlənməyib. Növbəti sınaqda müxtəlif kadr sürətlərində E basılı olduğu müddət, işin qəbulu və tabutun mərkəzdən məsafəsi ayrıca qeydə alınmalıdır.

### Süni görünən hissələr

Bu hissə vizual və oyun dizaynı barədə subyektiv qiymətləndirmədir. Görüntüdən hansı alətlə hazırlandığını müəyyənləşdirmək olmur.

| Ekran | Niyə süni təsir bağışlayır | Necə dəyişərdim |
|---|---|---|
| [Lobbi](Screenshots/JobsParty.jpg) | Solo girəndə dörd personaj eyni səviyyədə işıqlıdır, üçü boş yer kimi işarələnir. Bone Hunter düyməsinə basanda model birdən birinci yerə keçir, bayaqkı yerində Priest görünür. Bu, vitrin hissi verir. | Hər rolun ifaçısını öz işinin üstündə göstər. Ovçu tora ilişən əlcəyi çıxarsın, qəbirqazan kürəkdən palçıq təmizləsin. Boş rolları yarıqaranlıq saxla. Seçimdə işçi addımla keçsin. |
| [İlk oyun ekranı](Screenshots/JobsHUD.jpg) | A, B və C üçün eyni əmrin siyahısı, dünya işarələri, hədəf oxu və mətn bir-birini təkrarlayır. Ekranı oxuyarkən skeleti itirmək olur. | Bir əsas hədəf, yaxın hərəkət düyməsi və təhlükə qalsın. İş siyahısı Tab altında açılsın. Tor məsafəsinə girəndə sapı dartılsın və nişangah dəyişsin. |
| [Məşq](Screenshots/Rehearsal.jpg) | Skeletlər eyni cərgədə, üç düymə aşağıda. Düzgün cavab rənglə göstərilir, aşağıda cavab ikinci dəfə yazılır. Hərəkətlərə baxmağa ehtiyac qalmır. | İlk cavabı öyrət. Sonra işarəni bir nəfər görsün, başqaları onu təqlid etsin. Səsli söhbət olmadan da oxunaqlı jestlər və kömək seçimi saxla. |
| [Futbol](Screenshots/Cup.jpg) | Zərbə yazısı topun üzərinə düşür. Qapıların iki tərəfində qəbiristanlıq dekoru eyni qalır. Hekayədə birdən futbol oynamağın səbəbi aydın deyil. | Göstərişi sol aşağıya çək. Meydanı mərhum qapıçının son arzusu ilə aç. Onun qalib komanda şəklini foto fəslindən gətir. Qoldan sonra qonaqlar qısa reaksiya versin. |
| [Nəticə](Screenshots/JobsReport.jpg) | Çoxlu eyni çəkili sayğac var. Şəkillər, son saniyədə edilən xilas və uğursuz cəhdlər yox olur. Məğlub olanda 100% şübhə ilə yanaşı 0 səhv göstərildi. | Əsas səbəbi və son hadisəni bir cümlə ilə yaz. Boş göstəriciləri gizlət. Bir foto, bir real hadisə və bir revanş düyməsi göstər. |

### Nəyi saxlayardım

Fənər başlı işçilər və isti işıqlı kilsə oyunu tanınan edir. Skeletin hücumdan qabaq qırmızı işıqlanması ilk baxışdan təhlükə bildirir. [Dostun kadra girməsi](Screenshots/Photobomb.jpg) ayrıca dəyərli andır. Dörd prosesli oyunda bir qonaq ruhun yanında rəqs etdi, foto çəkildi və 10 dollar əlavə olundu. Kollektorun fənəri daşıyan adamı dəyişdikcə yeni adamı izləməsi də komandaya qərar vermək üçün yaxşı səbəbdir.

### Funksiyaları hansı ardıcıllıqla sınayardım

1. **İlk 30 saniyəni düzəlt.** İlk tutmaya qədər təhlükənin haradan gəldiyini göstər. Məsələn, “B kilsəyə girir, Q ilə saxla”. Eyni hadisəni ilk dəfə görəndə 3 saniyə müdaxilə vaxtı ver. Oyunçu işarəni dəyişməyənədək və ya hədəf xeyli uzaqlaşanadək izlədiyi skeleti saxla. Hədəf ilk dəfə oynayan beş nəfərdən dördünün köməksiz 30 saniyəyə bir skelet tutmasıdır.
2. **Hər dostun öz anı olsun.** Məşqdə aparıcını hər uğurlu hərəkətdən sonra dəyiş. Dörd turluq səhnədə hamı bir dəfə aparıcı olsun. İştirakçı ayrılsa, qalanlarla davam et. Heç kimi məcburi səsli çata bağlama. Fənər ötürəndə yoldaşın onu qəbul etmək üçün toru aça bilsin. Qaçırsa, fənər yerə düşsün və başqa biri xilas edə bilsin.
3. **Fotoalbomu raundun əsas xatirəsinə çevir.** İndi çəkilən foto yalnız fotoqrafda təxminən 3,4 saniyə görünür. Raundun sonunda hər kəsə ən uğurlu kadrı göstər, başlıq üçün real oyun hadisələrindən istifadə et. İlk prototipdə fotoqrafın öz ekranındakı albom kifayətdir. Şəbəkəyə böyük şəkil göndərmək əvəzinə poza və mövqe məlumatından qrup səhnəsini təkrar qurmağı sına.
4. **Məzəli, geri qaytarıla bilən səhvlər ver.** Tabut kəskin dönəndə qapaq aralansın və skelet istiqamət göstərən kimi davransın. Köməkçi qapağı bağlaya bilsin. Tək oyunçu tabutu yerə qoyub işi özü həll etsin. Hər səhv bütün raundu geri qaytarmasın.
5. **Hər gecə üçün seçim ver.** Eyni yeddi mərhələ eyni ardıcıllıqla gəlir. Növbəti sınaqda iki “son arzu” kartı çıxar. Komanda futbol, portret, yas orkestri və ya qaçan tabutu maşına çatdırmaq arasından seçsin. Seçim xəritədəki mövcud məkanı və personajı dəyişsin. İlk nümunə mərhum qapıçı ilə məşhur müğənninin iki alternativ sifarişi ola bilər.

### İki ayrı qrupla növbəti sınaq

İki cütlük və bir dörd nəfərlik qrup oyunu izahsız açsın. İlk tutmaya və ilk könüllü ötürməyə qədər vaxtı ölç. Eyni adamın ardıcıl neçə işi tək gördüyünü, başqalarının 30 saniyədən çox işsiz qalıb-qalmadığını və nişanın səhv hədəfə apardığı halları yaz. Sonda bir sual ver. “Bu gecədən sabah dostuna hansı hadisəni danışacaqsan?” İkinci oyunu özləri başladırlarsa, səbəbini də soruş. Bu ölçülər üçün hələ insan nəticələri yoxdur.
