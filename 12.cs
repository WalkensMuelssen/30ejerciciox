using System;

class Program
{
    static void Main()
    {
        int opcion;
        int x, numero;
        int positivos, negativos, pares, impares;

        do
        {
            Console.Clear();
            Console.WriteLine("===== EJERCICIO 12 =====");
            Console.WriteLine("Clasificación de 50 números");
            Console.WriteLine("1. Ingresar números y clasificar");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    pares = 0;
                    impares = 0;
                    positivos = 0;
                    negativos = 0;

                    for (x = 1; x <= 50; x++)
                    {
                        Console.Write("Ingrese el {0}º número: ", x);
                        numero = int.Parse(Console.ReadLine());

                        if (numero % 2 == 0)
                            pares++;
                        else
                            impares++;

                        if (numero > 0)
                            positivos++;
                        else
                            negativos++;
                    }

                    Console.WriteLine("\nRESULTADOS");
                    Console.WriteLine("Cantidad de números pares: " + pares);
                    Console.WriteLine("Cantidad de números impares: " + impares);
                    Console.WriteLine("Cantidad de números positivos: " + positivos);
                    Console.WriteLine("Cantidad de números negativos: " + negativos);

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
