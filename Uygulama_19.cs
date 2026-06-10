namespace uygulama_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try // Asal Sayı Örneği 
            {
                for (; ; ) // İçerisinde ki Kodun sonsuz döngüde çalışmasını sağlar
                {
                    Console.Write("Sayı Giriniz:");
                    string metin = Console.ReadLine();
                    int sayi = Convert.ToInt32(metin);

                    bool asal_mi = true;

                    for (int i = 2; i < sayi; i++)
                    {

                        if (sayi % i == 0)
                        {
                            asal_mi = false;
                        }

                        if (asal_mi == true)
                        {
                            Console.WriteLine("{0} sayı asaldır.", sayi);
                            break; // kod'da stop(Dur) noktası belirler
                        }
                        else
                        {
                            Console.WriteLine("{0} Sayısı asal değildir.", sayi);
                            break;
                        }

                    }
                    Thread.Sleep(1000);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hata: {0}", ex.Message);
            }
            finally
            {
                Console.ReadKey();
            }
        }
    }
}
