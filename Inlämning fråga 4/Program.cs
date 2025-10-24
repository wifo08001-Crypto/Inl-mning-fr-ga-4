using System;
namespace fråga_4
{
    class program
    {
        static void Main(string[] args)
        {
            string lösen;
            do
            {
                Console.WriteLine("Vad är det hemliga lösenordet");
                lösen = Console.ReadLine();
            } 
            while (lösen != "hemligt");
        }
    }
}