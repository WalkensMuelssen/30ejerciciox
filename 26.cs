using System;

class Program
{
    static void Main()
    {
        int numero, suma, x;
        suma = 0;

        Console.Write("Ingrese el número enésimo (N): ");
        numero = int.Parse(Console.ReadLine());

        if (numero < 8)
        {
            Console.WriteLine("");
            Console.WriteLine("Error: el número ingresado es menor que 8");
        }
        else
        {
            for (x = 8; x <= numero; x++)
            {
                suma = suma + x;
            }

            Console.WriteLine("");
            Console.WriteLine(
                "La suma de la serie desde 8 hasta {0} es: {1}",
                numero, suma
            );
        }

        Console.ReadLine();
    }
}
