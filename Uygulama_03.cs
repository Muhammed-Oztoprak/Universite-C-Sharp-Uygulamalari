namespace uygulama5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            

            try
            {
                int sayi1;
                string metin;
                Console.WriteLine("Bir sayı giriniz");
                metin = Console.ReadLine();
                sayi1 = Convert.ToInt32(metin);
                int sonuc = 1;





                for (int i = 1; i <=sayi1; i++)
                {
                    sonuc *= i;
                }

                Console.WriteLine("kullanıcı'nın girdiği sayının faktöryeli {0} olur.", sonuc);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());

            }
            finally
            {
                Console.ReadKey();
            }
        }
    }
}
