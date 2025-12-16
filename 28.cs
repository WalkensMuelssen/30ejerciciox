using System;

class Program
{
    static void Main()
    {
        double nota1, nota2, promedio;

        Console.Write("Ingrese primera nota: ");
        nota1 = double.Parse(Console.ReadLine());

        Console.Write("Ingrese segunda nota: ");
        nota2 = double.Parse(Console.ReadLine());

        if (nota1 >= 0 && nota1 <= 20 && nota2 >= 0 && nota2 <= 20)
        {
            promedio = (nota1 + nota2) / 2;

            Console.WriteLine("");
            Console.WriteLine("Promedio: " + promedio);

            if (promedio >= 10.5)
            {
                Console.WriteLine("APROBADO");
            }
            else
            {
                Console.WriteLine("DESAPROBADO");
            }
        }
        else
        {
            Console.WriteLine("");
            Console.WriteLine("ERROR: Las notas deben estar entre 0 y 20");
        }

        Console.ReadLine();
    }
}
