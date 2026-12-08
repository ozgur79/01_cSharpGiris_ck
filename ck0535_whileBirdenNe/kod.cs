// BU KOD NE YAPAR?
// Bu kod, klavyeden bir sayı (n) okur ve while döngüsüyle 1'den n'e kadar olan sayıları
// yan yana yazar. Örneğin 6 girilirse: 1 2 3 4 5 6

// ck0535 — while ile 1'den N'e: sınır klavyeden
// NASIL: Yeni bir Console Application aç, aşağıdakini Main() içine yapıştır.
// Ne öğreneceğiz: ck0265'teki gibi koşuldaki sınır bir değişken olabilir — while'ın
//                  koşulu da kullanıcının girdiği n ile karşılaştırma yapabilir.

// --- KAVRAM ---
Console.Write("Kaça kadar sayayım? ");
int n = Convert.ToInt32(Console.ReadLine());
int i = 1;
while (i <= n) // sınır: kullanıcının girdiği n
{
    Console.Write(i + " ");
    i++;
}
Console.ReadKey();

// --- SEN YAP ---
// 1) Kullanıcıdan bir de başlangıç sayısı al: başlangıçtan n'e kadar yazsın.
// 2) 0 gir — ne yazdı? Neden?
