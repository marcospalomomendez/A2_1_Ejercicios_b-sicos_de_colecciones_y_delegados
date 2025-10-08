using System;
/*
    Crea una pila de caracteres. Añade las letras 'A', 'B' y 'C'. 
    Extrae (pop) y muestra cada letra hasta que la pila esté vacía.
 */
class Program
{
    public static void Main()
    {
        var letras = new Stack<String>();
        letras.Push("A");
        letras.Push("B");
        letras.Push("C");

        while (letras.Count > 0)
        {
            Console.WriteLine(letras.Pop());
        }
        Console.WriteLine("A la pila le quedan " + letras.Count + " elementos.");

    }
}