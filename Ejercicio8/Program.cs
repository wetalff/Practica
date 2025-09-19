using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

//Desarrolla un procedimiento en C# que solicite al usuario ingresar dos datos:
//Un número entero, del cual se desea generar la tabla de multiplicar.
//Un número límite, que indicará hasta qué número se debe multiplicar.
//El procedimiento debe mostrar en pantalla la tabla de multiplicar del número
//ingresado, desde el 1 hasta el límite indicado por el usuario.


class Program
{
    static void Main()
    {
        var Datos = Factores();
        TabladeMult(Datos.numero, Datos.limite);
    }





    static (int numero, int limite) Factores()
    {
        Console.WriteLine("Ingrese el numero el cual quiere generar la tabla de multiplicar: ");
        int numero = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Ingrese el numero el cual quiere marcar el limite de la tabla: ");
        int limite = Convert.ToInt32(Console.ReadLine());

        return ( numero,  limite);

    }

    static void TabladeMult(int numero, int limite)
    {
        Console.WriteLine($"Tabla de multiplicar del numero {numero}");
        for (int i = 1; i <= limite; i++)
        {
            Console.WriteLine($"{numero} * {i} = {numero * i}");
        }

    }


}