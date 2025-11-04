using System;
namespace EjerciciosPostParcial.Models.Ejercicio1
{
    public class Auto : Vehiculo
    {
        // Propiedad específica de Auto
        protected int cantidadPuertas;
        public int CantidadPuertas { get => cantidadPuertas; set => cantidadPuertas = value; }

        // Constructor
        public Auto(int id, string marca, string modelo, int anio, int cantidadPuertas)
            : base(id, marca, modelo, anio)
        {
            this.CantidadPuertas = cantidadPuertas;
        }
        public override void MostrarDatos()
        {
            Console.WriteLine($"[{Id}] Auto: {Marca} {Modelo}, Puertas: {cantidadPuertas} " );
        }

        
    }
}