namespace DictionaryCountryCode
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var domains = new Dictionary<string, string>()
            {
                //kaks muutujat on siin, esimene on võti ja teine väärtus
                {"fi", "Finland"},
                {"se", "Sweden"},
                {"de", "Germany"},
                {"fr", "France"},
                {"es", "Spain"},

            };
            //küsi kasutajalt riigikoodi
            //kui kood on sõnastikus, kuva vastav riigi nimi
            //kui koodi ei leidu, kuva teade "sellist riiki ei leitud"
            //kuva foreachi tsükliga kõik riigikoodid ja riikide nimed.

            Console.WriteLine("Palun sisesta riigikood:");
            string input = Console.ReadLine();

            foreach (var domain in domains)
            {
                if (input == domain.Key)
                {
                    Console.WriteLine(domain.Value);
                }
                else
                {
                    Console.WriteLine("Sellist riiki ei leitud!");
                }
            }
            Console.WriteLine("-------------------------------");
            //õpetaja lahendus
            if (domains.ContainsKey(input))
            {
                Console.WriteLine("Riik on:" + domains[input]);
            }
            else
            {
                Console.WriteLine("Sellist riiki ei leitud!");
            }
            
        }
    }
}
