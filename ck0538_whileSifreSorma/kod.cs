// BU KOD NE YAPAR?
// Bu kod, kullanıcıdan şifre ister; şifre "1234" olmadığı sürece tekrar tekrar sorar.
// Doğru şifre girilince "Kapı açıldı!" yazar. Kaç deneme süreceğini kullanıcı belirler.

// ck0538 — while ile kullanıcı doğru girene kadar sor: !=
// NASIL: Yeni bir Console Application aç, aşağıdakini Main() içine yapıştır.
// Ne öğreneceğiz: != "eşit değil" demektir (== 'nin tersi). "şifre 1234'e eşit DEĞİL
//                  olduğu sürece sor" — döngüyü bitiren şey artık bir sayı değil,
//                  kullanıcının yazdığı şey. sifre başta "" (boş yazı) yapılır ki ilk
//                  sınamada bir değeri olsun ve döngüye girilsin.

// --- KAVRAM ---
string sifre = ""; // boş başlangıç: ilk sınamada "" != "1234" doğru, döngüye girilir
while (sifre != "1234")
{
    Console.Write("Şifre: ");
    sifre = Console.ReadLine();
}
Console.WriteLine("Kapı açıldı!");
Console.ReadKey();

// --- SEN YAP ---
// 1) Önce iki yanlış şifre, sonra 1234 gir — şifre kaç kez soruldu?
// 2) Doğru şifre girilince kaç denemede bulunduğunu da yazdır (ipucu: bir sayaç ekle).
