using System;

class Program
{
    static void Main()
    {
        double catetoA, catetoB, hipotenusa;

        Console.Write("Ingrese primer cateto: ");
        catetoA = double.Parse(Console.ReadLine());

        Console.Write("Ingrese segundo cateto: ");
        catetoB = double.Parse(Console.ReadLine());

        hipotenusa = Math.Round(
            Math.Sqrt(Math.Pow(catetoA, 2) + Math.Pow(catetoB, 2)), 2);

        Console.WriteLine("");
        Console.WriteLine("La hipotenusa es: " + hipotenusa);

        Console.ReadLine();
    }
}
