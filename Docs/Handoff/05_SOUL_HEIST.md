# The Last Funeral • Soul Heist
## Sıfırdan oyun planı və icra promptu

Bu sənəd 0.9 üçün dizayn qərarını, oyunun qaydalarını və yoxlama üsulunu bir yerdə saxlayır. Əsas sual belədir. Gecə bitəndən sonra bir dost o birinə hansı hadisəni danışacaq?

## 1. İcra promptu

> The Last Funeral üçün oyun rəhbəri, sistem dizayneri, Unity proqramçısı və sınaqçı kimi işlə. Mövcud kəndi, Blender personajlarını, şəbəkə kodunu, irəliləyişi və əvvəlki altı rejimi saxla. Oyunçuya ilk dəqiqədə aydın məqsəd, digər oyunçuya isə həmin məqsədə təsir etmək imkanı ver. Standart oyunu dörd fərqli hissəyə böl. Skeletləri tut, Kollektorun fənərlərini oğurla, tabutları basdır, kilsənin ürəyini götürüb cənub körpüsündən qaç. Fənəri ötürmək, qısa sürətlənmə, saxta səs, yoldaşını xilas etmək və finalda əlavə pul üçün risk etmək həqiqi oyun qərarları olsun. Bölmələrin arasına gözləmə ekranı qoyma. Bir səhv bütün gecəni silməsin.
>
> Kollektora hədəf, son görünən yer, xəbərdarlıq və yayınma davranışı ver. Yolunu kəndin həqiqi maneələrinə görə hesabla. Hər bir oğurluq, ötürmə, düşmə, xilas və qələbəni server yoxlasın. İki adam eyni əşyanı götürməyə çalışanda yalnız bir nəfər uğur qazansın. Eyni adamın həm tabut, həm fənər götürməsinə icazə vermə. Bağlantı kəsilən kimi əşya yenidən oynanıla bilsin. Tək oynayan adamı ikinci oyunçu gözləməyə məcbur etmə.
>
> Bütün menyuları köhnə cənazə şirkətinin bilet və möhürləri kimi yenidən qur. Böyük, oxunaqlı əsas düymə, aydın seçim, həqiqi basılma reaksiyası, ayrı-ayrı vəzifə rəngləri, basıla bilən alətlər və jest seçimi hazırla. Oyunun ortasında məqsədi bir baxışda göstər. Ətraflı məlumatı Tab və M arxasında saxla. İngiliscə qısa oyun mətnləri yaz. Səsi söndürən adam da təqibin başlandığını başa düşsün.
>
> Skeleti tutanda onun sinəsi oyunçunun iki qolu arasında dayansın. Ayaqları və başı baxış sahəsini bağlamasın. Tora düşdüyü nöqtədən qollara keçid və tabuta qoyma yumşaq olsun. Skelet yaxın məsafədən qışqıraraq hücum etsin. Xəbərdarlığı eşitmək və görmək mümkün olsun. Oyunçu aralanmaqla, su atmaqla, özünü ölülüyə vurmaqla və ya skeleti tutmaqla müdafiə olunsun. Qəbir qazanda kürək iki əllə aşağı ensin, torpağa dəyəndə səs və torpaq hissəcikləri çıxsın, sonra yuxarı qalxsın. Bu hərəkəti birinci şəxs və izləmə kameralarında yoxla.
>
> Qaydaları ayrıca sına. Sonra Unity-də işləyən Windows oyunçularını aç, menyuları çək, həqiqi hərəkəti, ötürməni, rəqibin reaksiyasını, son qaçışı, məğlubiyyəti və revanşı yoxla. Yardımçı sınaq kodunu buraxılışa daxil etmə. Gördüyün qüsurları düzəlt, nəticələri və məhdudiyyətləri yaz, kodu ayrıca Git qolunda saxla. Ssenariləşdirilmiş sınağı insan rəyi kimi göstərmə.

## 2. Nə üçün əsas dövr dəyişir

