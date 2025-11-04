using System;
using System.Collections.Generic;
using System.Linq;
using EjerciciosPostParcial.Utils;
using EjerciciosPostParcial.Models.Ejercicio4;

namespace EjerciciosPostParcial.Ejercicio4
{
    public class Program
    {
        public static void EjecutarEjercicio4(string[] args)
        {
            /*Ejercicio 4 – Gestión educativa
            Desarrolle un sistema para registrar las personas de una institución educativa.
            Cree la clase padre Persona con Id, Nombre, Edad.
            Crear las clases hijas Alumno (con Legajo y Promedio) y Profesor (con Materia y Sueldo).
            Extra:
            Listado general, diferenciando alumnos y profesores*/

            List<Persona> personas = new List<Persona>
            {
                new Alumno(1, "Luis", 20, 01, 8),
                new Profesor(2, "Marta", 35, "Matemáticas", 45000m)
            };
            AgregarPersona(personas);
            ModificarPersona(personas);
            EliminarPersona(personas);
            foreach (var persona in personas)
            {
                persona.MostrarDatos();
            }   
            
            
        }

        static void AgregarPersona(List<Persona> lista)
        {
            Console.WriteLine("Seleccione el tipo de persona a agregar:");
            Console.WriteLine("1. Alumno | 2. Profesor");
            int tipo = ConsoleHelper.LeerEntero("Seleccione tipo (1-2): ");

            int id = ConsoleHelper.LeerEntero("Ingrese Id: ");
            string nombre = ConsoleHelper.LeerTexto("Ingrese Nombre: ");
            int edad = ConsoleHelper.LeerEntero("Ingrese Edad: ");

            Persona? nuevaPersona = null;

            if (tipo == 1)
            {
                int legajo = ConsoleHelper.LeerEntero("Ingrese Legajo: ");
                decimal promedio = ConsoleHelper.LeerDecimal("Ingrese Promedio: ");
                nuevaPersona = new Alumno(id, nombre, edad, legajo, promedio);
            }
            else if (tipo == 2)
            {
                string materia = ConsoleHelper.LeerTexto("Ingrese Materia: ");
                decimal sueldo = ConsoleHelper.LeerDecimal("Ingrese Sueldo: $");
                nuevaPersona = new Profesor(id, nombre, edad, materia, sueldo);
            }

            if (nuevaPersona != null)
            {
                lista.Add(nuevaPersona);
            }
        }

        static void ModificarPersona(List<Persona> lista)
        {
            int id = ConsoleHelper.LeerEntero("Ingrese Id de la persona a modificar: ");
            var persona = lista.FirstOrDefault(p => p.Id == id);
            if (persona == null)
            {
                Console.WriteLine("Persona no encontrada.");
                return;
            }

            persona.Nombre = ConsoleHelper.LeerTexto("Ingrese nuevo Nombre: ");
            persona.Edad = ConsoleHelper.LeerEntero("Ingrese nueva Edad: ");

            if (persona is Alumno alumno)
            {
                alumno.Legajo = ConsoleHelper.LeerEntero("Ingrese nuevo Legajo: ");
                alumno.Promedio = ConsoleHelper.LeerDecimal("Ingrese nuevo Promedio: ");
            }
            else if (persona is Profesor profesor)
            {
                profesor.Materia = ConsoleHelper.LeerTexto("Ingrese nueva Materia: ");
                profesor.Sueldo = ConsoleHelper.LeerDecimal("Ingrese nuevo Sueldo: $");
            }
        }

        static void EliminarPersona(List<Persona> lista)
        {
            int id = ConsoleHelper.LeerEntero("Ingrese Id de la persona a eliminar: ");
            var persona = lista.FirstOrDefault(p => p.Id == id);
            if (persona != null)
            {
                lista.Remove(persona);
                Console.WriteLine("Persona eliminada exitosamente.");
            }
            else
            {
                Console.WriteLine("Persona no encontrada.");
            }
        }
        
    }
}