namespace MeetodiKutsumine
{
    internal class Program
    {
        static void SayHello()
        {
            Console.WriteLine("Hello!");
        }
        static void SayGoodbye()
        {
            Console.WriteLine("Goodbye!");
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Kutsu meetod välja!");

            //tee meetod SayHello ja SayGoodbye
            //Mõlema meetodi sees on tekst, mis ütleb vastavalt
            //Hello ja Goodbye

            Console.ReadLine();

            SayGoodbye();
            SayHello();
        }

    }
}
