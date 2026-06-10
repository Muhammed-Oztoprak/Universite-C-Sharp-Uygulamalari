namespace uygulama_14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try // Polimdrom metin 
            {
                while (true)
                {
                    Console.Write("Metin Giriniz:");
                    string metin = Console.ReadLine();
                    string polindrom = "";
                    for (int i = metin.Length - 1; i >= 0; i--)
                    {
                        polindrom  += metin[i].ToString();
                    }
                    if (polindrom  == metin)
                    {

                        Console.WriteLine("Girilen metinin Polindromdur {0}", polindrom );
                    }
                    else
                    {
                        Console.WriteLine("Girilen metin polindrom değildir.");
                    }

                }
                Task.Delay(1000);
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
