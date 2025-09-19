using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

class Program
{
     static void Main()
    {
        CalcularIvayTotal(2,5);
    }

    static void CalcularIvayTotal(int cantidad, decimal preciounitario)

    {
        decimal subtotal = cantidad * preciounitario;
        decimal iva = subtotal * 0.15m;
        decimal total = subtotal + iva;

        Console.WriteLine($"cantidad:{cantidad}");
        Console.WriteLine($"precio unitario:{preciounitario:f2}");
        Console.WriteLine($"subtotal:{subtotal:f2}");
        Console.WriteLine($"iva(15%): ${iva:F2}");
        Console.WriteLine($"Total a pagar: ${total:F2}");
    }






}