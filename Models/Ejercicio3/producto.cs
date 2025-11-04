using System;

namespace EjerciciosPostParcial.Models.Ejercicio3
{
    public class Producto
    {
        protected int id;
        protected string? nombre;
        protected decimal precioBase;

        public int Id { get => id; set => id = value; }
        public string? Nombre { get => nombre; set => nombre = value; }
        public decimal PrecioBase { get => precioBase; set => precioBase = value; }

        public Producto(int id, string nombre, decimal precioBase)
        {
            Id = id;
            Nombre = nombre;
            PrecioBase = precioBase;
        }

        public virtual void MostrarDatos()
        {
            Console.WriteLine($"ID: {Id}, Nombre: {Nombre}, Precio Base: {PrecioBase:C}");
        }
    }
}