0.8-də doqquz tabutun hamısı eyni platformadan keçir. Əlavə fənər işi mərasimi qısaldır, amma səfərin başlanğıcı və sonu yenə eynidir. Bir nəfər kitabı bilirsə, digər oyunçunun nə etməli olduğu tez-tez aydın olmur. Bir neçə raunddan sonra diqqət kənddən uzaqlaşıb klaviaturadakı düymələrə keçir. [Ötən audit](../../GAMEPLAY_AUDIT.md) və [əvvəlki müşahidələr](../TEST_RESULTS.md) bunun texniki səbəblərini göstərir.

Baş menyuda beş əsas sətir var. Oyunçu personajını görmək üçün əvvəl otaq qurmalıdır. Alətlər və emosiyalar üçün dörd eyni düzbucaqlı var. Oyun ekranı vaxtı, şübhəni, üç müştərini, mərhələni, xəritə istiqamətini, son hadisəni, təklifi, əşyaları, rolu, suyu və idarələri eyni anda göstərir. Ən vacib məlumat digər yazılar arasında itir. Bu dəfə ekranı hər an veriləcək qərara görə tərtib edirik.

### 3. Oyunun vədi

Kəndin ölüləri öz kölgələrini Kollektora uduzublar. Üç nəfəri torpağa tapşırmağa çalışan işçilər anlayırlar ki, tabutda bədən var, ruh yoxdur. Kollektor ruhları ayrı fənərlərin içində saxlayır. Fənərləri tapıb sahibinə qaytarmaq, boş qəbirləri doldurmaq və yeni ölümləri yazan kilsə ürəyini çaydan keçirmək lazımdır.

Bir nəfər sürətli marşrut seçə bilər. İki nəfər oynayanda biri yükü götürüb o birini küncdə gözlədir. Üçüncü adam təhlükəni özünə çəkə, dördüncü qəbir hazırlaya bilər. Bunlar sabit peşə tələbi daşımır. Hər an başqasının işinə keçmək mümkündür.

### 4. Bir raundun ritmi

| Hissə | Əsas hərəkət | Təhlükə | Növbəti hissəyə keçid |
|---|---|---|---|
| I. The roundup | Yaxınlaş, toru at, yerinə qaytar | Müştəri qaçır, qonaqlar görür | A, B, C öz tabutundadır |
| II. The theft | Marşrut seç, fənəri götür, ötür və çatdır | Kollektor daşıyıcını axtarır | Üç ruh uyğun tabuta qayıdır |
| III. The burial | Qəbir hazırla, tabutu qaldır, birgə daşı | Yük hərəkəti yavaşladır | Üç qəbir örtülür |
| IV. The escape | Ürəyi oğurla, riski seç, körpüdən çıx | Son təqib və vaxt | Ürək cənub körpüsünə çatır |

Başlanğıc vaxt həddi 16 dəqiqədir. Tamamlama üçün aşağı vaxt həddi yoxdur. Bu rəqəm balans fərziyyəsidir. Oyunçuların çəkəcəyi vaxt sınaqla ölçülməlidir. Gecəni uzatmaq üçün əvvəlki tabutu təkrar-təkrar kəndə qaytarmaq olmaz. Əsas vaxt yol tapmağa, təqibə, xilasetməyə və düzgün anda risk seçməyə gedir. Daha uzun işləmək istəyənlər üçün 24 dəqiqəlik Long Night ayrıca qalır.

### 5. İlk 90 saniyənin planı

İlk saniyələrdə giriş səhnəsi məkan və borc haqqında bir fikir verir. Space ilə keçmək olur. Kamera idarəsi gələn kimi yaxın qaçan müştəriyə istiqamət, hərf və məsafə görünür. Oyunçunun ilk sınağı kameranı çevirmək və toru atmaqdır. Əlində skelet olan kimi köhnə göstərici yox olur, uyğun tabut istiqaməti göstərilir. Dostuna baxanda ikinci yol açılır. Skeleti ona ata bilər. Uyğun açıq tabuta atmaq da işləməlidir.

