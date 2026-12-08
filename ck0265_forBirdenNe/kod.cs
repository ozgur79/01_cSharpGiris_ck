// BU KOD NE YAPAR?
// Bu kod, klavyeden bir sayı (n) okur ve for döngüsüyle 1'den n'e kadar olan sayıları yan
// yana yazar. Örneğin 7 girilirse: 1 2 3 4 5 6 7

// ck0265 — 1'den N'e: bitiş klavyeden
// NASIL: Yeni bir Console Application aç, aşağıdakini Main() içine yapıştır.
// Ne öğreneceğiz: şimdiye kadar koşuldaki sınır (5, 10) koda sabit yazılıydı, değiştirmek
//                  için kodu değiştirmek gerekiyordu. Sınır bir değişken de olabilir —
//                  kullanıcı ne girerse döngü oraya kadar döner.

// --- KAVRAM ---
Console.Write("Kaça kadar sayayım? ");
int n = Convert.ToInt32(Console.ReadLine());
for (int i = 1; i <= n; i++) // bitiş artık sabit değil: n
{
    Console.Write(i + " ");
}
Console.ReadKey();

// --- SEN YAP ---
// 1) Programı 3 kez çalıştır: 5, 12 ve 1 gir. Sonra 0 gir — ne yazdı? Neden?
// 2) Kodu değiştir: n'den 1'e geri saysın (ck0264'ü hatırla).
