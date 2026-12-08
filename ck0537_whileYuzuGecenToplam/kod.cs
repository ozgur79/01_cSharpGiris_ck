// BU KOD NE YAPAR?
// Bu kod, 1 + 2 + 3 + ... diye sayıları toplar; toplam 100'ü geçince durur. Kaç sayı
// toplandığını ve toplamı yazar: "1'den 14'e kadar toplayınca toplam 105 oldu."

// ck0537 — while ile belirsiz tur: kaç tur döndüğünü saymak
// NASIL: Yeni bir Console Application aç, aşağıdakini Main() içine yapıştır.
// Ne öğreneceğiz: ck0536'da tur sayısı belli değildi, sadece sonucu gördük. Burada
//                  koşul toplamın büyüklüğüne bağlı, ama gövdedeki i++ hem sıradaki
//                  sayıyı hazırlıyor hem de kaç tur döndüğümüzü sayıyor.

// --- KAVRAM ---
int toplam = 0;
int i = 0;
while (toplam <= 100) // koşul sayaca değil, toplama bakıyor
{
    i++;           // sıradaki sayı (aynı zamanda kaçıncı tur)
    toplam += i;   // biriktirici (ck0350)
}
Console.WriteLine("1'den " + i + "'e kadar toplayınca toplam " + toplam + " oldu.");
Console.ReadKey();

// --- SEN YAP ---
// 1) Sınırı 100 yerine 1000 yap — kaç sayı gerekti?
// 2) Sınırı klavyeden al.
