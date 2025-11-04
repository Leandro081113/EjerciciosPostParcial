using System;
namespace EjerciciosPostParcial.Models.Ejercicio5
{
    public class CajaAhorro : Cuenta
    {
        protected decimal interesAnual;

        public decimal InteresAnual { get => interesAnual; set => interesAnual = value; }

        public CajaAhorro(int numeroCuenta, string titular, decimal saldo, decimal interesAnual)
            : base(numeroCuenta, titular, saldo)
        {
            InteresAnual = interesAnual;
        }

        public void AplicarInteres()
        {
            decimal interesMensual = (Saldo * InteresAnual) / 12 / 100;
            Saldo += interesMensual;
            Console.WriteLine($"Interés aplicado: {interesMensual:C}. Nuevo saldo: {Saldo:C}");
        }

        public override void MostrarDatos()
        {
            base.MostrarDatos();
            Console.WriteLine($"Interés Anual: {InteresAnual}%");
        }
    }
}
