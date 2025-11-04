using System;
using System.Collections.Generic;
using System.Linq;
using EjerciciosPostParcial.Models.Ejercicio1;  // Específicamente las clases del Ejercicio1

namespace EjerciciosPostParcial.Ejercicio1
{
    public class Program
    {
        static List<Vehiculo> vehiculos = new List<Vehiculo>
            {
                new Auto(1, "Toyota", "Corolla", 2020, 4),
                new Moto(2, "Honda", "CBR500R", 2019, 500),
                new Camion(3, "Ford", "F-150", 2018, 1000),
            };
        public static void EjecutarEjercicio1(string[] args)
        {
            /*Ejercicio 1 – Gestión de vehículos
            Diseñe un sistema para administrar los vehículos que ingresan a un taller.
            Cree una clase padre Vehiculo con los atributos: Id, Marca, Modelo y Año.
            A partir de ella, crear las clases Auto, Moto y Camion, que agreguen atributos específicos (por
            ejemplo, cantidadPuertas, cilindrada, capacidadCarga).*/

            /*Defina dentro del main métodos para:
            Agregar un nuevo elemento (de cualquier tipo).
            Modificar los datos de un elemento existente.
            Eliminar un elemento por su Id.*/



            // Helpers locales para lectura segura de consola
            static int LeerEntero(string prompt)
            {
                while (true)
                {
                    Console.Write(prompt);
                    var s = Console.ReadLine();
                    if (int.TryParse(s, out var v)) return v;
                    Console.WriteLine("Entrada inválida. Intente nuevamente.");
                }
            }

            static string LeerTexto(string prompt)
            {
                while (true)
                {
                    Console.Write(prompt);
                    var s = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(s)) return s!;
                    Console.WriteLine("No puede estar vacío. Intente nuevamente.");
                }
            }

            AgregarVehiculo(vehiculos);

            ModificarVehiculo(vehiculos);

            EliminarVehiculo(vehiculos);

            foreach (var vehiculo in vehiculos)
            {
                vehiculo.MostrarDatos();
            }




            static void AgregarVehiculo(List<Vehiculo> lista)
            {
                Console.WriteLine("Seleccione el tipo de vehículo a agregar:");
                Console.WriteLine("1. Auto| 2. Moto | 3. Camion");
                int tipo = LeerEntero("Seleccione tipo (1-3): ");

                int id = LeerEntero("Ingrese Id: ");
                string marca = LeerTexto("Ingrese Marca: ");
                string modelo = LeerTexto("Ingrese Modelo: ");
                int anio = LeerEntero("Ingrese Año: ");

                Vehiculo? nuevoVehiculo = null;

                switch (tipo)
                {
                    case 1:
                        int puertas = LeerEntero("Ingrese Cantidad de Puertas: ");
                        nuevoVehiculo = new Auto(id, marca, modelo, anio, puertas);
                        break;
                    case 2:
                        int cilindrada = LeerEntero("Ingrese Cilindrada (cc): ");
                        nuevoVehiculo = new Moto(id, marca, modelo, anio, cilindrada);
                        break;
                    case 3:
                        int capacidad = LeerEntero("Ingrese Capacidad de Carga (kg): ");
                        nuevoVehiculo = new Camion(id, marca, modelo, anio, capacidad);
                        break;
                    default:
                        Console.WriteLine("Tipo de vehículo no válido.");
                        break;
                }
                if (nuevoVehiculo != null)
                {
                    lista.Add(nuevoVehiculo);
                    Console.WriteLine("Vehículo agregado exitosamente.");
                }


            }
            
            static void ModificarVehiculo(List<Vehiculo> lista)
            {
                int id = LeerEntero("Ingrese el Id del vehículo a modificar: ");

                var vehiculo = lista.FirstOrDefault(v => v.Id == id);
                if (vehiculo != null)
                {
                    vehiculo.Marca = LeerTexto("Ingrese nueva Marca: ");
                    vehiculo.Modelo = LeerTexto("Ingrese nuevo Modelo: ");
                    vehiculo.Anio = LeerEntero("Ingrese nuevo Año: ");
                    Console.WriteLine("Vehículo modificado exitosamente.");
                }
                else
                {
                    Console.WriteLine("Vehículo no encontrado.");
                }

            }
            static void EliminarVehiculo(List<Vehiculo> lista)
            {
                int id = LeerEntero("Ingrese el Id del vehículo a eliminar: ");

                var vehiculo = lista.FirstOrDefault(v => v.Id == id);
                if (vehiculo != null)
                {
                    lista.Remove(vehiculo);
                    Console.WriteLine("Vehículo eliminado exitosamente.");
                }
                else
                {
                    Console.WriteLine("Vehículo no encontrado.");
                }
            }
        }
    }
}