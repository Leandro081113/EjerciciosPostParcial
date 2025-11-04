using System;
namespace EjerciciosPostParcial.Models.Ejercicio4
{
    public class Profesor : Persona
    {
        protected string materia;
        protected decimal sueldo;

        public string Materia { get => materia; set => materia = value; }
        public decimal Sueldo { get => sueldo; set => sueldo = value; }

        public Profesor(int id, string nombre, int edad, string materia, decimal sueldo)
            : base(id, nombre, edad)
        {
            Materia = materia;
            Sueldo = sueldo;
        }

        public override void MostrarDatos()
        {
            base.MostrarDatos();
            Console.WriteLine($"Materia: {Materia}, Sueldo: ${Sueldo}");
        }
    }
}
