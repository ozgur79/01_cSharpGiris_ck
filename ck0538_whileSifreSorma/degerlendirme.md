# Değerlendirme — ck0538

1. `sifre != "1234"` ne zaman doğru, ne zaman yanlıştır?
   (Özgür için: sifre "1234" dışında herhangi bir şeyse doğrudur (döngü sürer); tam
   "1234" ise yanlıştır (döngü biter).)

2. `string sifre = "";` satırında baştaki boş değer neden gerekli?
   (Özgür için: while şartı gövdeden ÖNCE sınanır; ilk sınamada sifre'nin bir değeri
   olmalı. "" 1234'e eşit olmadığı için döngüye girilir.)
