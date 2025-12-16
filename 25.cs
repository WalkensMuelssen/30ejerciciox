using System;

class Program
{
    static void Main()
    {
        double consumo, descuento, total;
        int c;

        c = 1;
        total = 0;

        do
        {
            Console.Write("Ingrese {0}º consumo: ", c);
            consumo = double.Parse(Console.ReadLine());

            if (consumo > 130)
            {
                descuento = consumo * 0.15;
            }
            else
            {
                descuento = 0;
            }

            consumo = consumo - descuento;
            total = total + consumo;

            c = c + 1;

        } while (c <= 130);

        Console.WriteLine("");
        Console.WriteLine("El total de los consumos es: " + total);
        Console.WriteLine("FIN DEL PROCESO");
        Console.ReadLine();
    }
}
