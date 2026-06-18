
using System.Security.Cryptography;

Console.WriteLine("----Fabrica de Agua---");
Console.WriteLine(" ");
Console.WriteLine("Inserte el PPM del Agua.");
double ppm = double.Parse(Console.ReadLine());
double filtro = 0;
while (true)
{
    Console.WriteLine("El nivel de PPM es: " + ppm);
    Console.WriteLine(" ");
    filtro += 1;


    if (filtro >= 5)
    {
        
        double ppmdes = 0.6 * ppm;
        ppm -= ppmdes;
        if (filtro == 5) 
        {
            Console.WriteLine("Filtro desgastado, he bajado a un 6%");
        }
        
    }
    else
    {

        double ppmnue = 0.125 * ppm;
        ppm -= ppmnue;
    }

    if (ppm <= 10.0)
    {
        Console.WriteLine("Agua potable");
        break;

    }
    else if (filtro >= 15)
    {
        Console.WriteLine("El filtro Esta Saturado.");
        break;
    }


}
Console.WriteLine(" ");
Console.WriteLine($"Estatu Final, el nivel de PPM es:   {ppm:F2}");

