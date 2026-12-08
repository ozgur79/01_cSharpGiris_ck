// BU KOD NE YAPAR?
// Bu kod, while döngüsüyle 0'dan 20'ye kadar ikişer ikişer sayar ve sayıları yan yana
// yazar: 0 2 4 6 8 10 12 14 16 18 20

// ck0532 — while ile adım: ikişer ikişer
// NASIL: Yeni bir Console Application aç, aşağıdakini Main() içine yapıştır.
// Ne öğreneceğiz: while'da adım gövdenin içinde olduğu için onu değiştirmek de orada
//                  olur: i++ yerine i += 2 yazınca sayaç ikişer artar (ck0263'teki gibi).

// --- KAVRAM ---
int i = 0;
while (i <= 20)
{
    Console.Write(i + " ");
    i += 2; // adım: 1 değil 2
}
Console.ReadKey();

// --- SEN YAP ---
// 1) 5'ten 50'ye kadar beşer beşer yan yana yazdır.
// 2) i = 0 yerine i = 1 ile başlat — hangi sayılar çıktı? 20 yazıldı mı, neden?
