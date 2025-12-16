using System;

class Program
{
    static void Main()
    {
        int opcion;
        int numero, suma, residuo;

        do
        {
            Console.Clear();
            Console.WriteLine("===== EJERCICIO 10 =====");
            Console.WriteLine("Suma de los dígitos de un número");
            Console.WriteLine("1. Calcular suma de dígitos");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("\nIngrese un número entero positivo: ");
                    numero = int.Parse(Console.ReadLine());

                    if (numero >= 0)
                    {
                        suma = 0;

                        do
                        {
                            residuo = numero % 10;
                            suma += residuo;
                            numero = numero / 10;
                        }
                        while (numero != 0);

                        Console.WriteLine(
                            "\nLa suma de los dígitos es: {0}", suma);
                    }
                    else
                    {
                        Console.WriteLine(
                            "\nEl número debe ser positivo");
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
