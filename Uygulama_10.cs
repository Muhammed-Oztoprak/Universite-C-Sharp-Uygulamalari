namespace uygulama_19
{
    using System.IO;
    internal class Program
    {
            static void Main(string[] args)
            {
            //mevcut bir .txt dosyasından veri okundu.
                String line;
                try
                {
                    StreamReader sr = new StreamReader("C:\\simple.txt");
                    line = sr.ReadLine();
                    while (line != null)
                    {
                        Console.WriteLine(line);
                        line = sr.ReadLine();
                    }
                    sr.Close();
                    Console.ReadLine();
                }
                catch (Exception e)
                {
                    Console.WriteLine("Exception: " + e.Message);
                }
                finally
                {
                    Console.WriteLine("Executing finally block.");
                }
            }
        
    }

}
    

