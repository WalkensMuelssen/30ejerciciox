using System;

class Program
{
    static void Main()
    {
        int opcion;
        int suma, producto, x;

        do
        {
            Console.Clear();
            Console.WriteLine("===== EJERCICIO 15 =====");
            Console.WriteLine("Suma y producto de números pares");
            Console.WriteLine("Rango: del 20 al 400 (inclusive)");
            Console.WriteLine("1. Calcular suma y producto");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    suma = 0;
                    producto = 1;

                    for (x = 20; x <= 400; x = x + 2)
                    {
                        suma = suma + x;
                        producto = producto * x;
                    }

                    Console.WriteLine("\nResultados:");
                    Console.WriteLine("La suma es: " + suma);
                    Console.WriteLine("El producto es: " + producto);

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
