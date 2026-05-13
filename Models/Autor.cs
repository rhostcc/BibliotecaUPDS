using System;

namespace BibliotecaUPDS.Models;

public class Autor : Persona
{
    public string Nacionalidad { get; set; }

    public Autor()
    {
        Nacionalidad = string.Empty;
    }
    public override string Mostrar()
    {
        throw new NotImplementedException();
    }
}
