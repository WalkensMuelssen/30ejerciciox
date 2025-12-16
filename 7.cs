using System;

class Program
{
    static void Main()
    {
        int opcion;
        int x, numeroTrabajadores;
        double horasTrabajadas, tarifa, salario, suma;

        do
        {
            Console.Clear();
            Console.WriteLine("===== EJERCICIO 07 =====");
            Console.WriteLine("Suma de salarios de los trabajadores");
            Console.WriteLine("1. Calcular suma de salarios");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    suma = 0;

                    Console.Write("\nIngrese la cantidad de trabajadores: ");
                    numeroTrabajadores = int.Parse(Console.ReadLine());

                    if (numeroTrabajadores > 0)
                    {
                        for (x = 1; x <= numeroTrabajadores; x++)
                        {
                            Console.WriteLine("\nTrabajador {0}", x);
                            Console.Write("Horas trabajadas: ");
                            horasTrabajadas = double.Parse(Console.ReadLine());

                            Console.Write("Tarifa por hora: ");
                            tarifa = double.Parse(Console.ReadLine());

                            salario = horasTrabajadas * tarifa;
                            suma = suma + salario;
                        }

                        Console.WriteLine(
                            "\nLa suma total de los salarios es: {0}", suma);
                    }
                    else
                    {
                        Console.WriteLine(
                            "\nLa cantidad de trabajadores debe ser mayor que 0");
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
