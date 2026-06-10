namespace uygulama_17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try // Kullanıcının girdiği metinin ilk harfden başlayarak her satırda bir hark yazan uyg.
            {
                while (true)
                {
                    int[] sayidizisi = new int[5];
                    for (int i = 0; i < sayidizisi.Length; i++)
                    {
                        Console.Write("Dizinin {0}. Elemanını girin:");
                        string metin = Console.ReadLine();
                        sayidizisi[i] = Convert.ToInt32(metin);

                    }
                    for (int i = 0; i < sayidizisi.Length - 1; i++)
                    {
                        for (int k = i + 1; k < sayidizisi.Length; k++)
                        {
                            if (sayidizisi[i] > sayidizisi[k])
                            {
                                int temp = sayidizisi[i];
                                sayidizisi[i] = sayidizisi[k];
                                sayidizisi[k] = sayidizisi[i];
                                sayidizisi[k] = temp;

                            }

                        }

                    }
                    string sayimetin = "";
                    foreach (int sayi in sayidizisi)
                    {
                        sayimetin += sayi.ToString() + "-";
                    }
                    Console.WriteLine("");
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
