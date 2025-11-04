using System;
namespace EjerciciosPostParcial.Models.Ejercicio5
{
    public class CuentaCorriente : Cuenta
    {
        protected decimal limiteDescubierto;
        protected const decimal TASA_CARGO_DESCUBIERTO = 0.05m;

        public decimal LimiteDescubierto { get => limiteDescubierto; set => limiteDescubierto = value; }

        public CuentaCorriente(int numeroCuenta, string titular, decimal saldo, decimal limiteDescubierto)
            : base(numeroCuenta, titular, saldo)
        {
            LimiteDescubierto = limiteDescubierto;
        }

        public override void MostrarDatos()
        {
            base.MostrarDatos();
            Console.WriteLine($"Límite de Descubierto: {LimiteDescubierto:C}");
        }

        public void ActualizarSaldo()
        {
            if (Saldo < 0)
            {
                decimal cargo = Math.Abs(Saldo) * TASA_CARGO_DESCUBIERTO;
                if ((Saldo - cargo) >= -LimiteDescubierto)
                {
                    Saldo -= cargo;
                    Console.WriteLine($"Se aplicó un cargo por descubierto de {cargo:C}");
                }
                else
                {
                    Console.WriteLine("No se puede aplicar el cargo: excedería el límite de descubierto");
                }
            }
        }
    }
}