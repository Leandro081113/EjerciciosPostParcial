using System;
using System.Diagnostics;
using System.IO;

namespace EjerciciosPostParcial
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("\n=== Menú Principal - Ejercicios Post Parcial ===");
                Console.WriteLine("1. Ejercicio 1 - Gestión de Vehículos");
                Console.WriteLine("2. Ejercicio 2 - Sistema de Empleados");
                Console.WriteLine("3. Ejercicio 3 - Gestión de Inventario");
                Console.WriteLine("4. Ejercicio 4 - Sistema de Gestión Académica");
                Console.WriteLine("5. Ejercicio 5 - Sistema Bancario");
                Console.WriteLine("6. Salir");
                Console.Write("\nSeleccione un ejercicio: ");

                if (int.TryParse(Console.ReadLine(), out int opcion))
                {
                    switch (opcion)
                    {
                        case 1:
                            EjecutarPrograma("Ejercicio1");
                            break;
                        case 2:
                            EjecutarPrograma("Ejercicio2");
                            break;
                        case 3:
                            EjecutarPrograma("Ejercicio3");
                            break;
                        case 4:
                            EjecutarPrograma("Ejercicio4");
                            break;
                        case 5:
                            EjecutarPrograma("Ejercicio5");
                            break;
                        case 6:
                            Console.WriteLine("¡Hasta luego!");
                            return;
                        default:
                            Console.WriteLine("Opción no válida");
                            Console.WriteLine("\nPresione cualquier tecla para continuar...");
                            Console.ReadKey();
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Por favor, ingrese un número válido");
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }

        static void EjecutarPrograma(string ejercicio)
        {
            try
            {
                // Ejecutar los ejercicios implementados dentro del mismo ensamblado
                switch (ejercicio.ToLower())
                {
                    case "ejercicio1":
                        EjerciciosPostParcial.Ejercicio1.Program.EjecutarEjercicio1(new string[0]);
                        break;
                    case "ejercicio2":
                        EjerciciosPostParcial.Ejercicio2.Program.EjecutarEjercicio2(new string[0]);
                        break;
                    case "ejercicio3":
                        EjerciciosPostParcial.Ejercicio3.Program.EjecutarEjercicio3(new string[0]);
                        break;
                    case "ejercicio4":
                        EjerciciosPostParcial.Ejercicio4.Program.EjecutarEjercicio4(new string[0]);
                        break;
                    case "ejercicio5":
                        EjerciciosPostParcial.Ejercicio5.Program.EjecutarEjercicio5(new string[0]);
                        break;
                    default:
                        // Si no es un ejercicio integrado, intentar buscar un proyecto específico
                        var proyecto = Directory.EnumerateFiles(ejercicio, "*.csproj", SearchOption.TopDirectoryOnly).FirstOrDefault();
                        if (proyecto == null)
                        {
                            Console.WriteLine($"No se encontró un proyecto ejecutable para '{ejercicio}'.");
                            Console.WriteLine("Si quieres ejecutar un ejercicio dentro del mismo proyecto, llámalo desde el menú o crea un .csproj en la carpeta del ejercicio.");
                            Console.WriteLine("\nPresione cualquier tecla para volver al menú principal...");
                            Console.ReadKey();
                            return;
                        }

                        Console.Clear();
                        var proceso = new Process
                        {
                            StartInfo = new ProcessStartInfo
                            {
                                FileName = "dotnet",
                                Arguments = $"run --project \"{proyecto}\"",
                                UseShellExecute = false,
                                RedirectStandardOutput = true,
                                RedirectStandardError = true,
                                CreateNoWindow = true
                            }
                        };

                        proceso.Start();
                        while (!proceso.StandardOutput.EndOfStream)
                        {
                            Console.WriteLine(proceso.StandardOutput.ReadLine());
                        }
                        proceso.WaitForExit();
                        break;
                }
                Console.WriteLine("\nPresione cualquier tecla para volver al menú principal...");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al ejecutar el ejercicio: {ex.Message}");
                Console.WriteLine("\nPresione cualquier tecla para continuar...");
                Console.ReadKey();
            }
        }
    }
}