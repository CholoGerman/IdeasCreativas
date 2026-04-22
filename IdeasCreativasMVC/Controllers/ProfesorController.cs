using IdeasCreativasMVC.Models;
using IdeasCreativasMVC.Services;
using IdeasCreativasMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace IdeasCreativasMVC.Controllers;

public class ProfesorController : Controller
{
    private readonly DataService _data;

    public ProfesorController(DataService data)
    {
        _data = data;
    }

    private IActionResult CheckProfesor()
    {
        if (HttpContext.Session.GetString("rol") != "profesor")
            return RedirectToAction("Login", "Auth");
        return null!;
    }

    // GET /profesor/dashboard
    public IActionResult Dashboard()
    {
        IActionResult? check = CheckProfesor();
        if (check is not null) return check;

        List<Alumno> alumnos = _data.GetAlumnos();
        ProfesorDashboardViewModel vm = new()
        {
            Equipos = _data.GetEquipos(),
            Alumnos = alumnos,
            AlumnosAsignados = alumnos.Where(a => a.IdEquipo.HasValue).ToList(),
            TotalIdeas = _data.GetIdeas().Count
        };
        return View(vm);
    }

    // POST /profesor/crear-equipo
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CrearEquipo(string nombre)
    {
        IActionResult? check = CheckProfesor();
        if (check is not null) return check;

        try
        {
            _data.CreateEquipo(nombre);
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction("Dashboard");
    }

    // POST /profesor/asignar
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Asignar(int alumnoId, int equipoId)
    {
        IActionResult? check = CheckProfesor();
        if (check is not null) return check;

        _data.AsignarAlumno(alumnoId, equipoId);
        TempData["Exito"] = "Alumno asignado con éxito.";
        return RedirectToAction("Dashboard");
    }

    // POST /profesor/desvincular/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Desvincular(int id)
    {
        IActionResult? check = CheckProfesor();
        if (check is not null) return check;

        _data.DesvincularAlumno(id);
        return RedirectToAction("Dashboard");
    }

    // GET /profesor/reporte
    public IActionResult Reporte()
    {
        IActionResult? check = CheckProfesor();
        if (check is not null) return check;

        string json = System.Text.Json.JsonSerializer.Serialize(
            _data.GetAppData(),
            new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
        return File(System.Text.Encoding.UTF8.GetBytes(json), "application/json",
            $"sic_reporte_{DateTime.Now:yyyyMMddHHmmss}.json");
    }
}
