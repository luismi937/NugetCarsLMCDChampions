// See https://aka.ms/new-console-template for more information

using NugetCarsLMCD;




Console.WriteLine("Aupa Atleti");
Garaje garaje = new Garaje();
List<Coche> coches = garaje.GetCoches();
foreach (Coche coche in coches)
{
    Console.WriteLine(coche.Marca + " " + coche.Modelo);
}
Console.WriteLine("Fin del programa");