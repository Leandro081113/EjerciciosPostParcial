using System;
namespace EjerciciosPostParcial.Models.Ejercicio2
{
    public class EmpleadoTemporal : Empleado
    {
        protected int horasTrabajadas;
        protected decimal pagoPorHora;

        public int HorasTrabajadas { get => horasTrabajadas; set => horasTrabajadas = value; }
        public decimal PagoPorHora { get => pagoPorHora; set => pagoPorHora = value; }

        public EmpleadoTemporal(int id, string nombre, string apellido, decimal sueldoBase, int horasTrabajadas, decimal pagoPorHora)
            : base(id, nombre, apellido, sueldoBase)
        {
            HorasTrabajadas = horasTrabajadas;
            PagoPorHora = pagoPorHora;
        }

        public override decimal CalcularSueldo()
        {
            return HorasTrabajadas * PagoPorHora;
        }

        public override void MostrarDatos()
        {
            Console.WriteLine($"[{Id}] Empleado Temporal: {Nombre} {Apellido}, Horas Trabajadas: {HorasTrabajadas}, Pago por Hora: {PagoPorHora:C}, Sueldo Total: {CalcularSueldo():C}");
        }
    }
}
    