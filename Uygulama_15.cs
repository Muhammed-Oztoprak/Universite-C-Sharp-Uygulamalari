namespace Uygulama11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {               
                Console.Write("Kısaltmak istediğiniz metini giriniz: ");
                string metin = Console.ReadLine();

                string[] kelimeler = metin.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                string kisaltma = "";

                foreach (string kelime in kelimeler)
                {
                    kisaltma += char.ToUpper(kelime[0]) + ".";
                }

                Console.WriteLine("\nKısaltma: " + kisaltma);

                
            }
            catch (Exception ex)
            {
                Console.WriteLine("HATA: {0}", ex.ToString());
            }
            finally
            {
                Console.ReadKey();
            }

        }
    }
}
