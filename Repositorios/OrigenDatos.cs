using System;
using BibliotecaUPDS.Models;

namespace BibliotecaUPDS.Repositorios;

public static class OrigenDatos
{
    public static List<Libro> ListaLibros = new List<Libro>()
    {
        new Libro()
        {
            Titulo = "Programacion en C#",
            ISBN = "ABC123-005",
            SigTop = "PRab1e",
            Autores = new List<Autor>()
            {
                new Autor()
                {
                    Nombre = "Juan Perez",
                    CI = 123456,
                    Correo = "juan@perez.com",
                    Nacionalidad = "Boliviano"
                }
            }
        },
        new Libro()
        {
            Titulo = "Arquitectura de software",
            ISBN = "FDH653-450",
            SigTop = "ARfd1j",
            Autores = new List<Autor>()
            {
                new Autor()
                {
                    Nombre = "Jessica Rojas",
                    CI = 7946325,
                    Correo = "jessica@rojas.com",
                    Nacionalidad = "Argentino"
                }
            }
        },
        new Libro()
        {
            Titulo = "Arquitectura de software",
            ISBN = "FDH653-450",
            SigTop = "ARfd1j",
            Autores = new List<Autor>()
            {
                new Autor()
                {
                    Nombre = "Jessica Rojas",
                    CI = 7946325,
                    Correo = "jessica@rojas.com",
                    Nacionalidad = "Argentino"
                }
            }
        },
    };
    public static List<Estudiante> ListaEstudiantes = new List<Estudiante>();
    public static List<Autor> ListaAutores = new List<Autor>();
    public static List<Prestamo> ListaPrestamos = new List<Prestamo>();
    public static List<Bibliotecario> ListaBibliotecarios = new List<Bibliotecario>();
}
