using System;
using BibliotecaUPDS.Models;

namespace BibliotecaUPDS.Repositorios;

public static class OrigenDatos
{
    public static List<Libro> ListaLibros = new List<Libro>();
    public static List<Estudiante> ListaEstudiantes = new List<Estudiante>();
    public static List<Autor> ListaAutores = new List<Autor>();
    public static List<Prestamo> ListaPrestamos = new List<Prestamo>();
    public static List<Bibliotecario> ListaBibliotecarios = new List<Bibliotecario>();
}
