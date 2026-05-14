using BibliotecaUPDS.Models;
using BibliotecaUPDS.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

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
            var viewModel = new LibroViewModel
            {
                Titulo = "",
                ISBN = "",
                SigTop = "",
                Autores = Repositorios.OrigenDatos.ListaAutores.Select(
                    a => new SelectListItem
                    {
                        Value = $"{a.CI}",
                        Text = $"{a.Nombre} | {a.CI} | {a.Correo}"
                    }
                ).ToList()
            };
            return View(viewModel);
        }
        [HttpPost]
        public ActionResult Crear(LibroViewModel libroViewModel)
        {
            Autor autorSeleccionado = Repositorios.OrigenDatos.ListaAutores.FirstOrDefault(
                a => a.CI == libroViewModel.AutorCI
            );
            Libro nuevoLibro = new Libro()
            {
                Titulo = libroViewModel.Titulo,  
                ISBN = libroViewModel.ISBN,  
                SigTop = libroViewModel.SigTop,
                Autores = new List<Autor>() { autorSeleccionado }
            };
            Repositorios.OrigenDatos.ListaLibros.Add(nuevoLibro);
            return RedirectToAction(nameof(Index));
        }
    }
}
