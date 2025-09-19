using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

class Program
{
    static void Main() 
    {
        intro();

        double CostoBase = PrecioBase();

        var Datos = CostoconIVA(CostoBase);
        Resultado(CostoBase, Datos.IVA, Datos.PrecioconIVA );

    }





    static void intro()
    {
        Console.WriteLine("Bienvenido a la aplicacion de calculo de precios con IVA 😏");
        Console.ReadKey();
    }

    static double PrecioBase()
    {
        Console.WriteLine("Ingrese el precio base del producto: ");
        double costobase = Convert.ToDouble(Console.ReadLine());
        return costobase;
    }

    static (double IVA, double PrecioconIVA) CostoconIVA(double costobase)
    {
        double IVA = costobase * (15.0 / 100);
        double PrecioconIVA = costobase + IVA;
        return (IVA, PrecioconIVA);

    }

    static void Resultado(double costobase, double IVA, double PrecioconIVA)
    {

        Console.WriteLine("----------------------------------");
        Console.WriteLine("Factura"); 
        Console.WriteLine("----------------------------------");
        Console.WriteLine($"Precio base: {costobase}");
        Console.WriteLine($"IVA del producto: {IVA}");
        Console.WriteLine($"Precio con iva: {PrecioconIVA}");
        Console.WriteLine("----------------------------------");
        
    }





















































}