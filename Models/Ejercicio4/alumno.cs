using System;
namespace EjerciciosPostParcial.Models.Ejercicio4
{
    public class Alumno : Persona
    {
        protected int legajo;
        protected decimal promedio;

        public int Legajo { get => legajo; set => legajo = value; }
        public decimal Promedio { get => promedio; set => promedio = value; }

        public Alumno(int id, string nombre, int edad, int legajo, decimal promedio)
            : base(id, nombre, edad)
        {
            Legajo = legajo;
            Promedio = promedio;
        }

        public override void MostrarDatos()
        {
            base.MostrarDatos();
            Console.WriteLine($"Legajo: {Legajo}, Promedio: {Promedio}");
        }
    }
}