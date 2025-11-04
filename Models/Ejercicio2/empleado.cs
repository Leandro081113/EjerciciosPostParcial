using System;
namespace EjerciciosPostParcial.Models.Ejercicio2
{
    public class Empleado
    {
        protected int id;
        protected string? nombre;
        protected string? apellido;
        protected decimal sueldoBase;
        public int Id { get => id; set => id = value; }
        public string? Nombre { get => nombre; set => nombre = value; }
        public string? Apellido { get => apellido; set => apellido = value; }
        public decimal SueldoBase
        {
            get => sueldoBase; set => sueldoBase = value;
        }
        public Empleado(int id, string nombre, string apellido, decimal sueldoBase)
        {
            Id = id;
            Nombre = nombre;
            Apellido = apellido;
            SueldoBase = sueldoBase;
        }
        public virtual decimal CalcularSueldo()
        {
            return SueldoBase;
        }
        public virtual void MostrarDatos()
        {
            Console.WriteLine($"[{Id}] Empleado: {Nombre} {Apellido}, Sueldo Base: {SueldoBase:C}");
        }
    }
}