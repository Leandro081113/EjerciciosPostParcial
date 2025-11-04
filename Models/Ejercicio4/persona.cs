using System;
namespace EjerciciosPostParcial.Models.Ejercicio4
{
    public class Persona
    {
        protected int id;
        protected string nombre;
        protected int edad;

        public int Id { get => id; set => id = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public int Edad { get => edad; set => edad = value; }

        public Persona(int id, string nombre, int edad)
        {
            Id = id;
            Nombre = nombre;
            Edad = edad;
        }

        public virtual void MostrarDatos()
        {
            Console.WriteLine($"ID: {Id}, Nombre: {Nombre}, Edad: {Edad}");
        }
    }
}