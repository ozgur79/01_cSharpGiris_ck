// BU KOD NE YAPAR?
// Bu kod, for döngüsüyle i değerini 2'den 20'ye kadar ikişer ikişer artırır (i += 2).
// 2, 4, 6 ... 20 sayılarını alt alta ekrana yazar.

// ck0263 — for ile adım belirleme: i += 2
// NASIL: Yeni bir Console Application aç, aşağıdakini Main() içine yapıştır.
// Ne öğreneceğiz: for döngüsünün adım kısmı her zaman 1 artırmak (i++) zorunda değil.
//                  i = i + 2 yazılırsa sayaç 2'şer 2'şer artar. Bunun da kısa yazımı var:
//                  `i += 2` — i++ nasıl i = i + 1'in kısaltmasıysa, i += 2 de
//                  i = i + 2'nin kısaltmasıdır.

// --- KAVRAM ---
int i;
for (i = 2; i <= 20; i += 2) // i+=2 ile i=i+2 ifadeleri aynı anlama gelir
    Console.WriteLine(i);
Console.ReadKey();

// --- SEN YAP ---
// Adımı `i += 2` yerine `i += 5` yap, `i = 1` başlat, `i <= 30` koşulunu kullan — hangi
// sayılar yazdırılır? Önce tahmin et, sonra çalıştırıp doğrula.
