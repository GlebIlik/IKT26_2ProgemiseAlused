namespace MethodCall
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Kutsu Counter klassi all olev meetod välja");

            Counter counter = new Counter();
            counter.ShowNumber();
        }

    }
    class Counter
    {
        public int number = 5;

        public void ShowNumber()
        {
            Console.WriteLine(number);
        }
    }
}
