using System.ComponentModel.DataAnnotations;

namespace Gestor_de_tareas_personal.Models;

public sealed class Tarea
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(60, MinimumLength = 3, ErrorMessage = "El título debe tener entre 3 y 60 caracteres.")]
    public string Titulo { get; set; } = "";

    [Required(ErrorMessage = "La descripción es obligatoria.")]
    [StringLength(250, MinimumLength = 5, ErrorMessage = "La descripción debe tener entre 5 y 250 caracteres.")]
    public string Descripcion { get; set; } = "";

    [Required(ErrorMessage = "La prioridad es obligatoria.")]
    public PrioridadTarea Prioridad { get; set; } = PrioridadTarea.Media;

    [Required(ErrorMessage = "La fecha de vencimiento es obligatoria.")]
    public DateOnly? FechaVencimiento { get; set; }

    public bool Completada { get; set; }

    public DateTime CreadaEnUtc { get; set; } = DateTime.UtcNow;
}

