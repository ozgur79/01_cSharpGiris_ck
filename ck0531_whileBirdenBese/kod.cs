// BU KOD NE YAPAR?
// Bu kod, while döngüsüyle 1'den 5'e kadar olan sayıları alt alta ekrana yazar.
// Sayaç i döngüden önce 1 yapılır, her turda yazdırılıp 1 artırılır, 5'i geçince döngü biter.

// ck0531 — while döngüsüne giriş: for'un parçaları dağılıyor
// NASIL: Yeni bir Console Application aç, aşağıdakini Main() içine yapıştır.
// Ne öğreneceğiz: while döngüsü — "şart doğru olduğu sürece tekrarla". ck0261'deki for
//                  ile aynı işi yapıyor, ama for'un parantezindeki üç parça burada üç ayrı
//                  yerde: başlangıç döngüden ÖNCE, koşul while'ın parantezinde, adım
//                  gövdenin İÇİNDE.

// --- KAVRAM ---
int i = 1;               // başlangıç: döngüden önce
while (i <= 5)           // koşul: her turun başında sınanır
{
    Console.WriteLine(i);
    i++;                 // adım: gövdenin içinde, elle yazılır
}
Console.ReadKey();

// --- SEN YAP ---
// 1) 1'den 12'ye kadar alt alta yazdır.
// 2) Aynı çıktıyı veren for döngüsünü alt satırlara yaz, iki döngüyü yan yana karşılaştır.
