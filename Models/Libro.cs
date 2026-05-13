using System;
using BibliotecaUPDS.Interfaces;

namespace BibliotecaUPDS.Models;

public class Libro : IMostrable
{
    public string Titulo { get; set; }
    public string ISBN { get; set; }
    public string SigTop { get; set; }

    public Libro()
    {
        Titulo = string.Empty;
        ISBN = string.Empty;
        SigTop = string.Empty;
    }

    public string MostrarInformacion()
    {
        throw new NotImplementedException();
    }

    public void Exportar()
    {
        throw new NotImplementedException();
    }
}
