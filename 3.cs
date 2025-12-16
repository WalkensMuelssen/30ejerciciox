using System;

class Program
{
    static void Main()
    {
        int opcion;
        double monto, descuento;

        do
        {
            Console.Clear();
            Console.WriteLine("===== EJERCICIO 03 =====");
            Console.WriteLine("Calcular descuento según monto");
            Console.WriteLine("1. Calcular descuento");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.WriteLine("\nIngrese el monto:");
                    monto = double.Parse(Console.ReadLine());

                    if (monto > 100)
                    {
                        descuento = monto * 0.10;
                        Console.WriteLine(
                            "El monto {0} tiene un descuento de {1}",
                            monto, descuento);
                    }
                    else if (monto > 0 && monto <= 100)
                    {
                        descuento = monto * 0.02;
                        Console.WriteLine(
                            "El monto {0} tiene un descuento de {1}",
                            monto, descuento);
                    }
                    else
                    {
                        Console.WriteLine("Error: el monto no puede ser negativo");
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
