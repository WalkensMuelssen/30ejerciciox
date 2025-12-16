using System;

class Program
{
    static void Main()
    {
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("===== MENÚ =====");
            Console.WriteLine("1. Calcular descuento y sueldo neto");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    double sueldo, sueldoNeto, descuento;

                    Console.Write("Ingrese el sueldo: ");
                    sueldo = double.Parse(Console.ReadLine());

                    if (sueldo >= 0 && sueldo <= 1000)
                    {
                        descuento = sueldo * 0.10;
                        sueldoNeto = sueldo - descuento;
                        Console.WriteLine("Descuento: " + descuento);
                        Console.WriteLine("Sueldo neto: " + sueldoNeto);
                    }
                    else if (sueldo > 1000 && sueldo <= 2000)
                    {
                        descuento = (1000 * 0.10) + ((sueldo - 1000) * 0.05);
                        sueldoNeto = sueldo - descuento;
                        Console.WriteLine("Descuento: " + descuento);
                        Console.WriteLine("Sueldo neto: " + sueldoNeto);
                    }
                    else if (sueldo > 2000)
                    {
                        descuento = (1000 * 0.10) + (1000 * 0.05) + ((sueldo - 2000) * 0.03);
                        sueldoNeto = sueldo - descuento;
                        Console.WriteLine("Descuento: " + descuento);
                        Console.WriteLine("Sueldo neto: " + sueldoNeto);
                    }
                    else
                    {
                        Console.WriteLine("El sueldo no puede ser negativo");
                    }
                    break;

                case 0:
                    Console.WriteLine("Saliendo del programa...");
                    break;

                default:
                    Console.WriteLine("Opción inválida");
                    break;
            }

            Console.WriteLine("\nPresione una tecla para continuar...");
            Console.ReadKey();

        } while (opcion != 0);
    }
}
