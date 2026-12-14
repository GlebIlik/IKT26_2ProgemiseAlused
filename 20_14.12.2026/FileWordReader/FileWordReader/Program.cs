namespace FileWordReader
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Luuletus");

            FileWordReader();
        }
        static void FileWordReader()
        {
            string line;
            try
            {
                using (StreamReader sr = new StreamReader
                    ("C:/Users/opilane/Desktop/luuletus.txt"))
                {
                    int i = 1;
                    while (sr.EndOfStream == false)
                    {
                        line = sr.ReadLine();
                        int tahtedeArv = line.Count();

                        //tahan, et iga rea ees oleks reanumber

                        //tahan näha iga rea taga tähemärgide arvu

                        Console.WriteLine(i + ". " +line + " " + tahtedeArv);
                        //mida peaks tegema, et hakkaks kuvama faili sisu konsoolis
                        i++;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Faili ei saa lugeda");
                Console.WriteLine(e.Message);
                throw;
            }
        }
    }
}
