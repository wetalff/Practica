using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

class Program
{
    static void Main()
    {
        Console.WriteLine($"{EsPar(8)}");
    }





    static bool EsPar(int numero)
    {
        return numero % 2 == 0;
    }




















}