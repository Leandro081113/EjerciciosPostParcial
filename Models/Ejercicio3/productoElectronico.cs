using System;

namespace EjerciciosPostParcial.Models.Ejercicio3
{
    public class ProductoElectronico : Producto
    {
        private int mesesGarantia;

        public int MesesGarantia { get => mesesGarantia; set => mesesGarantia = value; }

        public ProductoElectronico(int id, string nombre, decimal precioBase, int mesesGarantia)
            : base(id, nombre, precioBase)
        {
            MesesGarantia = mesesGarantia;
        }

        public override void MostrarDatos()
        {
            base.MostrarDatos();
            Console.WriteLine($"Meses de Garantía: {MesesGarantia}");
        }
    }
}