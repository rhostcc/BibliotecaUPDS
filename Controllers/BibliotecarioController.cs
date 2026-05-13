using BibliotecaUPDS.Models;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaUPDS.Controllers
{
    public class BibliotecarioController : Controller
    {
        public BibliotecarioController()
        {
            Repositorios.OrigenDatos.ListaBibliotecarios.Add(new Bibliotecario()
            {
                Nombre = "Juan",
                CI = 12345,
                Correo = "juan@gmail.com",
                NumeroContrato = 123,
                Cargo = "Bibliotecario principal"
            });
        }
        // Lista de Bibliotecarios
        [HttpGet]
        public ActionResult Index()
        {
            ViewData["ListaLibros"] = Repositorios.OrigenDatos.ListaLibros;
            return View();
        }
    }
}
