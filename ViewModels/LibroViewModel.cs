using System;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BibliotecaUPDS.ViewModels;

public class LibroViewModel
{
    public string Titulo { get; set; }
    public string ISBN { get; set; }
    public string SigTop { get; set; }
    public int AutorCI { get; set; }
    public List<SelectListItem> Autores { get; set; }
}
