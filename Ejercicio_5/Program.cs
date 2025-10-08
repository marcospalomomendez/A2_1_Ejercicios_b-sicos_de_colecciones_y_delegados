using System;
/*
    Crea un conjunto de números enteros. 
    Añade los números 1, 2, 2, 3, 4, 4, 5. 
    Muestra todos los elementos del conjunto y 
    observa qué ocurre con los duplicados.
 */
class Program
{
    public static void Main()
    {
        var numeros = new HashSet<int> { 1, 2, 2, 3, 4, 4, 5};
        Console.WriteLine(string.Join(", ", numeros));

    }
}