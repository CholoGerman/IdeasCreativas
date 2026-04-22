using System.Text.Json;
using IdeasCreativasMVC.Models;

namespace IdeasCreativasMVC.Services;

public class DataService
{
    private readonly string _filePath;
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public DataService(IWebHostEnvironment env)
    {
        _filePath = Path.Combine(env.ContentRootPath, "Data", "data.json");
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
    }

    // ── Persistencia ─────────────────────────────────────────────
    private AppData Load()
    {
        if (!File.Exists(_filePath))
            return new AppData();

        string json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<AppData>(json, _jsonOptions) ?? new AppData();
    }

    private void Save(AppData data)
    {
        string json = JsonSerializer.Serialize(data, _jsonOptions);
        File.WriteAllText(_filePath, json);
    }

    // ── Alumnos ───────────────────────────────────────────────────
    public Alumno RegisterAlumno(string nombre, string usuario, string password)
    {
        AppData data = Load();
        if (data.Alumnos.Any(a => a.Usuario == usuario))
            throw new InvalidOperationException("El usuario ya existe, intente iniciar sesión.");

        Alumno alumno = new()
        {
            Id = data.NextIds.Alumnos++,
            Nombre = nombre,
            Usuario = usuario,
            Password = password,
            IdEquipo = null
        };
        data.Alumnos.Add(alumno);
        Save(data);
        return alumno;
    }

    public Alumno? GetAlumnoByUsuario(string usuario)
    {
        AppData data = Load();
        return data.Alumnos.FirstOrDefault(a => a.Usuario == usuario);
    }

    public List<Alumno> GetAlumnos() => Load().Alumnos;

    // ── Profesor ──────────────────────────────────────────────────
    public Profesor? GetProfesor(string usuario)
    {
        AppData data = Load();
        return data.Profesores.FirstOrDefault(p => p.Usuario == usuario);
    }

    // ── Equipos ───────────────────────────────────────────────────
    public Equipo CreateEquipo(string nombre)
    {
        AppData data = Load();
        if (data.Equipos.Any(e => e.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Ya existe un equipo con ese nombre.");

        Equipo equipo = new() { Id = data.NextIds.Equipos++, Nombre = nombre };
        data.Equipos.Add(equipo);
        Save(data);
        return equipo;
    }

    public List<Equipo> GetEquipos() => Load().Equipos;

    public Equipo? GetEquipoById(int id) => Load().Equipos.FirstOrDefault(e => e.Id == id);

    public void AsignarAlumno(int alumnoId, int equipoId)
    {
        AppData data = Load();
        Alumno? alumno = data.Alumnos.FirstOrDefault(a => a.Id == alumnoId);
        if (alumno is not null)
        {
            alumno.IdEquipo = equipoId;
            Save(data);
        }
    }

    public void DesvincularAlumno(int alumnoId)
    {
        AppData data = Load();
        Alumno? alumno = data.Alumnos.FirstOrDefault(a => a.Id == alumnoId);
        if (alumno is not null)
        {
            alumno.IdEquipo = null;
            Save(data);
        }
    }

    // ── Ideas ─────────────────────────────────────────────────────
    public Idea PostularIdea(string titulo, string descripcion, int equipoId)
    {
        AppData data = Load();
        Idea idea = new()
        {
            Id = data.NextIds.Ideas++,
            Titulo = titulo,
            Descripcion = descripcion,
            IdEquipo = equipoId,
            Fecha = DateTime.Now,
            Status = new EvaluacionStatus()
        };
        data.Ideas.Add(idea);
        Save(data);
        return idea;
    }

    public void EvaluarIdea(int ideaId, bool? creativa, bool? bienPlanteada, bool? aprobada)
    {
        AppData data = Load();
        Idea? idea = data.Ideas.FirstOrDefault(i => i.Id == ideaId);
        if (idea is not null)
        {
            if (creativa.HasValue) idea.Status.Creativa = creativa.Value;
            if (bienPlanteada.HasValue) idea.Status.BienPlanteada = bienPlanteada.Value;

            // Regla de negocio: solo se puede aprobar si es Creativa Y BienPlanteada.
            // Si se desmarca algún prerequisito, se revoca la aprobación automáticamente.
            bool cumpleRequisitos = idea.Status.Creativa && idea.Status.BienPlanteada;
            if (!cumpleRequisitos)
            {
                idea.Status.Aprobada = false;
            }
            else if (aprobada.HasValue)
            {
                idea.Status.Aprobada = aprobada.Value;
            }

            Save(data);
        }
    }

    public List<Idea> GetIdeas() => Load().Ideas;

    public List<Idea> GetIdeasByEquipo(int equipoId) =>
        Load().Ideas.Where(i => i.IdEquipo == equipoId).ToList();

    public AppData GetAppData() => Load();
}
