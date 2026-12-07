namespace DictionaryForeach
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Dictionary ja Foreach");

            //var on muutuja
            //miks on see vajalik
            //kui toimub andmete otsing, siis tavalises nimekirjas 
            //tuleb kogu nimekiri läbi otsida, aga dictionary puhul
            //otsib esimene Key väärtuse abil ülesse ja o kiirem
            //Sobib nt toode ja hinna andmete kuvamiseks
            var domains = new Dictionary<string, string>()
            {
                //kaks muutujat on siin, esimene on võti ja teine väärtus
                {"fi", "Finland"},
                {"se", "Sweden"},
                {"de", "Germany"},
                {"fr", "France"},
                {"es", "Spain"},

            };

            //kasutame foreachi
            int i = 1; 
            foreach (var domain in domains)
            {
                Console.WriteLine($"{domain.Key} - {domain.Value} - {i}");
                i++;
            }

            Console.WriteLine();
            int j = 0;
            foreach (var domain in domains)
            {
                j--;
                Console.WriteLine($"{domain.Key} - {domain.Value} - {j}");
                
            }

        }
    }
}
