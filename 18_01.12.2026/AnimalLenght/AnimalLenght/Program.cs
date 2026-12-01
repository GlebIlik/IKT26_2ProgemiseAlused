namespace AnimalLenght
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] loomad = { "koer", "kass", "jänes", 
                "sipelgasiil", "lendorav" };

            int nimePikkus = loomad[0].Length;
            string nimePikkusString = loomad[0];

            for (int i = 0; i < loomad.Length; i++)
            {
                if (nimePikkus < loomad[i].Length)
                {
                    nimePikkus = loomad[i].Length;
                    nimePikkusString = loomad[i];
                }
                int loomadPikkus = AnimalLenght(loomad[i]);
                Console.WriteLine(loomad[i]);
                Console.WriteLine(loomadPikkus);
                Console.WriteLine();
            }
            Console.WriteLine("Pikim nimi oli {0} mille pikkus oli: {1}", nimePikkusString, nimePikkus);
        }

        static int AnimalLenght(string loomad)
        {
            return loomad.Length;
        }
    }
}
