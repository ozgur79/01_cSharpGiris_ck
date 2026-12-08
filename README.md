# C# Giriş — Lise Müfredatı

Lise (9-12. sınıf) Bilişim Teknolojileri/meslek dersi için sıfırdan C# müfredatı.
Bu repo **Console (terminal)** derslerini içerir: değişken, operatör, karar yapısı, döngü,
dizi, fonksiyon.

> Form/pencere uygulamaları (buton, metin kutusu, liste, zamanlayıcı) ve nesne tabanlı
> programlama ayrı bir repoda: **02_cSharpForm_ck**. Ön koşulu bu müfredatı bitirmiş
> olmak — oradaki derslerde buranın bilgisi bilindiği varsayılır.

## Nasıl kullanılır

1. Visual Studio'da **File > New Project** ile kendi Console projenizi açın.
2. İlgili ders klasöründeki kod dosyasını açın.
3. İçeriği kopyalayıp kendi projenizde `Main()` içine yapıştırın.
4. `degerlendirme.md` dosyasındaki soruları çalışın — dersi gösterdikten sonra sorulacak.

Bu repoda proje dosyası (`.sln`/`.csproj`/`.Designer.cs`) yoktur — sadece yapıştıracağınız
kod parçaları. Proje her zaman sizin kendi Visual Studio'nuzda oluşturulur.

## Ders sırası

