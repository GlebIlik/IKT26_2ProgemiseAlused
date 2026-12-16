namespace MethodCallWithParam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Vali teema:");
            Console.WriteLine("1. Nimi ja vanus");
            Console.WriteLine("2. Liitmine");
            string choice = Console.ReadLine();
            //Intro meetod tuleb esile kutsuda
            Program pro = new();
            pro.Intro("Mari", 18);
            pro.Intro("Mart", 15);
            pro.Intro("Mort", 63);


            if (choice == "1")
            {
                Console.WriteLine(pro.Intro("Mari", 18));
                Console.WriteLine(pro.Intro("Mart", 15));
                Console.WriteLine(pro.Intro("Mort", 63));
            }
            else if (choice == "2")
            {
                Console.WriteLine("Sisesta esimene number");
                int number1 = int.Parse(Console.ReadLine());
                Console.WriteLine("Sisesta teine number");
                int number2 = int.Parse(Console.ReadLine());

                int sum = pro.Adding(number1, number2);
                Console.WriteLine("Liitmise vastus on: " + sum);
            }
            else
            {
                Console.WriteLine("ERROR");
            }

            //kasutada if ja else, et kutsuda teine meetod, mis teeb liitmist
            //meetodi nimi on Adding

        
        }
        //tuleb teha meetod nimega Intro, milles on parameetrid name ja age muutujad

        public string Intro(string name, int age)
        {
            return $"Minu nimi on {name} ja vanus on {age} aastat";
        }
        public int Adding(int nr1, int nr2)
        {
            return nr1 + nr2;
        }
    }
}
