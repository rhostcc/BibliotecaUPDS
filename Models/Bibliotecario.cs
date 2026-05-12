using System;

namespace BibliotecaUPDS.Models;

public class Bibliotecario : Persona
{
    public int NumeroContrato { get; set; }
    public string Cargo { get; set; }

    public override string Mostrar()
    {
        return $"Nombre: {Nombre}, CI: {CI}, Correo: {Correo}, NumeroContrato: {NumeroContrato}, Cargo: {Cargo}";
    }
}
