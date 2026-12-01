using System.Security.Cryptography;

namespace ForLoopArray
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //vaja teha string array
            string[] array = { "H", "e", "l", "l", "o" };
            //kasuta for loopi printimiseks

            for (int i = 0; i < array.Length; i++)
            {
                Console.WriteLine(array[i]);
            }
            Console.WriteLine("_-_-_-_-_-_-_-_-_-_-_-_-_-_-_-");
            //kasutage foreachi, et saada sama tulemuse, mis for loopiga

            foreach (var i in array)
            {
                Console.WriteLine(i);
            }
        }
    }
}
