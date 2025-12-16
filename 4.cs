using System;

class Program
{
    static void Main()
    {
        int opcion;
        int tiemposegundos, minutos, segundosrestantes;

        do
        {
            Console.Clear();
            Console.WriteLine("===== EJERCICIO 04 =====");
            Console.WriteLine("Convertir segundos a minutos");
            Console.WriteLine("1. Ingresar tiempo en segundos");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.WriteLine("\nIngrese el tiempo en segundos:");
                    tiemposegundos = int.Parse(Console.ReadLine());

                    if (tiemposegundos > 0 && tiemposegundos < 60)
                    {
                        segundosrestantes = 60 - tiemposegundos;
                        Console.WriteLine(
                            "Le faltan {0} segundos para convertirse en 1 minuto",
                            segundosrestantes);
                    }
                    else if (tiemposegundos >= 60)
                    {
                        minutos = tiemposegundos / 60;
                        segundosrestantes = tiemposegundos % 60;

                        Console.WriteLine(
                            "Equivale a {0} minutos y sobran {1} segundos",
                            minutos, segundosrestantes);
                    }
                    else
                    {
                        Console.WriteLine(
                            "La cantidad de segundos debe ser un número positivo");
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
