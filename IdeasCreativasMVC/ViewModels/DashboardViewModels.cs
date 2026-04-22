using IdeasCreativasMVC.Models;

namespace IdeasCreativasMVC.ViewModels;

public class ProfesorDashboardViewModel
{
    public List<Equipo> Equipos { get; set; } = [];
    public List<Alumno> Alumnos { get; set; } = [];
    public List<Alumno> AlumnosAsignados { get; set; } = [];
    public int TotalIdeas { get; set; }
}

public class AlumnoDashboardViewModel
{
    public Alumno Alumno { get; set; } = new();
    public Equipo? Equipo { get; set; }
}

public class PostularIdeaViewModel
{
    public string Titulo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
}

public class IdeasViewModel
{
    public List<IdeaConEquipo> Ideas { get; set; } = [];
    public List<Equipo> Equipos { get; set; } = [];
    public string FiltroEquipoId { get; set; } = "todos";
    public string FiltroEstado { get; set; } = "todas";
    public bool EsProfesor { get; set; }
}

public class IdeaConEquipo
{
    public Idea Idea { get; set; } = new();
    public Equipo? Equipo { get; set; }
}

public class EvaluarIdeaViewModel
{
    public int IdeaId { get; set; }
    public bool Creativa { get; set; }
    public bool BienPlanteada { get; set; }
    public bool Aprobada { get; set; }
    public string FiltroEquipoId { get; set; } = "todos";
    public string FiltroEstado { get; set; } = "todas";
}
