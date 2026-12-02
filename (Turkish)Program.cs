using System;

namespace BasitHesapMakinesi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("-*-*-*-*-*-*-* Basit Hesap Makinesi *-*-*-*-*-*-*-");
            Console.WriteLine();

            while (true)
            {
                Console.Write("İşlem seçiniz (+, -, *, /) veya çıkmak için 'q' = ");
                char islem = Convert.ToChar(Console.ReadLine());
                Console.WriteLine();

                if (islem == 'q')
                {
                    Console.WriteLine("Hesap makinesi kapatılıyor...");
                    break;
                }

                Console.Write("Birinci sayıyı giriniz = ");
                double birinciSayi = Convert.ToDouble(Console.ReadLine());
                Console.Write("İkinci sayıyı giriniz = ");
                double ikinciSayi = Convert.ToDouble(Console.ReadLine());

                if (islem == '+')
                {
                    Console.WriteLine("Toplama sonucu = " + (birinciSayi + ikinciSayi));
                }
                else if (islem == '-')
                {
                    Console.WriteLine("Çıkarma sonucu = " + (birinciSayi - ikinciSayi));
                }
                else if (islem == '*')
                {
                    Console.WriteLine("Çarpma sonucu = " + (birinciSayi * ikinciSayi));
                }
                else if (islem == '/')
                {
                    if (ikinciSayi != 0)
                    {
                        Console.WriteLine("Bölme sonucu = " + (birinciSayi / ikinciSayi));
                    }
                    else
                    {
                        Console.WriteLine("Bir sayı 0'a bölünemez.");
                    }
                }
                else
                {
                    Console.WriteLine("Lütfen geçerli bir işlem seçiniz.");
                }
            }
        }
    }
}
