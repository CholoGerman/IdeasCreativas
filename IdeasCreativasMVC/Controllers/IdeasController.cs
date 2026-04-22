using IdeasCreativasMVC.Models;
using IdeasCreativasMVC.Services;
using IdeasCreativasMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace IdeasCreativasMVC.Controllers;

public class IdeasController : Controller
{
    private readonly DataService _data;
    private readonly SimilarityService _similarity;

    public IdeasController(DataService data, SimilarityService similarity)
    {
        _data = data;
        _similarity = similarity;
    }

    private IActionResult? CheckAuth()
    {
        if (HttpContext.Session.GetString("rol") is null)
            return RedirectToAction("Login", "Auth");
        return null;
    }

    // GET /ideas
    public IActionResult Index(string filtroEquipoId = "todos", string filtroEstado = "todas")
    {
        IActionResult? check = CheckAuth();
        if (check is not null) return check;

        string rol = HttpContext.Session.GetString("rol")!;
        bool esProfesor = rol == "profesor";

        List<Idea> ideas;
        if (esProfesor)
        {
            ideas = filtroEquipoId == "todos"
                ? _data.GetIdeas()
                : _data.GetIdeas().Where(i => i.IdEquipo == int.Parse(filtroEquipoId)).ToList();
        }
        else
        {
            string usuario = HttpContext.Session.GetString("usuario")!;
            Alumno alumno = _data.GetAlumnoByUsuario(usuario)!;
            ideas = alumno.IdEquipo.HasValue
                ? _data.GetIdeasByEquipo(alumno.IdEquipo.Value)
                : [];
        }

        // Apply state filter
        if (filtroEstado == "pendientes")
        {
            ideas = ideas.Where(i => !i.Status.Aprobada && !i.Status.Creativa && !i.Status.BienPlanteada).ToList();
        }
        else if (filtroEstado == "aprobadas")
        {
            ideas = ideas.Where(i => i.Status.Aprobada).ToList();
        }
        else if (filtroEstado == "creativas")
        {
            ideas = ideas.Where(i => i.Status.Creativa && !i.Status.Aprobada).ToList();
        }

        IdeasViewModel vm = new()
        {
            Ideas = ideas.Select(i => new IdeaConEquipo
            {
                Idea = i,
                Equipo = _data.GetEquipoById(i.IdEquipo)
            }).ToList(),
            Equipos = _data.GetEquipos(),
            FiltroEquipoId = filtroEquipoId,
            FiltroEstado = filtroEstado,
            EsProfesor = esProfesor
        };

        return View(vm);
    }

    // POST /ideas/evaluar
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Evaluar(EvaluarIdeaViewModel vm)
    {
        if (HttpContext.Session.GetString("rol") != "profesor")
            return RedirectToAction("Login", "Auth");

        _data.EvaluarIdea(vm.IdeaId, vm.Creativa, vm.BienPlanteada, vm.Aprobada);
        return RedirectToAction("Index", new { filtroEquipoId = vm.FiltroEquipoId, filtroEstado = vm.FiltroEstado });
    }

    // ── AJAX: Analyze similarity for one idea ─────────────────────
    [HttpGet]
    public IActionResult AnalizarSimilitud(int id, double umbral = 0.05)
    {
        if (HttpContext.Session.GetString("rol") is null)
            return Unauthorized();

        // If alumno, exclude own team
        int? excludeTeamId = null;
        string rol = HttpContext.Session.GetString("rol")!;
        if (rol == "alumno")
        {
            string usuario = HttpContext.Session.GetString("usuario")!;
            Alumno? alumno = _data.GetAlumnoByUsuario(usuario);
            excludeTeamId = alumno?.IdEquipo;
        }

        List<SimilarityMatch> matches = _similarity.GetSimilarIdeas(id, umbral, excludeTeamId);
        return Json(matches);
    }

    // ── AJAX: Heatmap matrix (professors only) ────────────────────
    [HttpGet]
    public IActionResult MatrizCalor()
    {
        if (HttpContext.Session.GetString("rol") != "profesor")
            return Unauthorized();

        HeatmapData data = _similarity.GetHeatmapData();
        return Json(data);
    }

    // ── GET: Heatmap page (professors only) ───────────────────────
    public IActionResult Heatmap()
    {
        if (HttpContext.Session.GetString("rol") != "profesor")
            return RedirectToAction("Login", "Auth");

        return View();
    }
}
