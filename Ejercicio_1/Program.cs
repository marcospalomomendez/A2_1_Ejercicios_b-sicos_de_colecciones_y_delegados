using System;
/*
     Crea una lista de enteros, 
     añade los números del 1 al 5 y muestra todos 
     los elementos por consola.
 */
class Program
{
    public static void Main()
    {
        var lista = new List<int>();
        lista.Add(1);
        lista.Add(2);
        lista.Add(3);
        lista.Add(4);
        lista.Add(5);
        foreach (var numero in lista)
        {
            Console.WriteLine($"{numero}");
        }
    }
}