Birinci məqsəd üç düzgün qaytarmadır. Qapağın ayrıca bağlanması bu rejimdə avtomatikdir. A, B və C arasında fərq hərf və hərəkətdən görünür. B rəqs etməyə meyllidir. Digərləri qaçış və oğurluq kimi mövcud davranışlardan istifadə edə bilər. Qonaqların qarşısında uzun müddət görünmələr risk yaradır. Komanda hər dəfə bütün kəndi axtarmaqla vaxt itirmir. İkinci hissədə uzaq küçələrə çıxacaq.

### 6. Oğurluq marşrutları

Hər növbədə kəndin doqquz dayanacağından üç fərqli yer əsas fənərləri, dördüncü yer isə son könüllü möhürü saxlayır. Biri o biri ilə üst-üstə düşmür. Kilsənin içi, çay tərəfi, meyxana, bazar, meşə, daş körpü, yeraltı otaq kimi mövcud keçidlərin mənası dəyişir. Naviqasiya düz xətt divara dəyirsə birinci etibarlı döngəni göstərir. Xəritədə əşyanın yerdə və ya adamda olması fərqlənir.

Fənər hərfinə görə öz tabutuna qayıdır. Götürülən əşya başqa bir oyunçunun əlinə keçəndə onun hərfi dəyişmir. Əlin doludursa ikinci işığa toxunmaq heç nəyi silmir. Düzgün tabuta yaxınlaşıb qarşılıqlı əlaqə düyməsini basanda işıq bir dəfə yazılır. Artıq qeyd olunmuş ruh sonradan yerdə görünmür. Birinci çatdırılma növbəti oyunçunu gözlətmir. Üçüncü çatdırılma dəfn hissəsini açır.

### 7. Kollektorun davranış müqaviləsi

Kollektor vaxtı sayan görünməz cəza deyil. Ona böyük siluet, rəngli işıq, ayaq səsi, görünən hədəf və real yol lazımdır. Hazırda əşyası olan adamlar əsas namizəddir. Bir neçə adam ayrı yerdədirsə Kollektor yaxın olanı seçir. Arada divar olanda onun yaddaşında son mövqe qalır. Yeni səs çıxarsa köhnə yerə yönəlmək əvəzinə səsi araşdırır. Yaxınlaşanda qəfil cəza tətbiq etməzdən əvvəl oyunçuya yayınmaq üçün qısa vaxt verir.

Əşyaya toxunulanda həmin əşya yerə düşür. Komanda üzvü cəld gəlib onu götürə bilər. Yaxalanan işçinin hərəkəti bir neçə saniyə ağırlaşır. Dostun yaxın müdaxiləsi bu müddəti qısaldır. Hər toxunuş şübhəni yüksəldir, artıq tamamlanmış işi silmir. Bir müddət Kollektor özünə gəlir. Eyni toxunuş serverin hər kadrında yenidən hesablanmır. Tək oyunçu avtomatik özünə gəlir. Üç fənərin hamısını itirib oyunu çıxılmaz vəziyyətə salmaq mümkün olmamalıdır.

### 8. Eyni təqibi həll etməyin müxtəlif yolları

- Boş əlli dost bir küncdə səs çıxarır və özü başqa yerə keçir. Kollektor səsin çıxdığı nöqtəyə gedir. Səsin müddəti və təkrar istifadə vaxtı fərqlidir.
- Daşıyıcı dostuna tərəf çevrilərək fənəri sağ düymə ilə ötürür. Məqsəd yanındakı adama ötürmək, döngədə dayanmış işçiyə çatdırmaq və ya yaxınlaşan təhlükəni başqasına keçirmək ola bilər. Divar ötürməni kəsir. Etibarlı hədəf yoxdursa fənər əldə qalır.
- Daşıyıcı gücünü son metrlərə saxlayır. Qısa sürətlənmə sonsuz qaçış yaratmır. Təkrar istifadə vaxtı görünür. Adi sprint ayrıca qalır.
- Fənəri qoymaq mümkündür. Qrup təhlükəni başqa istiqamətə çəkdikdən sonra yerdə qalan əşyanı qaytara bilər. Yaxın yoldaş yoxdursa sürətlənmə və səs tələsi kifayətdir.
- Daşıyıcı büdrəyəndə yoldaşı öz planını dəyişir. Əvvəl onu qurtarmaq, əşyanı götürmək və ya qalan hədəfə qaçmaq fərqli nəticə verir. Xilasın kimə yazıldığı hesabatdan görünür.

