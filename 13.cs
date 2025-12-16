using System;

class Program
{
    static void Main()
    {
        int opcion;
        int numero, factorial, i;

        do
        {
            Console.Clear();
            Console.WriteLine("===== EJERCICIO 13 =====");
            Console.WriteLine("Cálculo del factorial de un número");
            Console.WriteLine("1. Calcular factorial");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("\nIngrese un número: ");
                    numero = int.Parse(Console.ReadLine());

                    if (numero < 0)
                    {
                        Console.WriteLine("No se puede calcular el factorial de un número negativo.");
                    }
                    else
                    {
                        factorial = 1;
                        for (i = 1; i <= numero; i++)
                        {
                            factorial = factorial * i;   // factorial *= i
                        }

                        Console.WriteLine("\nResultado:");
                        Console.WriteLine("{0}! = {1}", numero, factorial);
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
