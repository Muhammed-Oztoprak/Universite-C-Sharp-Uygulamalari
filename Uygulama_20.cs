using System;

namespace Uygulama_13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try // Ters Metin uygulaması
            {
                while (true) // İçerisindeki Kodun sonsuz döngüde çalışmasını sağlar
                {
                    Console.Write("Metin Giriniz:");
                    string metin = Console.ReadLine();
                    string Tersmetin = "";
                    for (int i = metin.Length - 1; i >= 0; i--)
                    {
                        Tersmetin += metin[i].ToString();
                    }
                    Console.WriteLine("Girilen metinin tersi: {0}", Tersmetin);
                    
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
