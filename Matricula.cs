using System;
using System.Collections.Generic;

public class Matricula : ICalculadoraNota
{
    public Alumno Alumno { get; set; }
    public Asignatura Asignatura { get; set; }
    public List<double> NotasParciales { get; set; }

    public Matricula(Alumno alumno, Asignatura asignatura, List<double> notasParciales)
    {
        Alumno = alumno;
        Asignatura = asignatura;
        NotasParciales = notasParciales;
    }

    public double CalcularNotaFinal()
    {
        double suma = 0;
        foreach (var nota in NotasParciales)
            suma += nota;
        return Math.Min(suma, 100);
    }

    public double CalcularNotaFinal(double n1, double n2, double n3)
    {
        return Math.Min(n1 + n2 + n3, 100);
    }

    public string ObtenerMensajeNota(double notaFinal)
    {
        if (notaFinal < 60) return "Reprobado";
        else if (notaFinal < 80) return "Bueno";
        else if (notaFinal < 90) return "Muy Bueno";
        else return "Sobresaliente";
    }

    public void ValidadorNotas(double n1, double n2, double n3)
    {
        if ((n1 + n2) > 30)
            throw new ArgumentException("La suma de la nota 1 y 2 es mayor a 30");
        if ((n1 + n2 + n3) > 100)
            throw new ArgumentException("La suma total de las notas es mayor a 40");
       
    }
}