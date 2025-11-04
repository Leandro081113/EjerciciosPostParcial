using System;

namespace EjerciciosPostParcial.Models.Ejercicio1
{
    public class Vehiculo
    {
        // Propiedades
        protected int anio;
        protected int id;
        protected string? marca;
        protected string? modelo;


        public string? Marca { get => marca; set => marca = value; }
        public string? Modelo { get => modelo; set => modelo = value; }
        public int Id { get => id; set => id = value; }
        public int Anio { get => anio; set => anio = value; }

        // Constructor
        public Vehiculo(int id, string marca, string modelo, int anio)
        {
            Id = id;
            Marca = marca;
            Modelo = modelo;
            Anio = anio;
        }
    public virtual void MostrarDatos()
        {
            Console.WriteLine($"ID: {Id}, Marca: {Marca}, Modelo: {Modelo}, Año: {Anio}");
        }





    }
}