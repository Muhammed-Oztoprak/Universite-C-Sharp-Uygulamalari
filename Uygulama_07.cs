namespace ornek2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] sayiDizisi = new int[3];

            // 1. Döngü: Kullanıcıdan verileri güvenli bir şekilde alma
            for (int i = 0; i < sayiDizisi.Length; i++)
            {
                try
                {
                    Console.Write("Sayı dizisinin {0}. elemanını giriniz: ", i);
                    string metin = Console.ReadLine();
                    sayiDizisi[i] = Convert.ToInt32(metin);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("HATA: Geçersiz bir sayı girdiniz! ({0})", ex.Message);
                    i--; // Hatalı girerse aynı index'i tekrar sorması için ufak bir hile 😉
                }
            }

            // 2. Döngü: Alınan sayıları toplama
            int toplam = 0;
            for (int i = 0; i < sayiDizisi.Length; i++)
            {
                toplam += sayiDizisi[i];
            }

            // Sonucu ekrana yazdırma
            Console.WriteLine("Dizideki sayıların toplamı: {0}", toplam);
            Console.ReadKey();
        }
    }
}