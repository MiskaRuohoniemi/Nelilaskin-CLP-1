using System;

namespace Nelilaskin
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Nelilaskin ===");

            // Syötteet
            Console.Write("Anna ensimmäinen luku: ");
            double a = Convert.ToDouble(Console.ReadLine());

            Console.Write("Anna toinen luku: ");
            double b = Convert.ToDouble(Console.ReadLine());

            Console.Write("Valitse laskutoimitus (+, -, *, /): ");
            string op = Console.ReadLine();

            double tulos = 0;

            switch (op)
            {
                case "+":
                    tulos = a + b;
                    break;
                case "-":
                    tulos = a - b;
                    break;
                case "*":
                    tulos = a * b;
                    break;
                case "/":
                    if (b == 0)
                    {
                        Console.WriteLine("Nollalla ei voi jakaa!");
                        return;
                    }
                    tulos = a / b;
                    break;
                default:
                    Console.WriteLine("Tuntematon operaattori.");
                    return;
            }

            Console.WriteLine($"Tulos: {tulos}");
        }
    }
}
