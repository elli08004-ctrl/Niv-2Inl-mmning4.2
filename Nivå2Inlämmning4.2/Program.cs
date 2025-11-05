using System;
using System.Runtime.Serialization.Json;

namespace niv2upg4._2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Skriv in ett heltal.");

            int störst= int.Parse(Console.ReadLine());


            string svar = "";
            while (svar != "n")
            {
                Console.WriteLine("Vill du skriva in ett tal till? (j/n)");
                svar = (Console.ReadLine());
                if (svar == "n")
                {
                    break;
                }
                Console.WriteLine("Skriv in ett till tal");
                int nyttTal = int.Parse(Console.ReadLine());

                if (nyttTal > störst)
                {
                    störst = nyttTal;
                }

            }
            Console.WriteLine($"Det största talet du skrev var {störst}");
        }
    }
}