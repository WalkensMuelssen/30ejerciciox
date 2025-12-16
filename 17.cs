using System;

class Program
{
    static void Main()
    {
        int opcion;
        double numero, pf;

        do
        {
            Console.Clear();
            Console.WriteLine("===== EJERCICIO 17 =====");
            Console.WriteLine("Verificar si un número tiene parte fraccionaria");
            Console.WriteLine("1. Verificar número");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("\nIngrese un número: ");
                    numero = double.Parse(Console.ReadLine());

                    pf = Math.Truncate(numero);

                    if (numero == pf)
                        Console.WriteLine("El número NO tiene parte fraccionaria.");
                    else
                        Console.WriteLine("El número SÍ tiene parte fraccionaria.");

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
