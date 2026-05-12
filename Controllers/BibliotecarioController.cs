using BibliotecaUPDS.Models;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaUPDS.Controllers
{
    public class BibliotecarioController : Controller
    {
        public List<Bibliotecario> Bibliotecarios;
        public BibliotecarioController()
        {
            Bibliotecarios = new List<Bibliotecario>();
            Bibliotecarios.Add(new Bibliotecario()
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
            ViewData["ListaBibliotecarios"] = "Lista de bibliotecarios";
            return View();
        }
    }
}
