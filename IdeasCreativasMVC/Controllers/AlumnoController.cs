using IdeasCreativasMVC.Models;
using IdeasCreativasMVC.Services;
using IdeasCreativasMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace IdeasCreativasMVC.Controllers;

public class AlumnoController : Controller
{
    private readonly DataService _data;

    public AlumnoController(DataService data)
    {
        _data = data;
    }

    private IActionResult? CheckAlumno()
    {
        if (HttpContext.Session.GetString("rol") != "alumno")
            return RedirectToAction("Login", "Auth");
        return null;
    }

    // GET /alumno/dashboard
    public IActionResult Dashboard()
    {
        IActionResult? check = CheckAlumno();
        if (check is not null) return check;

        string usuario = HttpContext.Session.GetString("usuario")!;
        Alumno alumno = _data.GetAlumnoByUsuario(usuario)!;
        Equipo? equipo = alumno.IdEquipo.HasValue ? _data.GetEquipoById(alumno.IdEquipo.Value) : null;

        AlumnoDashboardViewModel vm = new()
        {
            Alumno = alumno,
            Equipo = equipo
        };
        return View(vm);
    }

    // POST /alumno/postular
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Postular(string titulo, string descripcion)
    {
        IActionResult? check = CheckAlumno();
        if (check is not null) return check;

        string usuario = HttpContext.Session.GetString("usuario")!;
        Alumno alumno = _data.GetAlumnoByUsuario(usuario)!;

        if (!alumno.IdEquipo.HasValue)
        {
            TempData["Error"] = "Debes pertenecer a un equipo para postular ideas.";
            return RedirectToAction("Dashboard");
        }

        _data.PostularIdea(titulo, descripcion, alumno.IdEquipo.Value);
        TempData["Exito"] = "¡Idea enviada exitosamente!";
        return RedirectToAction("Dashboard");
    }
}
