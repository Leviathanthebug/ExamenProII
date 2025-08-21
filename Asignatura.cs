public class Asignatura
{
    public string Nombre { get; set; }
    public string Docente { get; set; }
    public string Horario { get; set; }

    public Asignatura(string nombre, string docente, string horario)
    {
        Nombre = nombre;
        Docente = docente;
        Horario = horario;
    }
      
}
