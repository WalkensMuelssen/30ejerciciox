using System;

class Program
{
    static void Main()
    {
        int opcion;
        double suma, media, numero;
        int x;

        do
        {
            Console.Clear();
            Console.WriteLine("===== EJERCICIO 14 =====");
            Console.WriteLine("Cálculo de la media de 100 números");
            Console.WriteLine("1. Calcular media");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    suma = 0;

                    for (x = 1; x <= 100; x++)
                    {
                        Console.Write("Ingrese el {0}º número: ", x);
                        numero = double.Parse(Console.ReadLine());
                        suma = suma + numero;
                    }

                    media = Math.Round(suma / 100, 2);

                    Console.WriteLine("\nResultado:");
                    Console.WriteLine("La media de los 100 números es: " + media);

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
