using System;
namespace EjerciciosPostParcial.Models.Ejercicio5
{
    public class Cuenta
    {
        protected int numeroCuenta;
        protected string titular;
        protected decimal saldo;

        public int NumeroCuenta { get => numeroCuenta; set => numeroCuenta = value; }
        public string Titular { get => titular; set => titular = value; }
        public decimal Saldo { get => saldo; set => saldo = value; }

        public Cuenta(int numeroCuenta, string titular, decimal saldo)
        {
            NumeroCuenta = numeroCuenta;
            Titular = titular;
            Saldo = saldo;
        }
        public void Depositar(decimal monto)
        {
            if (monto > 0)
            {
                Saldo += monto;
                Console.WriteLine($"Depósito exitoso. Nuevo saldo: {Saldo:C}");
            }
            else
            {
                Console.WriteLine("El monto a depositar debe ser positivo.");
            }
        }
        public void Retirar(decimal monto)
        {
            if (monto > 0 && monto <= Saldo)
            {
                Saldo -= monto;
                Console.WriteLine($"Retiro exitoso. Nuevo saldo: {Saldo:C}");
            }
            else
            {
                Console.WriteLine("Fondos insuficientes o monto inválido.");
            }
        }
        public virtual void MostrarDatos()
        {
            Console.WriteLine($"Número de Cuenta: {NumeroCuenta}, Titular: {Titular}, Saldo: {Saldo:C}");
        }
    }
}   
