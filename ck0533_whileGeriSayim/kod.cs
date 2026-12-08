// BU KOD NE YAPAR?
// Bu kod, while döngüsüyle 10'dan 1'e kadar geri sayar ve sayıları yan yana yazar.
// Döngü bitince alt satıra "Kalkış!" yazar: 10 9 8 7 6 5 4 3 2 1 / Kalkış!

// ck0533 — while ile geri sayım
// NASIL: Yeni bir Console Application aç, aşağıdakini Main() içine yapıştır.
// Ne öğreneceğiz: ck0264'teki geri sayımın while hâli — sayaç büyük başlar, koşul
//                  "i >= 1", gövdedeki adım i--. Üç parçanın üçü de ters döndü.

// --- KAVRAM ---
int i = 10;
while (i >= 1)
{
    Console.Write(i + " ");
    i--; // her turda bir azalt
}
Console.WriteLine();
Console.WriteLine("Kalkış!");
Console.ReadKey();

// --- SEN YAP ---
// 1) 100'den 0'a onar onar geri say (100 90 80 ... 0).
// 2) Döngüden sonra i'nin değerini de yazdır — kaç çıktı? Neden 1 değil?
