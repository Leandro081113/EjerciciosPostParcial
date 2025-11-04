using System;

namespace EjerciciosPostParcial.Utils
{
    public static class ConsoleHelper
    {
        public static int LeerEntero(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                if (int.TryParse(s, out var v)) return v;
                Console.WriteLine("Entrada inválida. Intente nuevamente.");
            }
        }

        public static decimal LeerDecimal(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                if (decimal.TryParse(s, out var v)) return v;
                Console.WriteLine("Entrada inválida. Intente nuevamente.");
            }
        }

        public static string LeerTexto(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(s)) return s;
                Console.WriteLine("No puede estar vacío. Intente nuevamente.");
            }
        }

        public static DateTime LeerFecha(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                if (DateTime.TryParse(s, out var v)) return v;
                Console.WriteLine("Fecha inválida. Use el formato dd/mm/aaaa.");
            }
        }

        public static void PausaYLimpia()
        {
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
            Console.Clear();
        }
    }
}