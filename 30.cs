using System;

class Program
{
    static void Main()
    {
        string c1, c2, c3, c4, c5;
        bool correcto = true;

        Console.Write("Ingrese primera clave: ");
        c1 = Console.ReadLine().ToLower();
        if (c1 != "tienes")
            correcto = false;

        Console.Write("Ingrese segunda clave: ");
        c2 = Console.ReadLine().ToLower();
        if (c2 != "que ser")
            correcto = false;

        Console.Write("Ingrese tercera clave: ");
        c3 = Console.ReadLine().ToLower();
        if (c3 != "invitado")
            correcto = false;

        Console.Write("Ingrese cuarta clave: ");
        c4 = Console.ReadLine().ToLower();
        if (c4 != "para")
            correcto = false;

        Console.Write("Ingrese quinta clave: ");
        c5 = Console.ReadLine().ToLower();
        if (c5 != "ingresar")
            correcto = false;

        Console.WriteLine("");

        if (correcto)
        {
            Console.WriteLine("BIENVENIDO A LA FIESTA");
        }
        else
        {
            Console.WriteLine("TE EQUIVOCASTE DE FIESTA");
        }

        Console.ReadLine();
    }
}
