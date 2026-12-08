// BU KOD NE YAPAR?
// Bu kod, aynı while döngüsünü iki kez çalıştırır; tek fark i++ satırının yeri. Birincisi
// önce yazıp sonra artırır (0 1 2 3 4), ikincisi önce artırıp sonra yazar (1 2 3 4 5).

// ck0534 — while'da artırmanın yeri
// NASIL: Yeni bir Console Application aç, aşağıdakini Main() içine yapıştır.
// Ne öğreneceğiz: for'da adım her zaman turun sonunda çalışır. while'da adımı biz
//                  yazdığımız için yerini de biz seçeriz — yazdırmadan önce mi, sonra mı?
//                  Sıra değişince çıktı değişir. Adımı hiç yazmazsak sayaç hiç değişmez,
//                  koşul hep doğru kalır: döngü bitmez (sonsuz döngü).

// --- KAVRAM ---
int i = 0;
while (i < 5)
{
    Console.Write(i + " "); // önce yaz
    i++;                    // sonra artır
}
Console.WriteLine();

i = 0;
while (i < 5)
{
    i++;                    // önce artır
    Console.Write(i + " "); // sonra yaz
}
Console.ReadKey();

// --- SEN YAP ---
// 1) Çalıştırmadan önce iki satırı da tahmin et, sonra çalıştırıp karşılaştır.
// 2) İkinci döngüden i++ satırını silersen ne olur? Önce tahmin et. Denersen program
//    durmayacak — pencereyi kapatarak durdur.
