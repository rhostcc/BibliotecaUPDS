using BibliotecaUPDS.Models;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaUPDS.Controllers
{
    public class LibroController : Controller
    {
        [HttpGet]
        public ActionResult Index() // Lista de libros y boton creacion
        {
            ViewData["Title"] = "Gestion Libros";
            ViewBag.ListaLibros = Repositorios.OrigenDatos.ListaLibros;
            return View();
        }
        [HttpGet]
        public ActionResult Crear()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Crear(Libro libro)
        {
            // Crear nuevo libro
            // Agregar a la lista de libros
            return View();
        }
    }
}
