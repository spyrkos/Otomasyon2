namespace Otomasyon
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] Ürunler = { "Fanta", "Kola", "Çikolata" };
            int[] fiyatlar = { 40, 40, 30 };
            int bakiye = 0;
            int toplamKazanc = 0;

            while (true)
            {
                Console.WriteLine("*** Otomat Makinesi ***");
                Console.WriteLine("Ürünler:");
                Console.WriteLine("admin Paneli için '10' yazın");
                for (int i = 0; i < Ürunler.Length; i++)
                {
                    if (Ürunler[i] != null)
                    {
                        Console.WriteLine($"{i} - {Ürunler[i]}: {fiyatlar[i]} Dolar");
                    }
                }
                Console.WriteLine("\nürün numarasını yazın!!):");
                string giris = Console.ReadLine();

                if (giris == "10")
                {
                    Console.Clear();
                    Console.WriteLine("Admin Paneli ** Sifreyi giriniz ** Sp52 Şifre:");
                    string sifre = Console.ReadLine();

                    if (sifre == "Sp52")
                    {
                        while (true)
                        {
                            Console.WriteLine("\n\rAdmin Paneli    \n\r1 - Yeni Urun Ekle    \n\r2 - Urun Sil    \n\r3 - Urun Guncelle     \n\r4 - Toplam Kazanc     \n\r5 - Cikis");
                            string adminSecim = Console.ReadLine();

                            if (adminSecim == "1")
                            {
                                Console.Write("Ürün Adi: ");
                                string yeniürun = Console.ReadLine();
                                Console.Write("Fiyat: ");
                                int yeniFiyat = Convert.ToInt32(Console.ReadLine());

                                bool eklendi = false;
                                for (int i = 0; i < Ürunler.Length; i++)
                                {
                                    if (Ürunler[i] == null)
                                    {
                                        Ürunler[i] = yeniürun;
                                        fiyatlar[i] = yeniFiyat;
                                        eklendi = true;
                                        break;
                                    }
                                }

                                if (!eklendi)
                                {
                                    Array.Resize(ref Ürunler, Ürunler.Length + 1);
                                    Ürunler[Ürunler.Length - 1] = yeniürun;
                                    Array.Resize(ref fiyatlar, fiyatlar.Length + 1);
                                    fiyatlar[fiyatlar.Length - 1] = yeniFiyat;
                                }
                                Console.WriteLine("Ürün eklenmiştir! Bilginize !!");
                            }
                            else if (adminSecim == "2")
                            {
                                for (int i = 0; i < Ürunler.Length; i++)
                                {
                                    if (Ürunler[i] != null)
                                        Console.WriteLine($"{i} - {Ürunler[i]}: {fiyatlar[i]} Dolar");
                                }
                                Console.Write("Sileceğiniz ürün no'yu yazınız:  ");
                                int silNo = Convert.ToInt32(Console.ReadLine());

                                if (silNo >= 0 && silNo < Ürunler.Length && Ürunler[silNo] != null)
                                {
                                    Ürunler[silNo] = null;
                                    fiyatlar[silNo] = 0;
                                    Console.WriteLine("Urun silindi!");
                                }
                                else
                                {
                                    Console.WriteLine("Gecersiz secim!");
                                }
                            }
                            else if (adminSecim == "3")
                            {
                                for (int i = 0; i < Ürunler.Length; i++)
                                {
                                    if (Ürunler[i] != null)
                                        Console.WriteLine($"{i} - {Ürunler[i]}: {fiyatlar[i]} Dolar");
                                }
                                Console.Write("Guncellenecek urun no: ");
                                int guncelNo = Convert.ToInt32(Console.ReadLine());

                                if (guncelNo >= 0 && guncelNo < Ürunler.Length && Ürunler[guncelNo] != null)
                                {
                                    Console.Write("Yeni ürü adını yaz: ");
                                    string yeniAd = Console.ReadLine();
                                    if (yeniAd != "") Ürunler[guncelNo] = yeniAd;

                                    Console.Write("Yeni fiyat ekle: ");
                                    string yeniFiyatStr = Console.ReadLine();
                                    if (yeniFiyatStr != "") fiyatlar[guncelNo] = Convert.ToInt32(yeniFiyatStr);

                                    Console.WriteLine("Urun guncellendi!");
                                }
                                else
                                {
                                    Console.WriteLine("yanlış secim!!");
                                }
                            }
                            else if (adminSecim == "4")
                            {
                                Console.WriteLine($"Toplam Kazanc: {toplamKazanc} Dolar");
                            }
                            else if (adminSecim == "5")
                            {
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Gecersiz secim!");
                            }

                        }
                    }
                    else
                    {
                        Console.WriteLine("Hatali sifre!");
                    }
                }
                else
                {
                    int urunNo;
                    bool gecerli = int.TryParse(giris, out urunNo);
                    if (gecerli && urunNo >= 0 && urunNo < Ürunler.Length && Ürunler[urunNo] != null)
                    {
                        int urunFiyat = fiyatlar[urunNo];
                        bakiye = 0;

                        while (true)
                        {
                            Console.Write($"Para girin ({Ürunler[urunNo]}: {urunFiyat} Dolar): ");
                            bakiye += Convert.ToInt32(Console.ReadLine());

                            if (bakiye >= urunFiyat)
                            {
                                toplamKazanc += urunFiyat;
                                Console.WriteLine($"Afiyet olsun iyi günler! {Ürunler[urunNo]} aldiniz.");
                                if (bakiye > urunFiyat)
                                {
                                    Console.WriteLine($"Para ustu: {bakiye - urunFiyat} Dolar");
                                }
                                bakiye = 0;
                                break;
                            }
                            else
                            {
                                Console.WriteLine($"Yetersiz bakiye! Eksik: {urunFiyat - bakiye} Dolar");
                                Console.WriteLine("1 - Para Ekle, 2 - Iade");
                                string secim = Console.ReadLine();
                                if (secim == "2")
                                {
                                    Console.WriteLine($"Iade: {bakiye} Dolar");
                                    bakiye = 0;
                                    break;
                                }
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Gecersiz urun numarasi!");

                    }
                }
            }
        }
    }
}
