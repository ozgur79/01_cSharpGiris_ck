// BU KOD NE YAPAR?
// Bu kod, for döngüsüyle 1'den 10'a kadar olan sayıları aynı satıra, aralarında birer
// boşlukla yazar: 1 2 3 4 5 6 7 8 9 10

// ck0262 — Yan yana sayılar: Write ve i++
// NASIL: Yeni bir Console Application aç, aşağıdakini Main() içine yapıştır.
// Ne öğreneceğiz: döngü aynı, sadece içindeki yazdırma değişti: WriteLine her yazıdan
//                  sonra alt satıra geçer, Write geçmez — sayılar yan yana dizilir.
//                  Bir de kısaltma: i = i + 1 yerine i++ yazılabilir, ikisi aynı işi yapar.

// --- KAVRAM ---
for (int i = 1; i <= 10; i++) // i++ demek i = i + 1 demektir
{
    Console.Write(i + " "); // sayının arkasına bir boşluk: sayılar birbirine yapışmasın
}
Console.ReadKey();

// --- SEN YAP ---
// 1) " " boşluğunu silip çalıştır — çıktı nasıl görünüyor?
// 2) Boşluk yerine ", " koy, çıktıyı "1, 2, 3, ..." biçiminde yaz.
