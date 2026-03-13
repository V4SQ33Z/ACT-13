using System;
using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;

List<Dispositivo> dispositivos = new List<Dispositivo>();
Console.WriteLine("¿CUANTOS DISPOSITIVOS DESEA INGRESAR?: ");
int c=int.Parse(Console.ReadLine());

for(int i = 0; i < c; i++)
{
    Dispositivo d=new Dispositivo();
    Console.WriteLine($"\n Dispositivo {i+1}");
    Console.WriteLine("Nombre: "); d.Nombre = Console.ReadLine();
    Console.WriteLine("Prueba 1: ");d.Prueba1=double.Parse(Console.ReadLine());
    Console.WriteLine("Prueba 2: ");d.Prueba2 = double.Parse(Console.ReadLine());
    Console.WriteLine("Prueba 3: ");d.Prueba3 = double.Parse(Console.ReadLine());
    dispositivos.Add(d);
}

double sumaPromedios = 0;
Dispositivo mejor = dispositivos[0];
Console.WriteLine("\n--- LISTADO DE ESTUDIANTES ---");
foreach (Dispositivo e in dispositivos)
{
    e.MostrarDatos();
    sumaPromedios += e.CalcularPromedio();
    if (e.CalcularPromedio() > mejor.CalcularPromedio()) { mejor = e; }
}

Console.WriteLine($"\nPromedio genera:: {sumaPromedios / dispositivos.Count:F2}");
Console.WriteLine("Mejor estudiante:");
mejor.MostrarDatos();



class Dispositivo
{
    public string Nombre;
    public double Prueba1;
    public double Prueba2;
    public double Prueba3;

    public double CalcularPromedio()
    {
        return (Prueba1 + Prueba2 + Prueba3) / 3;
    }

    public string Estado()
    {
        if (CalcularPromedio() >= 80) return "ESTADO OPTIMO";
        else return "NECESITA MANTENIMIENTO";
    }

    public void MostrarDatos()
    {
        Console.WriteLine($"Nombre: {Nombre}  |  Prueba 1: {Prueba1}  |  Prueba 2: {Prueba2}  | Prueba 3: {Prueba3}");
    }
   

} 