### 9. Dəfn hissəsi

Komandanın artıq götürdüyü üç ruh şam və kitab mərasimini əvəz edir. Tabutların üstündə hazır olduqlarını göstərən işıq var. Burada tanış iki nəfərlik daşıma, dar yerlərdə dönüş, qəbir hazırlama və yaş torpağa endirmə mexanikaları qalır. Qəbirqazanın xüsusi bacarığı əvvəlcədən düzgün yeri hazırlaya bilər. Yükdaşıyanın üstünlüyü bir yerdən o biri yerə daha tez çatmaqdır. Yükü daşıyan adamın işini yoldaşı torpağı qabaqcadan qazmaqla azaldır.

Birinci dəfə oynayan adam üçün istiqamət yükün hansı məzara aid olduğunu birbaşa göstərir. Əllər boşdursa yaxın hazır yük və ya artıq endirilmiş tabutun torpağı önə çıxır. Üçüncü dəfn qələbə sayılmır. Kilsədə son işıq yanır. Ekran bunu son qaçış kimi təqdim edir.

### 10. Final və iki qərar

Kilsə ürəyinin sahibi cənub körpüsünə gedir. Birbaşa körpüyə çıxmaq adi qələbədir. Əlavə möhür işarəsi fərqli dayanacaqda görünür. Ürəyin sahibi həmin yerə də baş çəksə, qiymətli möhürü açır. Bundan sonra Kollektor sürətlənir. Əlavə mükafat yalnız ürək körpüyə çatdıqda hesablanır. Oyunçu son saniyələrdə məcburi yan tapşırığa göndərilmir. Məqsəd dostların “gedək, yoxsa bir dəfə də risk edək?” müzakirəsini yaratmaqdır.

Ürək yıxılanda yeni daşıyıcı möhürü itirmir. Körpü yalnız ürəyi daşıyan işçini qəbul edir. Başqa işçinin əvvəlcədən dayanacaqda gözləməsi qələbəni işə salmır. Oyunçu dəqiqəni bitirirsə vaxt itkisi, şübhə dolursa ifşa olunma göstərilir. Yeni raundda köhnə daşıyıcı, düşən əşya, mükafat, təqib və yavaşlama qalmır.

### 11. Hiss, səs və hərəkət

Kollektor personajların ölçüsündən böyük, qırmızı işıqlı və tanış siluetli olmalıdır. Köhnə fənər modeli və skelet hərəkətləri təzə kompozisiyada istifadə olunur. Başı və gövdəsi gedəcəyi tərəfə dönür. Addımları məsafəyə görə eşidilir. Qarşıda dostun səsi, arxada yaxınlaşan ayaq səsi və səhnənin musiqisi eyni anda bir-birini boğmamalıdır. Səs söndürüləndə təqibin hədəfi, məsafəsi, təhlükə anı və Kollektorun yayındığı vaxt görünür.

Əldəki fənər ekranda mərkəzi bağlamır. Digər işçilərdə məsafədən görünür. Ötürmə başlanğıcdan hədəfə qövs çəkir. Yerə düşən fənər yumşaq titrəyir. Təhlükəyə yaxınlaşan rəng qırmızıya keçir. Bütün ekranı yırğalamaq, hər əmrdə işıq partlatmaq və rəngə güvənmək lazım deyil. Eyni vaxtda həm yazı, həm forma, həm də səs məlumat verir.

