using System;

class Program
{
    static void Main()
    {
        int opcion;
        double coefA, coefB, coefC;
        double disc;
        double x1, x2;
        double real, imaginaria;

        Console.Title = "Soluciones de la ecuación cuadrática";

        do
        {
            Console.Clear();
            Console.WriteLine("===== EJERCICIO 18 =====");
            Console.WriteLine("Ecuación cuadrática: ax² + bx + c = 0");
            Console.WriteLine("1. Calcular soluciones");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("\nIngrese coeficiente a: ");
                    coefA = double.Parse(Console.ReadLine());

                    if (coefA == 0)
                    {
                        Console.WriteLine("No es una ecuación cuadrática. 'a' debe ser diferente de 0.");
                        Console.ReadKey();
                        break;
                    }

                    Console.Write("Ingrese coeficiente b: ");
                    coefB = double.Parse(Console.ReadLine());

                    Console.Write("Ingrese coeficiente c: ");
                    coefC = double.Parse(Console.ReadLine());

                    disc = Math.Pow(coefB, 2) - 4 * coefA * coefC;

                    if (disc > 0)
                    {
                        x1 = Math.Round((-coefB + Math.Sqrt(disc)) / (2 * coefA), 2);
                        x2 = Math.Round((-coefB - Math.Sqrt(disc)) / (2 * coefA), 2);

                        Console.WriteLine("\nEl discriminante es positivo.");
                        Console.WriteLine("x1 = {0}", x1);
                        Console.WriteLine("x2 = {0}", x2);
                    }
                    else if (disc == 0)
                    {
                        x1 = Math.Round(-coefB / (2 * coefA), 2);

                        Console.WriteLine("\nEl discriminante es cero.");
                        Console.WriteLine("Solución única: x = {0}", x1);
                    }
                    else
                    {
                        real = Math.Round(-coefB / (2 * coefA), 3);
                        imaginaria = Math.Round(Math.Sqrt(-disc) / (2 * coefA), 3);

                        Console.WriteLine("\nEl discriminante es negativo.");
                        Console.WriteLine("x1 = {0} + i({1})", real, imaginaria);
                        Console.WriteLine("x2 = {0} - i({1})", real, imaginaria);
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
