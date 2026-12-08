// BU KOD NE YAPAR?
// Bu kod, sayi'yi 1'den başlatıp 100'den küçük olduğu sürece her turda 2 ile çarpar ve
// yazar: 1 2 4 8 16 32 64. Döngü bitince sayının son değerini (128) yazar.

// ck0536 — while'ın asıl işi: kaç tur döneceği belli değil
// NASIL: Yeni bir Console Application aç, aşağıdakini Main() içine yapıştır.
// Ne öğreneceğiz: şimdiye kadarki döngülerde tur sayısı baştan belliydi (1'den 5'e,
//                  10'dan 1'e). Burada "100'e ulaşana kadar ikiye katla" diyoruz — kaç tur
//                  süreceğini döngü bitince öğreniyoruz. while tam olarak bunun için var:
//                  sayaç yok, sadece bir şart var.

// --- KAVRAM ---
int sayi = 1;
while (sayi < 100) // şart: tur sayısı değil, bir durum
{
    Console.Write(sayi + " ");
    sayi = sayi * 2;
}
Console.WriteLine();
Console.WriteLine("Döngü bitti, sayi şimdi " + sayi);
Console.ReadKey();

// --- SEN YAP ---
// 1) 100 yerine 1000 yap — çalıştırmadan önce kaç sayı yazılacağını tahmin et.
// 2) Başlangıcı 1 yerine 3 yap, sınırı 500 yap. Son değer kaç çıktı?
