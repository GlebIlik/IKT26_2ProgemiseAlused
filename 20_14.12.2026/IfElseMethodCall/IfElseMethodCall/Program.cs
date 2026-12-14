namespace IfElseMethodCall
{
    internal class Program
    {
        static void Bike()
        {
            Console.WriteLine("kirjuta bike või midagi muud");
            string input = Console.ReadLine();
            if (input=="Bike")
            {
                Console.WriteLine("See on Bike");
            }
            else
            {
                Console.WriteLine("Midagi muud");
            }
        }
        static void Main(string[] args)
        {
            Bike();
        }
    }
}
