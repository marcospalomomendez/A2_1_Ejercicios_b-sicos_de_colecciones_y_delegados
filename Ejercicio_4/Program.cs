using System;
/*
Crea un diccionario que relacione nombres de países (clave) 
con sus capitales (valor). 
Añade al menos tres pares y muestra todas las capitales.
 */
class Program
{
    public static void Main()
    {
        var paises = new Dictionary<String,String>();
       
        paises.Add("España", "Madrid");
        paises.Add("Francia", "París");
        paises.Add("Italia", "Roma");

        foreach (var pais in paises)
        {
            Console.WriteLine($"País: {pais.Key} ------ Capital: {pais.Value}" );
        }
    }
}