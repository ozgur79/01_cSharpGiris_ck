// BU KOD NE YAPAR?
// Bu kod, for döngüsüyle 1'den 5'e kadar olan sayıları alt alta ekrana yazar.
// Ekranda sırasıyla 1, 2, 3, 4, 5 görünür, her biri ayrı satırda.

// ck0261 — Sayacı ekrana yazdırmak: alt alta sayılar
// NASIL: Yeni bir Console Application aç, aşağıdakini Main() içine yapıştır.
// Ne öğreneceğiz: ck0260'ta sayaç i sadece tur sayıyordu, ekranda hep aynı yazı vardı.
//                  Ama i her turda farklı bir değer taşıyor — onu yazdırırsak her turda
//                  farklı bir şey çıkar. Sayaç hem döngüyü yönetir hem de kullanılabilir.

// --- KAVRAM ---
for (int i = 1; i <= 5; i = i + 1)
{
    Console.WriteLine(i); // tırnak yok: "i" harfi değil, i'nin o turdaki değeri yazılır
}
Console.ReadKey();

// --- SEN YAP ---
// 1) 1'den 15'e kadar alt alta yazdır.
// 2) WriteLine(i) satırını WriteLine("i") yap ve çalıştır — ne değişti, neden?
