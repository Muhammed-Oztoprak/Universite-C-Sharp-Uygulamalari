namespace uygulama20
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try // Kullanıcının girdiği metinin ilk harfden başlayarak her satırda bir hark yazan uyg.
            {
                while (true)
                {
                    Console.Write("Metin Giriniz:");
                    string metin = Console.ReadLine();
                    string sonuc = "";
                    for (int i=0; i<metin.Length; i++)
                    {
                        sonuc += metin[i].ToString();
                        Console.WriteLine(sonuc);

                    }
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
