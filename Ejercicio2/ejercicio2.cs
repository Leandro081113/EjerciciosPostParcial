using System;
using System.Collections.Generic;
using System.Linq;
using EjerciciosPostParcial.Models.Ejercicio2;
using EjerciciosPostParcial.Utils;

namespace EjerciciosPostParcial.Ejercicio2
{
    internal class Program
    {
        public static void EjecutarEjercicio2(string[] args)
        {
            /*Ejercicio 2 – Sistema de empleados
            Implemente una aplicación para gestionar empleados de una empresa.
            Cree una clase Empleado con Id, Nombre, Apellido y SueldoBase.
            Genere las clases hijas EmpleadoPermanente y EmpleadoTemporal, que redefinan el método
            CalcularSueldo() según su modalidad. Un ejemplo podría ser que el empleado permanente tiene un
            extra de antigüedad. */

            /*Defina dentro del main métodos para:
            Agregar un nuevo elemento (de cualquier tipo).
            Modificar los datos de un elemento existente.
            Eliminar un elemento por su Id.*/

            List<Empleado> empleados = new List<Empleado>
            {
                new EmpleadoPermanente(1, "Juan", "Perez", 50000m, 5),
                new EmpleadoTemporal(2, "Ana", "Gomez", 0m, 120, 200m)
            };
            AgregarEmpleado(empleados);
            ModificarEmpleado(empleados);
            EliminarEmpleado(empleados);
            foreach (var empleado in empleados)
            {
                empleado.MostrarDatos();
            }

            

        }

        static void AgregarEmpleado(List<Empleado> lista)
        {
            Console.WriteLine("Seleccione el tipo de empleado a agregar:");
            Console.WriteLine("1. Empleado Permanente | 2. Empleado Temporal");
            int tipo = ConsoleHelper.LeerEntero("Seleccione tipo (1-2): ");

            int id = ConsoleHelper.LeerEntero("Ingrese Id: ");
            string nombre = ConsoleHelper.LeerTexto("Ingrese Nombre: ");
            string apellido = ConsoleHelper.LeerTexto("Ingrese Apellido: ");

            Empleado? nuevoEmpleado = null;

            if (tipo == 1)
            {
                decimal sueldoBase = ConsoleHelper.LeerDecimal("Ingrese Sueldo Base: ");
                int antiguedad = ConsoleHelper.LeerEntero("Ingrese Años de Antigüedad: ");
                nuevoEmpleado = new EmpleadoPermanente(id, nombre, apellido, sueldoBase, antiguedad);
            }
            else if (tipo == 2)
            {
                int horasTrabajadas = ConsoleHelper.LeerEntero("Ingrese Horas Trabajadas: ");
                decimal pagoPorHora = ConsoleHelper.LeerDecimal("Ingrese Pago por Hora: ");
                nuevoEmpleado = new EmpleadoTemporal(id, nombre, apellido, 0m, horasTrabajadas, pagoPorHora);
            }

            if (nuevoEmpleado != null)
            {
                lista.Add(nuevoEmpleado);
                Console.WriteLine("Empleado agregado exitosamente.");
            }
        }
        static void ModificarEmpleado(List<Empleado> lista)
        {
            int id = ConsoleHelper.LeerEntero("Ingrese el Id del empleado a modificar: ");
            var empleado = lista.FirstOrDefault(e => e.Id == id);
            if (empleado != null)
            {
                empleado.Nombre = ConsoleHelper.LeerTexto("Ingrese nuevo Nombre: ");
                empleado.Apellido = ConsoleHelper.LeerTexto("Ingrese nuevo Apellido: ");
                Console.WriteLine("Empleado modificado exitosamente.");
            }
            else
            {
                Console.WriteLine("Empleado no encontrado.");
            }
        }
        
        static void EliminarEmpleado(List<Empleado> lista)
        {
            int id = ConsoleHelper.LeerEntero("Ingrese el Id del empleado a eliminar: ");
            var empleado = lista.FirstOrDefault(e => e.Id == id);
            if (empleado != null)
            {
                lista.Remove(empleado);
                Console.WriteLine("Empleado eliminado exitosamente.");
            }
            else
            {
                Console.WriteLine("Empleado no encontrado.");
            }
        }

    }
}
