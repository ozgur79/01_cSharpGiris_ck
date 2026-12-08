// BU KOD NE YAPAR?
// Bu kod, for döngüsüyle 10'dan 1'e kadar geri sayar ve sayıları yan yana yazar.
// Döngü bitince alt satıra "Kalkış!" yazar: 10 9 8 7 6 5 4 3 2 1 / Kalkış!

// ck0264 — Geri sayım: azalan sayaç
// NASIL: Yeni bir Console Application aç, aşağıdakini Main() içine yapıştır.
// Ne öğreneceğiz: sayaç geriye de gidebilir. Başlangıç büyük (10), koşul ">= 1",
//                  adım i-- (i = i - 1 demektir). Döngüden sonraki satır, döngü tamamen
//                  bittikten sonra bir kez çalışır.

// --- KAVRAM ---
for (int i = 10; i >= 1; i--) // başlangıç: 10 | koşul: i>=1 | adım: i bir azalır
{
    Console.Write(i + " ");
}
Console.WriteLine(); // boş WriteLine: sadece alt satıra geç
Console.WriteLine("Kalkış!");
Console.ReadKey();

// --- SEN YAP ---
// 1) 20'den 0'a kadar geri say (0 da yazılsın).
// 2) Koşulu i >= 1 yerine i <= 1 yap ve çalıştır — ne oldu? Neden?
