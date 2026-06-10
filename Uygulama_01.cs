namespace uygulama_4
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
                    sonuc += i;
                }

                Console.WriteLine("1 ile 10 arasındaki sayaıların toplamını {0} olur.", sonuc);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

            }
            finally
            {
                Console.ReadKey();
            }
        }
    }
}
