using System;
namespace EjerciciosPostParcial.Models.Ejercicio2
{
    public class EmpleadoPermanente : Empleado
    {
        protected int antiguedad;
        public int Antiguedad { get => antiguedad; set => antiguedad = value; }

        public EmpleadoPermanente(int id, string nombre, string apellido, decimal sueldoBase, int antiguedad)
            : base(id, nombre, apellido, sueldoBase)
        {
            this.Antiguedad = antiguedad;
        }
        public override decimal CalcularSueldo()
        {
            decimal bonoAntiguedad = SueldoBase * 0.02m * Antiguedad;
            return SueldoBase + bonoAntiguedad;
        }
        public override void MostrarDatos()
        {
            Console.WriteLine($"[{Id}] Empleado Permanente: {Nombre} {Apellido}, Sueldo Base: {SueldoBase:C}, Antigüedad: {Antiguedad} años, Sueldo Total: {CalcularSueldo():C}");
        }
    }


}