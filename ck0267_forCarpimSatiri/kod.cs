// BU KOD NE YAPAR?
// Bu kod, klavyeden bir sayı okur ve for döngüsüyle o sayının 1'den 10'a kadar çarpım
// tablosunu alt alta yazar. Örneğin 7 girilirse: 7 x 1 = 7 ... 7 x 10 = 70

// ck0267 — Çarpım tablosu: döngü içinde hesap
// NASIL: Yeni bir Console Application aç, aşağıdakini Main() içine yapıştır.
// Ne öğreneceğiz: şimdiye kadar sayacı olduğu gibi yazdırdık. Sayaç bir hesabın içinde
//                  de kullanılabilir: her turda sayi * i yeniden hesaplanır, i değiştikçe
//                  sonuç da değişir.

// --- KAVRAM ---
Console.Write("Hangi sayının çarpım tablosu? ");
int sayi = Convert.ToInt32(Console.ReadLine());
for (int i = 1; i <= 10; i++)
{
    Console.WriteLine(sayi + " x " + i + " = " + sayi * i); // her turda yeni çarpım
}
Console.ReadKey();

// --- SEN YAP ---
// 1) Tablo 10'a kadar değil 20'ye kadar gitsin.
// 2) Çarpma yerine toplama tablosu yap: "7 + 1 = 8" ... (dikkat: ck0080'deki tuzağı
//    hatırla — toplamayı parantez içine al).
