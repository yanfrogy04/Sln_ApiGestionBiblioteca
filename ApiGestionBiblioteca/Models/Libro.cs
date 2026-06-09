using System;
using System.Collections.Generic;

namespace ApiGestionBiblioteca.Models;

public partial class Libro
{
    public int Id { get; set; }

    public string Titulo { get; set; } = null!;

    public string NombreUsuario { get; set; } = null!;

    public DateOnly FechaPrestamo { get; set; }

    public bool Devuelto { get; set; }
}
