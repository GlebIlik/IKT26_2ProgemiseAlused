using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;
using System.Reflection.Metadata;


namespace FindWord
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sisesta otsitav sõna");
            Console.WriteLine("Kasuta formaati: s--a, " + "Kus - tähendab tundmatud tähte");
            string input = Console.ReadLine();
            WordFinder(input);
        }
        private static void WordFinder(string input)
        {
            Regex regularExp = new Regex(@"\b" + input.Replace("-", "\\w"),
                RegexOptions.Compiled | RegexOptions.IgnoreCase);

            try
            {
                using (StreamReader sr = new StreamReader("C:/Users/opilane/Desktop/lemmad.txt", Encoding.Default))
                {
                    int lineNumber = 0;
                    while (sr.EndOfStream == false)
                    {
                        string line = sr.ReadLine();
                        if (line.Length == input.Length)
                        {
                            MatchCollection matchCollection = regularExp.Matches(line);

                            if (matchCollection.Count > 0)
                            {
                                lineNumber++;
                                Console.WriteLine(lineNumber + " " + line);
                            }
                        }
                    }
                    sr.Close();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Ei ole olemas sellise pikkusega söna");
                Console.WriteLine(e.Message);
                throw;
            }
        }
    }
}
