// BU KOD NE YAPAR?
// Bu kod, while döngüsüyle sayı sorar. Her sayı için pozitif, negatif ya da sıfır
// olduğunu yazar. q girilince döngü biter ve "Programdan çıkıldı." yazar.

// ck0539 — while ile harfle çıkış: q yazana kadar
// NASIL: Yeni bir Console Application aç, aşağıdakini Main() içine yapıştır.
// Ne öğreneceğiz: ck0538'de kullanıcı doğru şifreyi girene kadar soruyorduk. Burada
//                  aynı yapıyla bir sayı analizcisi kuruyoruz: kullanıcı 'q' yazana kadar
//                  her girişi sayıya çevirip pozitif/negatif/sıfır diye inceliyoruz.
//                  Girişin okunduğu satır iki yerde: döngüden önce (ilk sınama için) ve
//                  gövdenin sonunda (bir sonraki sınama için).

// --- KAVRAM ---
int sayi;
string giris;
Console.Write("Analiz edilecek sayıyı girin ('q' ile çıkış): ");
giris = Console.ReadLine();

while (giris != "q")
{
    sayi = Convert.ToInt32(giris);
    if (sayi > 0)
        Console.WriteLine(sayi + " pozitiftir");
    else if (sayi < 0)
        Console.WriteLine(sayi + " negatiftir");
    else
        Console.WriteLine("Sıfır");

    Console.Write("Analiz edilecek sayıyı girin ('q' ile çıkış): ");
    giris = Console.ReadLine();
}
Console.WriteLine("Programdan çıkıldı.");
Console.ReadKey();

// --- SEN YAP ---
// 'q' yerine 'x' ile çıkışı da kabul et (giris != "q" && giris != "x" gibi bir koşulla).
