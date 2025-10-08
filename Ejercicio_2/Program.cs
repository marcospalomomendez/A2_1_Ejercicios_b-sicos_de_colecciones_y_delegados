using System;
/*
     Crea una cola de cadenas. 
     Añade tres nombres y luego elimina (dequeue) 
     y muestra cada uno hasta que la cola esté vacía.
 */
class Program
{
    public static void Main()
    {
        var nombre = new Queue<String>();
        nombre.Enqueue("Marcos");
        nombre.Enqueue("Alejandro");
        nombre.Enqueue("Aaron");

        while (nombre.Count > 0)
        {
            Console.WriteLine(nombre.Dequeue());
        }
        Console.WriteLine("A la cola le quedan " + nombre.Count + " elementos.");

    }
}