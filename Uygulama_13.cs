namespace uygulama_15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try // kullanıcının girdiği tamsayı değerleri arasından en büyüğünü bulan uyg. **daha önce yapıldı 10. uygulama
            {
                while (true)
                {
                    int[] sayidizisi = new int[5];


                    for (int i = 0; i < sayidizisi.Length; i++)
                    {
                        Console.Write("Dizinin {0}. Elemanını girin:", i);

                        string metin = Console.ReadLine();
                        sayidizisi[i] = Convert.ToInt32(metin);

                    }
                    int enbuyuk = 0;
                    string sayimetin = "";
                    foreach (int sayi in sayidizisi)
                    {
                        if (sayi > enbuyuk)
                        {
                            enbuyuk = sayi;
                        }
                        sayimetin += sayi.ToString() + "-";
                    }
                    Console.WriteLine("Girilen {0} sayııları arasındaki en büyük sayı {1} sayısıdır.", sayimetin.Trim('-'), enbuyuk );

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
