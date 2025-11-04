using System;
using System.Collections.Generic;
using System.Linq;
using EjerciciosPostParcial.Models.Ejercicio3;
using EjerciciosPostParcial.Utils;

namespace EjerciciosPostParcial.Ejercicio3
{
    public class Program
    {
        public static void EjecutarEjercicio3(string[] args)
        {
            /*
            Se desea desarrollar un sistema para gestionar el inventario de una tienda.
            Cree una clase padre Producto con los atributos Id, Nombre y PrecioBase.
            A partir de ella, crear las clases hijas ProductoAlimenticio (con FechaVencimiento) y
            ProductoElectronico (con MesesGarantia).
            Extra:
            Listar todo el inventario mostrando el tipo de producto.

            Defina dentro del main métodos para:
            Agregar un nuevo elemento (de cualquier tipo).
            Modificar los datos de un elemento existente.
            Eliminar un elemento por su Id.*/

            List<Producto> inventario = new List<Producto>
            {
                new ProductoAlimenticio(1, "Leche", 1.5m, new DateTime(2024, 12, 31)),
                new ProductoElectronico(2, "Televisor", 500m, 24),
            };

            AgregarProducto(inventario);
            ModificarProducto(inventario);
            EliminarProducto(inventario);
            
            foreach (var producto in inventario)
            {
                producto.MostrarDatos();
            }
        }

        static void AgregarProducto(List<Producto> lista)
        {
            Console.WriteLine("Seleccione el tipo de producto a agregar:");
            Console.WriteLine("1. Producto Alimenticio | 2. Producto Electrónico");
            int tipo = ConsoleHelper.LeerEntero("Seleccione tipo (1-2): ");

            int id = ConsoleHelper.LeerEntero("Ingrese Id: ");
            string nombre = ConsoleHelper.LeerTexto("Ingrese Nombre: ");
            decimal precio = ConsoleHelper.LeerDecimal("Ingrese Precio Base: ");

            Producto? nuevoProducto = null;

            if (tipo == 1)
            {
                DateTime fechaVencimiento = ConsoleHelper.LeerFecha("Ingrese Fecha de Vencimiento (dd/mm/aaaa): ");
                nuevoProducto = new ProductoAlimenticio(id, nombre, precio, fechaVencimiento);
            }
            else if (tipo == 2)
            {
                int mesesGarantia = ConsoleHelper.LeerEntero("Ingrese Meses de Garantía: ");
                nuevoProducto = new ProductoElectronico(id, nombre, precio, mesesGarantia);
            }

            if (nuevoProducto != null)
            {
                lista.Add(nuevoProducto);
                Console.WriteLine("Producto agregado exitosamente.");
            }
        }
        
        static void ModificarProducto(List<Producto> lista)
        {
            int id = ConsoleHelper.LeerEntero("Ingrese el Id del producto a modificar: ");
            var producto = lista.FirstOrDefault(p => p.Id == id);
            if (producto != null)
            {
                producto.Nombre = ConsoleHelper.LeerTexto("Ingrese nuevo Nombre: ");
                producto.PrecioBase = ConsoleHelper.LeerDecimal("Ingrese nuevo Precio Base: $");

                if (producto is ProductoAlimenticio alimenticio)
                {
                    alimenticio.FechaVencimiento = ConsoleHelper.LeerFecha("Ingrese nueva Fecha de Vencimiento (dd/mm/aaaa): ");
                }
                else if (producto is ProductoElectronico electronico)
                {
                    electronico.MesesGarantia = ConsoleHelper.LeerEntero("Ingrese nuevos Meses de Garantía: ");
                }

                Console.WriteLine("Producto modificado exitosamente.");
            }
            else
            {
                Console.WriteLine("Producto no encontrado.");
            }
        }
        
        static void EliminarProducto(List<Producto> lista)
        {
            int id = ConsoleHelper.LeerEntero("Ingrese el Id del producto a eliminar: ");
            var producto = lista.FirstOrDefault(p => p.Id == id);
            if (producto != null)
            {
                lista.Remove(producto);
                Console.WriteLine("Producto eliminado exitosamente.");
            }
            else
            {
                Console.WriteLine("Producto no encontrado.");
            }
        }
    }
}