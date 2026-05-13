using System;
using BibliotecaUPDS.Interfaces;

namespace BibliotecaUPDS.Models;

public class Estudiante : Persona, IMostrable
{
    public string Matricula;
    public List<Carrera> Carreras;

    public Estudiante()
    {
        Matricula = string.Empty;
        Carreras = new List<Carrera>();
    }

    public void Exportar()
    {
        throw new NotImplementedException();
    }

    public override string Mostrar()
    {
        throw new NotImplementedException();
    }

    public string MostrarInformacion()
    {
        throw new NotImplementedException();
    }
}
