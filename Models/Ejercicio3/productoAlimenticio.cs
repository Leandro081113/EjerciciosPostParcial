using System;

namespace EjerciciosPostParcial.Models.Ejercicio3
{
    public class ProductoAlimenticio : Producto
    {
        private DateTime fechaVencimiento;

        public DateTime FechaVencimiento { get => fechaVencimiento; set => fechaVencimiento = value; }

        public ProductoAlimenticio(int id, string nombre, decimal precioBase, DateTime fechaVencimiento)
            : base(id, nombre, precioBase)
        {
            FechaVencimiento = fechaVencimiento;
        }

        public override void MostrarDatos()
        {
            base.MostrarDatos();
            Console.WriteLine($"Fecha de Vencimiento: {FechaVencimiento:dd/MM/yyyy}");
        }
    }
}