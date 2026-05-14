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
                    Nacionalidad = "Boliviana"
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
                    Nacionalidad = "Argentina"
                }
            }
        },
        new Libro()
        {
            Titulo = "Diseno web",
            ISBN = "A253-450",
            SigTop = "ARfd1j",
            Autores = new List<Autor>()
            {
                new Autor()
                {
                    Nombre = "Raul Jimenez",
                    CI = 7946325,
                    Correo = "raul@jimenez.com",
                    Nacionalidad = "Paraguaya"
                }
            }
        },
    };
    public static List<Estudiante> ListaEstudiantes = new List<Estudiante>();
    public static List<Autor> ListaAutores = new List<Autor>()
    {
        new Autor()
        {
            Nombre = "Juan Perez",
            CI = 123456,
            Correo = "juan@perez.com",
            Nacionalidad = "Boliviana"
        },
        new Autor()
        {
            Nombre = "Jessica Rojas",
            CI = 7946325,
            Correo = "jessica@rojas.com",
            Nacionalidad = "Argentina"
        },
        new Autor()
        {
            Nombre = "Raul Jimenez",
            CI = 7946325,
            Correo = "raul@jimenez.com",
            Nacionalidad = "Paraguaya"
        }
    };
    public static List<Prestamo> ListaPrestamos = new List<Prestamo>();
    public static List<Bibliotecario> ListaBibliotecarios = new List<Bibliotecario>();
}
