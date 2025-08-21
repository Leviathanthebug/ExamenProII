public class Alumno
{
    public string Nombre { get; set; }
    public string NumCuenta { get; set; }
    public string Email { get; set; }

    public Alumno(string nombre, string numCuenta, string email)
    {
        Nombre = nombre;
        NumCuenta = numCuenta;
        Email = email;
    }

}
