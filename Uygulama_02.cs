namespace uygulama4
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
                    if (i % 2 != 0)
                    {
                        sonuc += i;
                    }
                            
                }

                Console.WriteLine("1 ile 10 arasındaki tek sayıların toplamı {0} olur.", sonuc);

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
