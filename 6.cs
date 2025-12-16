using System;

class Program
{
    static void Main()
    {
        int opcion;
        int numero, suma, x;

        do
        {
            Console.Clear();
            Console.WriteLine("===== EJERCICIO 06 =====");
            Console.WriteLine("Suma de los N primeros números naturales");
            Console.WriteLine("1. Calcular suma");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("\nIngrese el número N: ");
                    numero = int.Parse(Console.ReadLine());

                    if (numero > 0)
                    {
                        suma = 0;

                        for (x = 1; x <= numero; x++)
                        {
                            suma = suma + x;
                            Console.WriteLine("n{0}: {1}", x, x);
                        }

                        Console.WriteLine("\nLa suma de la serie es: {0}", suma);
                    }
                    else
                    {
                        Console.WriteLine("\nEl número debe ser mayor que 0");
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
