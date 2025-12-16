using System;

class Program
{
    static void Main()
    {
        int opcion;
        int contador;
        double num1, num2;
        double suma, resta, multiplicacion, division;

        do
        {
            Console.Clear();
            Console.WriteLine("===== EJERCICIO 19 =====");
            Console.WriteLine("Operaciones básicas con 2 números");
            Console.WriteLine("Se realizan 10 procesos");
            Console.WriteLine("1. Iniciar procesos");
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
                        Console.Write("Ingrese primer número: ");
                        num1 = double.Parse(Console.ReadLine());
                        Console.Write("Ingrese segundo número: ");
                        num2 = double.Parse(Console.ReadLine());

                        suma = num1 + num2;
                        resta = num1 - num2;
                        multiplicacion = num1 * num2;

                        if (num2 != 0)
                            division = Math.Round(num1 / num2, 2);
                        else
                        {
                            Console.WriteLine("No se puede dividir entre cero.");
                            division = 0;
                        }

                        Console.WriteLine("\nResultados:");
                        Console.WriteLine("Suma: " + suma);
                        Console.WriteLine("Resta: " + resta);
                        Console.WriteLine("Multiplicación: " + multiplicacion);
                        Console.WriteLine("División: " + division);

                    } while (contador < 10);

                    Console.WriteLine("\nFinal del proceso.");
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
