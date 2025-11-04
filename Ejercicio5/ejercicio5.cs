using System;
using System.Collections.Generic;
using System.Linq;
using EjerciciosPostParcial.Utils;
using EjerciciosPostParcial.Models.Ejercicio5;

namespace EjerciciosPostParcial.Ejercicio5
{
    public class Program
    {
        public static void EjecutarEjercicio5(string[] args)
        {
            /*Ejercicio 5 – Sistema bancario
                Cree una aplicación para administrar cuentas bancarias.
                Defina la clase Cuenta con NumeroCuenta, Titular y Saldo.
                Clases hijas: CajaAhorro (con tasa de interés) y CuentaCorriente (con límite de descubierto).

                La aplicación deberá permitir:
                Registrar Cuentas.
                Realizar depósitos y extracciones.
                Aplicar intereses o actualizar saldos.
                Listar todas las cuentas mostrando su tipo y saldo.
                Los datos se almacenarán en una List<Cuenta>.
            */


            var cuentas = new List<Cuenta>();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("1. Registrar nueva cuenta");
                Console.WriteLine("2. Modificar cuenta");
                Console.WriteLine("3. Eliminar cuenta");
                Console.WriteLine("4. Realizar depósito");
                Console.WriteLine("5. Realizar retiro");
                Console.WriteLine("6. Aplicar intereses y actualizar saldos");
                Console.WriteLine("7. Listar todas las cuentas");
                Console.WriteLine("8. Volver al menú principal");

                if (int.TryParse(Console.ReadLine(), out int opcion))
                {
                    Console.Clear();
                    switch (opcion)
                    {
                        case 1:
                            AgregarCuenta(cuentas);
                            break;
                        case 2:
                            ModificarCuenta(cuentas);
                            break;
                        case 3:
                            EliminarCuenta(cuentas);
                            break;
                        case 4:
                            RealizarDeposito(cuentas);
                            break;
                        case 5:
                            RealizarRetiro(cuentas);
                            break;
                        case 6:
                            AplicarInteresesOActualizarSaldo(cuentas);
                            break;
                        case 7:
                            ListarCuentas(cuentas);
                            break;
                        case 8:
                            return;
                        default:
                            Console.WriteLine("Opción no válida");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Por favor, ingrese un número válido");
                }

                Console.WriteLine("\nPresione cualquier tecla para continuar...");
                Console.ReadKey();
            }
        }

        public static void AgregarCuenta(List<Cuenta> lista)
        {
            Console.WriteLine("Seleccione el tipo de cuenta a agregar:");
            Console.WriteLine("1. Caja de Ahorro | 2. Cuenta Corriente");
            int tipo = ConsoleHelper.LeerEntero("Seleccione tipo (1-2): ");

            int numeroCuenta = ConsoleHelper.LeerEntero("Ingrese Número de Cuenta: ");
            string titular = ConsoleHelper.LeerTexto("Ingrese Titular: ");

            Cuenta? nuevaCuenta = null;

            if (tipo == 1)
            {
                decimal tasaInteres = ConsoleHelper.LeerDecimal("Ingrese Tasa de Interés (%): ");
                nuevaCuenta = new CajaAhorro(numeroCuenta, titular, 0m, tasaInteres);
            }
            else if (tipo == 2)
            {
                decimal limiteDescubierto = ConsoleHelper.LeerDecimal("Ingrese Límite de Descubierto: $");
                nuevaCuenta = new CuentaCorriente(numeroCuenta, titular, 0m, limiteDescubierto);
            }

            if (nuevaCuenta != null)
            {
                lista.Add(nuevaCuenta);
                Console.WriteLine("Cuenta agregada exitosamente.");
            }
        }

        public static void ModificarCuenta(List<Cuenta> lista)
        {
            int numeroCuenta = ConsoleHelper.LeerEntero("Ingrese el Número de Cuenta a modificar: ");
            var cuenta = lista.FirstOrDefault(c => c.NumeroCuenta == numeroCuenta);

            if (cuenta != null)
            {
                string nuevoTitular = ConsoleHelper.LeerTexto("Ingrese nuevo Titular: ");
                cuenta.Titular = nuevoTitular;
                Console.WriteLine("Cuenta modificada exitosamente.");
            }
            else
            {
                Console.WriteLine("Cuenta no encontrada.");
            }
        }

        public static void EliminarCuenta(List<Cuenta> lista)
        {
            int numeroCuenta = ConsoleHelper.LeerEntero("Ingrese el Número de Cuenta a eliminar: ");
            var cuenta = lista.FirstOrDefault(c => c.NumeroCuenta == numeroCuenta);

            if (cuenta != null)
            {
                lista.Remove(cuenta);
                Console.WriteLine("Cuenta eliminada exitosamente.");
            }
            else
            {
                Console.WriteLine("Cuenta no encontrada.");
            }
        }

        public static void RealizarDeposito(List<Cuenta> lista)
        {
            int numeroCuenta = ConsoleHelper.LeerEntero("Ingrese el Número de Cuenta para depósito: ");
            var cuenta = lista.FirstOrDefault(c => c.NumeroCuenta == numeroCuenta);

            if (cuenta != null)
            {
                decimal monto = ConsoleHelper.LeerDecimal("Ingrese el monto a depositar: $");
                cuenta.Depositar(monto);
                Console.WriteLine("Depósito realizado exitosamente.");
            }
            else
            {
                Console.WriteLine("Cuenta no encontrada.");
            }
        }

        public static void RealizarRetiro(List<Cuenta> lista)
        {
            int numeroCuenta = ConsoleHelper.LeerEntero("Ingrese el Número de Cuenta para retiro: ");
            var cuenta = lista.FirstOrDefault(c => c.NumeroCuenta == numeroCuenta);

            if (cuenta != null)
            {
                decimal monto = ConsoleHelper.LeerDecimal("Ingrese el monto a retirar: $");
                cuenta.Retirar(monto);
                Console.WriteLine("Retiro realizado exitosamente.");
            }
            else
            {
                Console.WriteLine("Cuenta no encontrada.");
            }
        }

        public static void AplicarInteresesOActualizarSaldo(List<Cuenta> lista)
        {
            foreach (var cuenta in lista)
            {
                if (cuenta is CajaAhorro cajaAhorro)
                {
                    cajaAhorro.AplicarInteres();
                }
                else if (cuenta is CuentaCorriente cuentaCorriente)
                {
                    // Cuenta corriente no requiere actualización de intereses
                }
            }
            Console.WriteLine("Intereses aplicados y saldos actualizados exitosamente.");
        }
        
        public static void ListarCuentas(List<Cuenta> lista)
        {
            Console.WriteLine("Listado de Cuentas:");
            foreach (var cuenta in lista)
            {
                cuenta.MostrarDatos();
            }
        }
    }
}