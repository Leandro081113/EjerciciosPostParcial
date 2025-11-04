using System;
namespace EjerciciosPostParcial.Models.Ejercicio1
{
    public class Moto : Vehiculo
    {
        // Propiedad específica de Moto
        protected int cilindrada ;
        public int Cilindrada { get => cilindrada; set => cilindrada = value; }

        // Constructor
        public Moto(int id, string marca, string modelo, int anio, int cilindrada)
            : base(id, marca, modelo, anio)
        {
            this.Cilindrada = cilindrada;
        }
        public override void MostrarDatos()
        {
            
            Console.WriteLine($"[{Id}] Moto: {Marca} {Modelo}, Cilindrada: {cilindrada} cc" );
        }
    }
}