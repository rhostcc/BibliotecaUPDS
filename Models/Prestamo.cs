using System;
using BibliotecaUPDS.Interfaces;

namespace BibliotecaUPDS.Models;

public class Prestamo : IMostrable
{
    public DateTime FechaPrestamo { get; set; }
    public Estudiante Estudiante { get; set; }
    public Bibliotecario Bibliotecario { get; set; }
    public List<Libro> Libros { get; set; }

    public Prestamo()
    {
        FechaPrestamo = DateTime.Now;
        Estudiante = null;
        Bibliotecario = null;
        Libros = new List<Libro>();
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
