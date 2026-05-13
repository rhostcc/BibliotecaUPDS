using System;

namespace BibliotecaUPDS.Models;

public class Carrera
{
    public string Nombre { get; set; }
    public Facultad Facultad { get; set; }

    public Carrera()
    {
        Nombre = string.Empty;
        Facultad = null;
    }
}