#### Skelet hücumu və qazma üçün tətbiq edilmiş qaydalar

Sınaq versiyasında skelet görünən işçiyə 3,05 metr məsafədən hücum edə bilir. İlk üç saniyədə və Training rejimində hücum etmir. Skelet oyunçuya çevrilir, səs verir və qırmızı işıqla parıldayır. Qışqırıqdan əvvəlki 1,05 saniyə ərzində tutmaq, su ilə saxlamaq, divarın arxasına keçmək, məsafə açmaq və ya C ilə yerə uzanmaq olar. Qışqırıq dəyəndə normal hərəkət sürətinin 56 faizi qalır. Təsir oyun saatının iki addımından sonra keçir, şübhə 5 xal artır. Eyni skeletin istirahəti səkkiz, ümumi hücum fasiləsi üç addımdır. Unity səhnəsində Funeral komponenti ilə məsafəni, xəbərdarlıq vaxtını, skeletin istirahətini və şübhə xalını dəyişmək olur.

Götürmə və tabuta qoyma hərəsi təxminən 0,32 saniyə çəkir. Modelin mərkəzini qabırğa hissəsindən tutaraq yerləşdiririk. Birinci şəxs kamerasında model bir az kiçilir. Qəbir üzərində hər kürək hərəkəti 0,57 saniyəlik ardıcıllıqla oynayır. Zərbə anı başlanğıcdan 0,21 saniyə sonradır. Həmin anda səs və torpaq hissəcikləri yaranır. Qolların hədəfləri alətin sapına bağlıdır. Qəbir işini server təsdiq edir, ekrandakı hərəkət həmin təsdiqi izləyir.

[Hücum anı](../Screenshots/Shriek.jpg) · [Skelet qollarda](../Screenshots/Cradle.jpg) · [Aşağı hərəkət](../Screenshots/DigDown.jpg) · [Yuxarı hərəkət](../Screenshots/DigUp.jpg) · [Komanda](../Screenshots/HeistParty.jpg)

### 12. Üslub və düymələr

Vizual mövzu köhnə dəfn evinin gecə biletləridir. Materiallar mürəkkəb rəngli fon, saralmış kağız, kinovar mürəkkəb, mis işıq və nanə rəngli təsdiq işarələridir. Düymənin kənarında bilet kəsikləri, nömrə və ya rol nişanı, çap olunmuş başlıq, alt kölgə və nazik perforasiya ola bilər. Əsas əmrin ölçüsü və rəngi onu fərqləndirir. Əlavə seçimlər səhnəni örtmür. Şriftlər Windows-da mövcud ailələrdən seçilir. Sözlərin üstündə həddən çox çərçivə olmamalıdır.

Hərəkətsiz olanda kənar görünür. Siçan üstə gələndə düymə bir qədər qalxır, vurğu artır, kiçik işarə hərəkət edir. Basanda kölgə azalır. Bir dəfə təsdiq səsi gəlir. Klik sahəsi animasiya ilə hərəkət edib oyunçudan qaçmır. Modal açılanda arxadakı əmrlər bağlanır. Səs, pəncərə ölçüsü, idarəetmə seçimi və əvvəlki geyimlər saxlanır.

### 13. Əsas menyu və heyət

Loqo ilə qəbiristanlıq dəyişmədən tanınır. Sağda canlı işçi, ortada kilsənin saatı və solda birinci əməl üçün iri bilet görünür. Adın yazılması könüllüdür. Otağı açmaq, qoşulmaq, dostlar, təlimat və parametrlər bir-birindən ayrılır. Oyunçunun ilk klikindən əvvəl rejimin mahiyyəti qısa cümlə ilə çatdırılır. Enter və Escape işləməlidir.

