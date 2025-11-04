using System;
namespace EjerciciosPostParcial.Models.Ejercicio1

{
    public class Camion : Vehiculo
    {
        // Propiedad específica de Camion
        protected int capacidadCarga;
        public int CapacidadCarga { get => capacidadCarga; set => capacidadCarga = value; }


        // Constructor
        public Camion(int id, string marca, string modelo, int anio, int capacidadCarga)
            : base(id, marca, modelo, anio)
        {
            this.CapacidadCarga = capacidadCarga;
        }
        public override void MostrarDatos()
        {
            Console.WriteLine($"[{Id}] Camion: {Marca} {Modelo}, Capacidad de Carga: {capacidadCarga} kg" );
        }
    }
}