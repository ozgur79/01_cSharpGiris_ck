// BU KOD NE YAPAR?
// Bu kod, klavyeden 1-10 arası bir "şanslı sayı" okur. for döngüsüyle 1'den 10'a kadar
// sayıları alt alta yazar; şanslı sayıya gelince yanına "<-- şanslı sayın" ekler.

// ck0268 — Döngü içinde if: sadece bir turda farklı davranmak
// NASIL: Yeni bir Console Application aç, aşağıdakini Main() içine yapıştır.
// Ne öğreneceğiz: döngünün gövdesine if de konabilir. if her turda yeniden sınanır —
//                  hangi turda koşul doğruysa o turda farklı bir şey yapılır, diğer
//                  turlarda else çalışır.

// --- KAVRAM ---
Console.Write("1-10 arası şanslı sayın: ");
int sansli = Convert.ToInt32(Console.ReadLine());
for (int i = 1; i <= 10; i++)
{
    if (i == sansli) // bu soru her turda yeniden sorulur
        Console.WriteLine(i + " <-- şanslı sayın");
    else
        Console.WriteLine(i);
}
Console.ReadKey();

// --- SEN YAP ---
// 1) 7 gir, sonra 15 gir — 15'te ne oldu? Neden?
// 2) Şanslı sayıdan büyük olan sayıların yanına "(geçti)" yazdır (ipucu: else if).
