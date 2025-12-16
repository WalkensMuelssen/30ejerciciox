using System;

class Program
{
    static void Main()
    {
        int opcion;
        double precio, cantidad, precioVenta, iva, precioBruto, descuento, totalPagar;

        do
        {
            Console.Clear();
            Console.WriteLine("===== EJERCICIO 11 =====");
            Console.WriteLine("Emisión de factura");
            Console.WriteLine("1. Generar factura");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("\nIngrese el precio del artículo: ");
                    precio = double.Parse(Console.ReadLine());

                    Console.Write("Ingrese la cantidad de artículos: ");
                    cantidad = double.Parse(Console.ReadLine());

                    if (precio > 0 && cantidad > 0)
                    {
                        precioVenta = precio * cantidad;
                        iva = Math.Round(precioVenta * 0.15, 2);
                        precioBruto = precioVenta + iva;

                        if (precioBruto >= 50)
                        {
                            descuento = Math.Round(precioBruto * 0.05, 2);
                        }
                        else
                        {
                            descuento = 0;
                        }

                        totalPagar = precioBruto - descuento;

                        Console.WriteLine("\n===== DATOS DE LA FACTURA =====");
                        Console.WriteLine("Precio de venta: " + precioVenta);
                        Console.WriteLine("IVA (15%): " + iva);
                        Console.WriteLine("Precio bruto: " + precioBruto);
                        Console.WriteLine("Descuento: " + descuento);
                        Console.WriteLine("Total a pagar: " + totalPagar);
                    }
                    else
                    {
                        Console.WriteLine("\nError: los valores deben ser positivos");
                    }

                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                    break;

                case 0:
                    Console.WriteLine("\nSaliendo del programa...");
                    break;

                default:
                    Console.WriteLine("\nOpción no válida");
                    Console.ReadKey();
                    break;
            }

        } while (opcion != 0);
    }
}
