using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.Write("Nombre del alumno: ");
        string nombre = Console.ReadLine();
        Console.Write("Número de cuenta: ");
        string cuenta = Console.ReadLine();
        Console.Write("Correo institucional: ");
        string correo = Console.ReadLine();

        Alumno alumno = new Alumno(nombre, cuenta, correo);
        Asignatura asignatura = new Asignatura("Programación II", "Ing.Madrid" , "Lunes 10:00-12:00");

        List<double> notas = new List<double>();
        double n1 = 0, n2 = 0, n3 = 0;

        try
        {
            Console.Write("Ingrese nota 1: ");
            n1 = double.Parse(Console.ReadLine());
            Console.Write("Ingrese nota 2: ");
            n2 = double.Parse(Console.ReadLine());
            Console.Write("Ingrese nota 3: ");
            n3 = double.Parse(Console.ReadLine());

            Matricula dummy = new Matricula(alumno, asignatura, new List<double>());
            dummy.ValidadorNotas(n1, n2, n3);

            notas.Add(n1);
            notas.Add(n2);
            notas.Add(n3);
        }
        catch (FormatException)
        {
            Console.WriteLine("Error de formato: Debe ingresar solo números.");
            return;
        }
        catch (ArgumentException e)
        {
            Console.WriteLine($"Error de validación: {e.Message}");
            return;
        }

        Matricula matricula = new Matricula(alumno, asignatura, notas);

        double notaFinal1 = matricula.CalcularNotaFinal();
        double notaFinal2 = matricula.CalcularNotaFinal(n1, n2, n3);

        Console.WriteLine("\nResultados (por interfaz/lista):");
        Console.WriteLine($"Nota final: {notaFinal1}");
        Console.WriteLine($"Mensaje: {matricula.ObtenerMensajeNota(notaFinal1)}");

        Console.WriteLine("\nResultados (por sobrecarga/parámetros):");
        Console.WriteLine($"Nota final: {notaFinal2}");
        Console.WriteLine($"Mensaje: {matricula.ObtenerMensajeNota(notaFinal2)}");
    }
}

