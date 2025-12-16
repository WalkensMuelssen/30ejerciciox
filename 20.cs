using System;

class Program
{
    static void Main()
    {
        int opcion;
        double numero, cubo, raizcuadrada;
        int contador;

        do
        {
            Console.Clear();
            Console.WriteLine("===== EJERCICIO 20 =====");
            Console.WriteLine("Cubo y raíz cuadrada de un número");
            Console.WriteLine("El proceso termina cuando se ingresa 0");
            Console.WriteLine("1. Iniciar proceso");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    contador = 0;

                    do
                    {
                        contador++;
                        Console.WriteLine("\nPROCESO Nº " + contador);
                        Console.Write("Ingrese un número: ");
                        numero = double.Parse(Console.ReadLine());

                        if (numero != 0)
                        {
                            cubo = Math.Pow(numero, 3);
                            raizcuadrada = Math.Round(Math.Sqrt(numero), 2);

                            Console.WriteLine("El cubo es: " + cubo);
                            Console.WriteLine("La raíz cuadrada es: " + raizcuadrada);
                        }

                    } while (numero != 0);

                    Console.WriteLine("\nFINAL DEL PROCESO");
                    Console.WriteLine("Presione una tecla para continuar...");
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
