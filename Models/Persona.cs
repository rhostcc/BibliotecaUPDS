using System;

namespace BibliotecaUPDS.Models;

public abstract class Persona
{
    private string _nombre;
    public string Nombre
    {
        get { return _nombre; }
        set { _nombre = value; }
    }
    public int CI { get; set; }
    public string Correo { get; set; }

    public abstract string Mostrar();
}
