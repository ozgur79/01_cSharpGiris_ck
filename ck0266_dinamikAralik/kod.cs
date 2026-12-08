// BU KOD NE YAPAR?
// Bu kod, klavyeden iki sayı okur (s1 ve s2). s1'den s2'ye kadar (ikisi dahil) bütün tam
// sayıları alt alta ekrana yazar.

// ck0266 — İki sayı arasını yazdırma: dinamik aralık
// NASIL: Yeni bir Console Application aç, aşağıdakini Main() içine yapıştır.
// Ne öğreneceğiz: ck0265'te yalnız bitiş klavyeden geliyordu, başlangıç hep 1'di. Şimdi
//                  başlangıç da değişken olabilir — kullanıcıdan okunan s1 ve s2 ile
//                  aralık her çalıştırmada değişebilir.

// --- KAVRAM ---
int s1, s2;
Console.Write("1.Sayı: ");
s1 = Convert.ToInt32(Console.ReadLine());
Console.Write("2.Sayı: ");
s2 = Convert.ToInt32(Console.ReadLine());
for (int i = s1; i <= s2; i++) // başlangıç da bitiş de klavyeden
{
    Console.WriteLine(i);
}
Console.ReadKey();

// --- SEN YAP ---
// s1=3, s2=6 ile çalıştır (3,4,5,6 çıkmalı). Sonra s1=6, s2=3 gibi ters gir — ne olur,
// hiç sayı yazdırılır mı? Neden?
