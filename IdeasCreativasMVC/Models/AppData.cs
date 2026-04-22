namespace IdeasCreativasMVC.Models;

public class AppData
{
    public List<Alumno> Alumnos { get; set; } = [];
    public List<Profesor> Profesores { get; set; } =
    [
        new Profesor { Id = 100, Usuario = "admin", Password = "admin123", Nombre = "Admin Profesor" }
    ];
    public List<Equipo> Equipos { get; set; } = [];
    public List<Idea> Ideas { get; set; } = [];
    public NextIds NextIds { get; set; } = new();
}

public class NextIds
{
    public int Alumnos { get; set; } = 1;
    public int Equipos { get; set; } = 1;
    public int Ideas { get; set; } = 1;
}
