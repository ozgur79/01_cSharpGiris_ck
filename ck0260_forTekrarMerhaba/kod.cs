// BU KOD NE YAPAR?
// Bu kod, for döngüsüyle "Merhaba" yazısını 5 kez alt alta ekrana yazar.
// Sayaç i 1'den başlar, her turda 1 artar, 5'i geçince döngü biter.

// ck0260 — for döngüsüne giriş: bir işi tekrar ettirmek
// NASIL: Yeni bir Console Application aç, aşağıdakini Main() içine yapıştır.
// Ne öğreneceğiz: for döngüsü — aynı satırı 5 kez yazmak yerine bilgisayara "5 kez
//                  tekrarla" demek. Parantez içinde üç parça var: başlangıç (bir kere
//                  çalışır), koşul (her turun başında sınanır, yanlışsa döngü biter),
//                  adım (her turun sonunda çalışır). Süslü parantezin içi her turda
//                  baştan sona bir kez çalışır.

// --- KAVRAM ---
for (int i = 1; i <= 5; i = i + 1) // başlangıç: i=1 | koşul: i<=5 | adım: i bir artar
{
    Console.WriteLine("Merhaba");
}
Console.ReadKey();

// --- SEN YAP ---
// 1) "Merhaba" yerine kendi okulunun adını 3 kez yazdır.
// 2) Koşuldaki 5'i 10 yap, çalıştırmadan önce kaç satır çıkacağını tahmin et.
