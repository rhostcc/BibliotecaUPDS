using System;

namespace BibliotecaUPDS.Models;

public class Facultad
{
    public string Nombre { get; set; }
    public string Sigla { get; set; }

    public Facultad()
    {
        Nombre = string.Empty;
        Sigla = string.Empty;
    }
}