Otaqda dörd personajın heç birini menyu bağlamır. Başın üzərində işçinin adı və hazır vəziyyəti var. Alt hissədə hər rolun işi qısa şəkildə yazılır. Rolu seçmək üçün fiqurun üstünə də basmaq olur. Dəvət, geyim və emosiyalar bir yerdədir. Aşağıda rejim, komandanın hazırlığı və böyük hazır düyməsi yerləşir. Hazır oyunçu seçimini ləğv edə bilir. Bir nəfər açıq otaqda tək başlaya bilir.

### 14. Oyun ekranı

Ekranın yuxarı solunda hazırkı iş və onun irəliləyişi, yuxarı ortasında zaman və istiqamət, sağında şübhə və təhlükə var. Aşağı orta hissə yalnız hazırda icra oluna bilən iş üçün ayrılır. Əşyaya çatmamış “götür” əmri vermə. Əlində fənər varsa stabillik, kitab işarələri və başqa tabutların məlumatı gözünün qabağında durmamalıdır. Digər oyunçu büdrəyəndə ona olan məsafə xilas qərarına kömək edir.

Tab geniş iş vərəqini göstərir. M xəritədə dayanacaq və hərfləri göstərir. I avadanlığı, Y emosiyaları açır. Mərkəzdə boşluq saxlayan dörd tərəfli seçimdə ikon, rəqəm və əşyanın istifadəsi görünür. Siçanla və rəqəmlə eyni nəticə alınır. Seçim menyusunu bağlamaq üçün Escape və sağ klik işləyir. Alt düyməsi ilə kəmərə toxunmaq olur. Tək rejimdə pauza vaxtı saxlayır.

### 15. Peşələr, iqtisadiyyat və yenidən oynama

Kahin şahidlərin şübhəsini azaldır, yükdaşıyan karvanı sürətləndirir, qəbirqazan bir məzarı tez hazırlayır, ovçu qaçanları işarələyir. Sağ düymə əlindəki əşyaya görə dəyişir. Fənər və ya skelet varsa ötürmə, boş əllə peşə bacarığıdır. Aləti dəyişmək peşəni dəyişmir. Skelet tutmaq üçün kimin hansı peşəni seçdiyi həlledici olmur.

Baza pul sistemi saxlanır. Qələbə, dəfn, son arzu, təchizat və komanda köməyi mövcud hesabla uyuşur. Eyni əşyanı iki nəfər bir-birinə atmaqla sonsuz pul yığmamalıdır. İstəyə bağlı böyük mükafat bir raundda yalnız bir dəfə verilir. Müxtəlif qəbir sıraları, dəyişən dayanacaqlar, başqa müştəri adları və Kollektorun qərarları oyunun gedişini dəyişir. Oyun davam etmək üçün alış tələb etmir.

### 16. Şəbəkə, idarəetmə və səhvlərin qarşısı

Hər bir aktiv obyektin sahibi birmənalıdır. Otağı açan kompüter həqiqi məsafəni, divarları, göndərənin oyunçusunu, cari mərhələni və əşyanın vəziyyətini yoxlayır. Gecikmiş komanda yeni mərhələnin başqa əmrinə çevrilməməlidir. Ötürmə və çatdırılma ardıcıl qeyd edilir. Əşya yerdədirsə onun sahib nömrəsi sıfırdır. Serverin mövqeyi müəyyən etdikdən sonra digər pəncərələr yalnız təsvirin axıcılığını düzəldir.

Naviqasiya xəritəsi yenidən yaradılmır. Hərəkət yolu məhdud intervalla hesablanır. Səs və işıq obyektləri eyni səhnədə təkrar işlənir. Hər kadr yeni material, yeni ikon və ya yeni animasiya modeli yüklənməməlidir. Yalnız işığın mövqeyinin dəyişməsi bütün böyük oyun vəziyyətini tez-tez şəbəkəyə göndərməməlidir. Eyni versiya bütün kompüterlərdə tələb olunur. İnternet üzərindən hesab sistemi bu yeniləmənin funksiyasına daxil deyil.

