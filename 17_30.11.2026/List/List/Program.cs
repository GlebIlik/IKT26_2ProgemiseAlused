namespace ArrayString
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Tuple");

            //näide 1
            var cities = Tuple.Create("Tallinn", "Pariis", "Rooma", "London", "Helsingi");
            //tuple all on 5 erinevat väärtust ja sellepärast saab 
            //antud juhul 5 item-t sisestada

            Console.WriteLine("Euroopa linn: " + cities.Item2);
            Console.WriteLine("-----------------------------");

            //näide 2
            string[] city = { "Tallinn", "Pariis", "Rooma", "London", "Helsingi" };
            for (int i = 0; i < city.Length; i++)
            {
                Console.WriteLine("Euroopa linnad: " + city[i]);
            }
            //for loopi abil kuvatakse kõik city muutuja all olevad
            //väärtused konsooli. Kui lisad [], siis see tähendab, et
            //muutuja on massiiv e array
            Console.WriteLine("-------------------------------------------------");

            //näide 3
            Console.WriteLine("Europa linn: " + city[2]);

            //näide 4
            Random random = new Random();
            int randomNumber = random.Next(0 - 4);
            Console.WriteLine("Euroopa linn: " + city[randomNumber]);

        }
    }
}
