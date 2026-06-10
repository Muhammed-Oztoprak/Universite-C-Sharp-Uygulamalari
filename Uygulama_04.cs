namespace uygulama6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                int sonuc = 0;

                for (int i = 1; i <= 10; i++)
                {
                    // Hem 2'ye hem de 3'e tam bölünebilme şartı (yani 6'ya bölünebilenler)
                    if (i % 2 == 0 && i % 3 == 0)
                    {
                        sonuc += i; // Şartı sağlayan sayıyı sonuc değişkenine ekliyoruz
                    }
                }

                Console.WriteLine("1 ile 10 arasındaki hem 2 ye hemde 3 bölünebilen sayıların toplamı {0} olur.", sonuc);
            }
            catch (Exception ex)
            {
                Console.WriteLine("HATA:  {0}", ex.Message);
            }
            finally
            {
                Console.ReadKey();
            }
        }
    }
}