### 17. İş sifarişləri

| Kod | Müşahidə | Tətbiq | Qəbul ölçüsü |
|---|---|---|---|
| H1 | Əvvəlki doqquz mərasim | Shift, Routes, ayrıca Soul Heist qaydaları | Yeni rejimdə dörd fərqli hissə, sıfır məcburi kitab ardıcıllığı |
| H2 | Skeletləri tutandan sonra təhlükə azalır | Kollektor, səs, qısa sürətlənmə, xilas | Canlı təqib, əşya düşməsi, bərpa və yayındırma qeydə alınsın |
| H3 | Köməkçi bir dəfə gəlib gedir | Şəbəkəli fənər ötürməsi və yerə qoyma | İki pəncərə eyni sahibi, sonra eyni irəliləyişi görsün |
| H4 | Son dəfndən sonra qərar qalmır | Ürək, möhür və çıxış | İki qələbə variantı, möhür bir dəfə hesablanır |
| H5 | Əsas və ikinci düymələr eyni görünür | Letterpress, Reception, Parlour, QuickMenu | Menyu, otaq və seçim ekranlarının real görüntüləri, düymə yoxlaması |
| H6 | HUD çox söz göstərir | Ayrı istiqamət, təhlükə, xəritə, iş vərəqi | 16:9 görüntüdə hədəf və əmrin üstü açıq qalsın |
| H7 | Köhnə rejimlər işləyir | Unity sınaqları və buraxılış | Ən azı iki prosesli qələbə, revanş, solo və köhnə mexanikanın sınağı |

Qorunan hissələr mövcud Blender mənbələri, xəritənin binası, lisenziya faylları, əvvəlki oyunçu məlumatları və köhnə altı rejimin məqsədləridir. Dəyişiklik üçün yeni Git qolu və ayrıca Windows qovluğu işlədilir.

### 18. İnsanlarla balans sınağı

Birinci cütlüyə qaydaları izah etmədən oyunu aç. İlk düzgün əmələ, ilk təqibə, ilk ötürməyə və ilk çıxışa qədər vaxtı qeyd et. Kimsə 30 saniyədən çox boş dayanırsa hansı işarənin çatmadığını soruş. Sonra rolları dəyiş. Dörd nəfərlik qrupda birinin daşıyıcı, digərinin yalnız müşahidəçi qalıb-qalmadığını yaz. İkinci oyunda eyni strategiyanı dəyişməyin səbəbini öyrən. Bir nəfərlə bütün dayanacaqları və düşmüş fənərlərin bərpasını sına.

Ayrı kompüterlərdə yüksək gecikmə, eyni anda iki götürmə, ötürülən adamın ayrılması, pauza, rəng seçimi və klaviatura dəyişməsini yoxla. 1280×720 və geniş ekranda adların kəsilməsinə, müxtəlif səslərdə Kollektorun eşidilməsinə bax. Gecə bitəndə oyunçuya hansı hadisəni xatırladığını və hansı hissəni təkrar oynamaq istəmədiyini soruş. Bu cavablar alınmadan oyunçuların əylənməsi haqqında faiz yazma.

### 19. Sonrakı yeniləməyə keçid meyarı

İlk növbədə nə qədər adamın öz istəyi ilə yoldaşına fənər ötürdüyü, yıxılandan sonra yükün neçə saniyəyə yenidən götürüldüyü və qrupların neçəsinin əlavə möhürə getdiyi ölçüləcək. Hamı möhürü götürürsə riskin nəticəsi zəif ola bilər. Heç kim götürmürsə əvvəl işarənin başa düşülüb-düşülmədiyini yoxla. Yaxalanma həmişə eyni körpüdə baş verirsə düşmənin sürətini bütün xəritədə dəyişməzdən əvvəl həmin nöqtənin yoluna və görünüşünə bax. Yeni xəritə və ya personaj alışından əvvəl bu ölçülərin nəticəsinə əsasən növbəti qərarı ver.
