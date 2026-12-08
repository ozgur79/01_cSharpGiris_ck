// ck0533 SEN YAP çözümü
// 1) int i = 100;
//    while (i >= 0) { Console.Write(i + " "); i -= 10; }   -> 100 90 80 ... 10 0
// 2) Console.WriteLine(i); -> 0 yazar: 1 yazıldıktan sonra i-- ile 0 oldu, koşul
//    yanlış çıktığı için döngü bitti ama i'nin değeri 0 olarak kaldı.
