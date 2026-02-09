using System;
using System.Collections.Generic;
using System.Linq;
class Estudiante
{
    public string Nombre;
    public int Edad;
    private List<double> Calificaciones;
    public Estudiante(string nombre, int edad)
    {
        Nombre = nombre;
        Edad = edad;
        Calificaciones = new List<double>();
    }

    public void AgregarCalificacion(double calificacion)
    {
        if (calificacion >= 0 && calificacion <= 100)
        {
            Calificaciones.Add(calificacion);
            Console.WriteLine($"Calificacion {calificacion} agregada a {Nombre}");
        }
        else
        {
            Console.WriteLine("Calificacion fuera de rango o invalida");
        }

    }

    public void EliminarCalificacion(int indice)
    {
        if (indice >= 0 && indice < Calificaciones.Count)
        {
            Console.WriteLine($"Calificacion {Calificaciones[indice]} eliminada ");
            Calificaciones.RemoveAt(indice);
        }
        else
        {
            Console.WriteLine("Indice no valido");
        }

    }
    public void OrdenarCalificaciones()
    {
        Calificaciones.Sort();
        Console.WriteLine("-> Las calificaciones han sido ordenadas.");
    }

    public void MostrarInformacion()
    {
        Console.WriteLine($"Nombre del estudiante: {Nombre} ");
        Console.WriteLine($"Edad del estudinate: {Edad} ");
        foreach (var item in Calificaciones)
        {
            Console.WriteLine($"Calificacion: {item}");
        }
    }
    public double ObtenerPromedio()
    {
        if (Calificaciones.Count == 0)
        {
            return 0.0;
        }
        double suma = 0;
        foreach (double nota in Calificaciones)
        {
            suma += nota;
        }
        return suma / Calificaciones.Count;
    }

}
class Program
{
    static void Main()
    {
        Estudiante estudiante1 = new Estudiante("Alonso", 23);
        estudiante1.AgregarCalificacion(90.3);
        estudiante1.AgregarCalificacion(100.0);
        estudiante1.AgregarCalificacion(82.5);
        estudiante1.AgregarCalificacion(65.9);
        estudiante1.AgregarCalificacion(70.3);

        Console.WriteLine("__________________________________________\n");

        estudiante1.OrdenarCalificaciones();

        double promedio = estudiante1.ObtenerPromedio();
        Console.WriteLine($"Promedio: {promedio}");

        estudiante1.MostrarInformacion();

        Console.WriteLine("__________________________________________\n");
    }
}
