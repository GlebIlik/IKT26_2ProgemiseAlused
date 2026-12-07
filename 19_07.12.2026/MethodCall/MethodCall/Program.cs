namespace MethodCall
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Saad valida enda meetodi, kui sisestad numbri");
            Console.WriteLine("Valikud on: for loop(1), while loop(2), liitmine(3) ja vanuse küsimine(4)");
            Console.WriteLine();

            int input = int.Parse(Console.ReadLine());


            //teha menüü, kus on 4 vaikut
            //valikud on:
            //for loop, while loop, liitmine ja vanuse küsimine
            //kui teed ühe valiku, siis viib vastava meetodi juurde
            //kasutada if ja else

            if (input == 1)
            {
                forloop();
            }
            else if (input == 2)
            {
                whileloop();
            }
            else if (input == 3)
            {
                liitmine();
            }
            else if (input == 4)
            {
                VanuseKüsimine();
            }
            else
            {
                Console.WriteLine("Sisestasid midagi valesti!");
            }
        }


        static void liitmine()
        {
            Console.WriteLine("Sisesta esimene number!");
            float number1 = float.Parse(Console.ReadLine());

            Console.WriteLine("Sisesta teine number!");
            float number2 = float.Parse(Console.ReadLine());

            Console.WriteLine( number1 + number2);
        }

        static void VanuseKüsimine()
        {
            Console.WriteLine("Kui vana sa oled?");
            int vanus = int.Parse(Console.ReadLine());
            Console.WriteLine("Sinu vanus on " + vanus);
        }

        static void forloop()
        {
            int loop = 15;

            for (int i = 0; i < loop; i++)
            {
                Console.WriteLine($"Loop {i}");
                Thread.Sleep(500);
                Console.Beep();
            }
        }

        static void whileloop()
        {
            int n = 6;
            int i = 1;
            while (i <= n)
            {
                int m = 1;
                while (m <= i)
                {
                    Console.Write(m + " ");
                    m++;
                }
                Console.WriteLine();
                i++;

            }
        }

    }
}