| # | proje adı | konu | durum |
|---|-----------|------|-------|
| 1 | ck0010_merhabaDunya | Ekrana yazı yazdırma (Console.Write / Console.WriteLine) | yayında |
| 2 | ck0020_adinizNedir | Klavyeden yazı (string) okuma | yayında |
| 3 | ck0030_ikiSayiToplam | Klavyeden sayı okuma, toplama (int, Convert.ToInt32) | yayında |
| 4 | ck0040_sayininIkiKati | Çarpma operatörü (*) | yayında |
| 5 | ck0050_sayininKaresi | Sayının karesini alma (pekiştirme) | yayında |
| 6 | ck0060_tamSayiBolmesi | int bölmesinde küsurat kaybı, float/double | yayında |
| 7 | ck0070_metotVeSinif | "metot" ve "sınıf" terimleri (Console örneğiyle) | yayında |
| 8 | ck0075_kendiMetodumuYazmak | Kendi metodumu yazmak: `void` metot ve `return` ile değer döndüren metot | yayında |
| 9 | ck0080_stringToplamaTuzagi | string + string birleştirir, toplamaz (pekiştirme) | yayında |
| 10 | ck0090_tekKarakterOkuma | Console.Read() ile tek karakter okuma, ASCII kod döndürmesi | yayında |
| 11 | ck0100_veriTipleriTanisma | byte, bool, char tipleriyle tanışma | yayında |
| 12 | ck0110_dortgenCevreAlan | Parantez ile işlem sırası (çevre/alan hesabı) | yayında |
| 13 | ck0120_ucSayiOrtalama | Üç sayının ortalaması (pekiştirme) | yayında |
| 14 | ck0130_kareVeKup | Kare ve küp alma | yayında |
| 15 | ck0140_ilkKararYapisi | Karar yapısına giriş (if/else) | yayında |
| 16 | ck0150_cokDalliKarar | Çok dallı karar (if/else if/else) | yayında |
| 17 | ck0160_ehliyetKontrolu | if/else ile sayısal karşılaştırma (pekiştirme) | yayında |
| 18 | ck0170_kareMiDikdortgenMi | if/else ile sayısal eşitlik (pekiştirme) | yayında |
| 19 | ck0180_notaCevirme | else if zincirinde sıralı aralık kontrolü | yayında |
| 20 | ck0190_gecerliPuanKontrolu | Mantıksal VEYA (`\|\|`) | yayında |
| 21 | ck0200_cinsiyetOkuma | Convert.ToChar ile tek karakter (char) okuma | yayında |
| 22 | ck0210_askerlikKontrolu | Mantıksal VE (`&&`), `\|\|` ile `&&` bir arada | yayında |
| 23 | ck0220_dortIslemFormatli | Dört işlemi formatlı yazdırma (pekiştirme) | yayında |
| 24 | ck0230_notOperatoru | Mantıksal DEĞİL (`!`) operatörü | yayında |
| 25 | ck0240_icIceIf | İç içe if (nested if) | yayında |
| 26 | ck0250_loginTekIf | Aynı mantığın `&&` ile tek if'e indirgenmesi | yayında |
| 27 | ck0260_forTekrarMerhaba | `for` döngüsüne giriş — bir işi 5 kez tekrar ettirmek | yayında |
| 28 | ck0261_forAltAltaSayilar | Sayacı yazdırmak — 1'den 5'e alt alta | yayında |
| 29 | ck0262_forYanYanaSayilar | Sayılar yan yana (`Write`), `i++` kısaltması | yayında |
| 30 | ck0263_forAdimliArtis | `for` ile adım/artış belirleme (`i += 2`) | yayında |
| 31 | ck0264_forGeriSayim | Geri sayım — azalan sayaç (`i--`) | yayında |
| 32 | ck0265_forBirdenNe | 1'den N'e — bitiş klavyeden | yayında |
| 33 | ck0266_dinamikAralik | Kullanıcı sınırlarıyla dinamik aralık yazdırma | yayında |
| 34 | ck0267_forCarpimSatiri | Çarpım tablosu — döngü içinde hesap | yayında |
| 35 | ck0268_forIcindeIf | Döngü içinde if — şanslı sayı | yayında |
| 36 | ck0269_sinirliDenemeHakki | Sınırlı deneme hakkı, `break` ile erken çıkış | yayında |
| 37 | ck0270_tekCiftKontrolu | `%` (mod) ile tek/çift kontrolü | yayında |
| 38 | ck0280_gecerliMenu | Doğrulama sarmalayıcısı deseni (geçerlilik önce) | yayında |
| 39 | ck0290_sembolIleSecim | `char` ile sembol tabanlı seçim (hesap makinesi) | yayında |
| 40 | ck0300_kdvHesaplama | KDV hesaplama — yüzde formülü | yayında |
| 41 | ck0310_maasKesinti | Maaş kesinti hesaplama — çok dallı yüzde | yayında |
| 42 | ck0320_birlerBasamagi | Birler basamağını bulma (`sayi % 10`) | yayında |
| 43 | ck0330_onBeseBolunebilirlik | 15'e bölünebilirlik (`%`, `&&`, sonsuz döngü) | yayında |
| 44 | ck0340_bankaHesabi | Banka hesabı — kalıcı durum, sonsuz döngü | yayında |
| 45 | ck0350_toplamBiriktirme | Toplam biriktirme (`+=`), kırılgan girdi | yayında |
| 46 | ck0360_tryParseIleSaglam | `int.TryParse` ile hatalı girdiye dayanıklı hâle getirme | yayında |
| 47 | ck0380_tekrarGirdiDeseni | Döngü içinde tekrar girdi isteme deseni | yayında |
| 48 | ck0390_faktoriyel | Çarpımsal biriktirici (faktöriyel), `i++` | yayında |
| 49 | ck0400_periyodikBicimlendirme | Döngüde periyodik biçimlendirme (`%5`) | yayında |
| 50 | ck0420_birdenXeToplam | 1'den X'e toplam — biriktirici | yayında |
| 51 | ck0430_aralikCiftSayilar | Aralıkta çift sayılar, retry-on-invalid deseni | yayında |
| 52 | ck0440_aralikTekSayilar | Aralıkta tek sayılar — ck0430 varyantı | yayında |
| 53 | ck0450_qIleCikis | Pozitif/negatif/sıfır analizi, `"q"` ile çıkış | yayında |
| 54 | ck0460_tekSatirYildiz | Tek döngüyle yan yana yıldız (Console.Write) | yayında |
| 55 | ck0465_sabitDikdortgen | İç içe for ile dikdörtgen çizme | yayında |
| 56 | ck0470_bosSatirDeseni | Desende bir satırı boş bırakma | yayında |
| 57 | ck0475_dikdortgenBosluk | Dikdörtgende bir sütunu boş bırakma | yayında |
| 58 | ck0480_dortgendeDelik | Dikdörtgende tek bir yeri boş bırakma | yayında |
| 59 | ck0485_metindeYildizBiriktirme | Metinde yıldız biriktirme | yayında |
| 60 | ck0490_artanUcgenFor | Döngü sınırıyla artan üçgen | yayında |
| 61 | ck0495_artanUcgenString | Yıldız ekleyerek artan üçgen | yayında |
| 62 | ck0499_azalanUcgen | Azalan yıldız üçgeni | yayında |
| 63 | ck0500_carpimTablosuIcIce | Çarpım tablosu (iç içe for) | yayında |
| 64 | ck0505_usluSayiDongu | Üslü sayı hesaplama (döngü ile) | yayında |
| 65 | ck0510_bosluklaHizalanmisUcgen | Boşlukla sağa hizalanmış üçgen | yayında |
| 66 | ck0515_simetrikPiramit | Simetrik piramit | yayında |
| 67 | ck0520_acilanIkizUcgen | Açılan ikiz üçgen | yayında |
| 68 | ck0525_baklavaDeseni | Baklava (elmas) deseni | yayında |
| 69 | ck0530_randomaGiris | Random ile rastgele sayı üretme | yayında |
| 70 | ck0531_whileBirdenBese | while döngüsüne giriş — 1'den 5'e | yayında |
| 71 | ck0532_whileIkiserYanYana | while ile ikişer artış | yayında |
| 72 | ck0533_whileGeriSayim | while ile geri sayım | yayında |
| 73 | ck0534_whileArtirmaninYeri | while'da artırmanın yeri, sonsuz döngü | yayında |
| 74 | ck0535_whileBirdenNe | while ile 1'den N'e — sınır klavyeden | yayında |
| 75 | ck0536_whileIkiyeKatla | Tur sayısı belli olmayan döngü — ikiye katla | yayında |
| 76 | ck0537_whileYuzuGecenToplam | Toplam 100'ü geçene kadar — kaç tur döndü? | yayında |
| 77 | ck0538_whileSifreSorma | Doğru şifreye kadar sor, `!=` | yayında |
| 78 | ck0539_whileHarfleCikis | while ile `q` girilene kadar sayı analizi | yayında |
| 79 | ck0540_doWhileGiris | do-while döngüsüne giriş | yayında |
| 80 | ck0545_whileKiraSabit | while ile kira hesabı (sabit değerler) | yayında |
| 81 | ck0550_whileKiraKlavyeden | while ile kira hesabı (klavyeden) | yayında |
| 82 | ck0555_doWhileBiriktirici | do-while ile biriktirici | yayında |
| 83 | ck0560_doWhileCiftSayiFiltre | do-while + if: çift sayı süzgeci | yayında |
| 84 | ck0565_doWhileFarkliSentinel | do-while: farklı bir çıkış değeri | yayında |
| 85 | ck0570_doWhileLogin | do-while ile giriş doğrulama | yayında |
| 86 | ck0575_doWhileRandomTahmin | do-while + Random: sayı tahmin oyunu | yayında |
| 87 | ck0580_whileTekrarOyna | while ile "tekrar oyna" döngüsü | yayında |
| 88 | ck0585_switchGiris | switch'e giriş | yayında |
| 89 | ck0590_switchHesapMakinesiChar | switch ile hesap makinesi (char) | yayında |
| 90 | ck0595_switchHesapMakinesiString | switch ile hesap makinesi (string) | yayında |
| 91 | ck0600_doWhileSwitchSayininOkunusu | do-while + switch: sayının okunuşu | yayında |
| 92 | ck0605_forSonsuzRandomTahmin | for(;;) + break ile sınırsız hakla tahmin | yayında |
| 93 | ck0610_besRastgeleSayi | Döngüde N adet rastgele sayı | yayında |
| 94 | ck0615_farkliArdisikSayi | Ardışık aynı sayıyı engelleme | yayında |
| 95 | ck0620_randomAralikKlavyeden | Random aralığını klavyeden alma | yayında |
| 96 | ck0625_zamanlamaGiris | Thread.Sleep ile zamanlanmış sayaç | yayında |
| 97 | ck0630_zamanlamaHizlanan | Giderek hızlanan sayaç | yayında |
| 98 | ck0635_zamanlamaIleriGeri | Sonsuz döngüde ileri-geri sayma | yayında |
| 99 | ck0640_zamanlamaSonsuzSayma | En sade sonsuz sayaç | yayında |
| 100 | ck0645_zamanlamaBaklava | Baklava deseni + zamanlama | yayında |
| 101 | ck0650_renkGiris | ConsoleColor'a giriş (cast) | yayında |
| 102 | ck0655_renkVeIf | ConsoleColor + if: tek/çift renk | yayında |
| 103 | ck0660_diziyeGiris | Diziye giriş | yayında |
| 104 | ck0665_diziLiteralBaslatma | Dizi literal ile başlatma | yayında |
| 105 | ck0670_diziForIleGirOku | for ile diziye giriş/okuma | yayında |
| 106 | ck0675_diziFarkliSayiZorlama | Farklı sayı zorlama (kusurlu, karşılaştırma) | yayında |
| 107 | ck0680_diziFarkliSayiDuzeltilmis | Farklı sayı zorlama (düzeltilmiş) | yayında |
| 108 | ck0685_diziRandomBasit | Dizi + Random: basit | yayında |
| 109 | ck0690_diziRandomKosulluFiltre | Dizi + Random: koşullu filtre | yayında |
| 110 | ck0695_diziRandomBiriktirme | Dizi + Random: biriktirme | yayında |
| 111 | ck0700_dinamikBoyutluDizi | Dinamik boyutlu dizi | yayında |
| 112 | ck0705_diziArama | Dizide arama | yayında |
| 113 | ck0710_diziSilme | Dizide silme (Array.Clear) | yayında |
| 114 | ck0715_diziyeElemanEkleme | Diziye eleman ekleme (Array.Resize) | yayında |
| 115 | ck0720_diziyiPozitifYapma | Diziyi pozitif yapma | yayında |
| 116 | ck0725_diziTersleme | Diziyi tersleme (Array.Reverse) | yayında |
| 117 | ck0730_rastgeleDiziSiralama | Rastgele diziyi sıralama | yayında |
| 118 | ck0735_ikiDiziRastgeleVeri | İki diziden eşleşen rastgele veri | yayında |
| 119 | ck0740_stringSesliHarfSayma | String'te sesli harf sayma | yayında |
| 120 | ck0745_stringTerstenYazdirma | String'i tersten yazdırma | yayında |
| 121 | ck0750_diziFonksiyonKoprusu | Dizi + fonksiyon köprüsü | yayında |
| 122 | ck0755_fonksiyonStringTersCevirme | Fonksiyon ile string ters çevirme | yayında |
| 123 | ck0760_fonksiyonaGiris | Fonksiyona giriş (parametre, return) | yayında |
| 124 | ck0765_fonksiyonDonguToplam | Fonksiyon + döngü: 1'den N'e toplam | yayında |
| 125 | ck0770_fonksiyonCarpmaPekistirme | Fonksiyon pekiştirme: çarpma | yayında |
| 126 | ck0775_fonksiyonFaktoriyel | Fonksiyon ile faktöriyel | yayında |
| 127 | ck0780_fonksiyonUsluSayi | Fonksiyon ile üslü sayı | yayında |
| 128 | ck0785_hazirMetotKarekok | Hazır kütüphane metodu (Math.Sqrt) | yayında |
| 129 | ck0790_castPekistirme | Cast operatörü pekiştirmesi | yayında |
| 130 | ck0795_ondalikliSayiGirisi | Ondalıklı sayı girişi (virgül/nokta) | yayında |
| 131 | ck0800_doWhileBosGirdiKontrolu | do-while + boş girdi kontrolü | yayında |
| 132 | ck0805_forNoktaliVirgulTuzagi | Tuzak: for sonrası noktalı virgül | yayında |
| 133 | ck0810_baslangicAdimBitisKlavyeden | Başlangıç/adım/bitiş klavyeden | yayında |
| 134 | ck0815_forSonsuzCiftToplama | for(;;)+break ile çift toplama | yayında |
| 135 | ck0820_doWhileTekToplama | do-while ile tek sayı toplama | yayında |
| 136 | ck0825_puanNotCokDalliKarar | Puan/not: çok dallı karar | yayında |
| 137 | ck0830_foreachIleFarkliSayi | foreach'e giriş | yayında |
| 138 | ck0835_foreachBesFarkliSayi | foreach ile 5 farklı sayı | yayında |
| 139 | ck0840_donguTurleriBirArada | Dört döngü türü bir arada | yayında |
| 140 | ck0845_diziArraySort | Hazır sıralama metodu (Array.Sort) | yayında |
| 141 | ck0850_diziOrtalama | Dizi + ortalama | yayında |
| 142 | ck0855_diziDagitmaTekCift | Diziyi ikiye dağıtma (tek/çift) | yayında |
| 143 | ck0860_diziDondurenFonksiyon | Dizi döndüren fonksiyon | yayında |
| 144 | ck0865_taban2ye10Naif | 10'dan 2 tabana (ilk deneme) | yayında |
| 145 | ck0870_listeGiris | List<int>'e giriş | yayında |
| 146 | ck0875_listeKendiTerslemesi | Listeyi kendi for'unla tersleme | yayında |
| 147 | ck0880_ikiPointerTersleme | İki pointer ile tersleme | yayında |
| 148 | ck0885_consoleKeyInfoGiris | ConsoleKeyInfo'ya giriş | yayında |
| 149 | ck0890_tusaBasincaYaziIlerlet | Tuşa basınca yazı ilerlet | yayında |
| 150 | ck0895_sifreMaskeleme | Şifre maskeleme (*) | yayında |
| 151 | ck0900_sifreKontrolu | Şifre kontrolü | yayında |
| 152 | ck0905_sonsuzTekrarUcgen | Sonsuz döngüde tekrar üçgen | yayında |
| 153 | ck0910_boyutaGoreBaklava | Boyutu klavyeden alınan baklava | yayında |
| 154 | ck0915_satrancTahtasiRenk | Satranç tahtası deseni + renk | yayında |
| 155 | ck0920_asalSayiAnalizi | Asal sayı analizi | yayında |

Bu tablo her yeni ders eklendiğinde güncellenir. "Sırada ne var" diye buraya bakın.
