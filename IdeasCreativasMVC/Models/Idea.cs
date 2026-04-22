namespace IdeasCreativasMVC.Models;

public class Idea
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public int IdEquipo { get; set; }
    public DateTime Fecha { get; set; } = DateTime.Now;
    public EvaluacionStatus Status { get; set; } = new();
}

public class EvaluacionStatus
{
    public bool Creativa { get; set; }
    public bool BienPlanteada { get; set; }
    public bool Aprobada { get; set; }
}
