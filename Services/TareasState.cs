using Gestor_de_tareas_personal.Models;

namespace Gestor_de_tareas_personal.Services;

public sealed class TareasState
{
    private readonly List<Tarea> _tareas = new();
    private int _nextId = 1;

    public event Action? Changed;

    public IReadOnlyList<Tarea> Tareas => _tareas;

    public TareasState()
    {
        Seed();
    }

    public Tarea? GetById(int id) => _tareas.FirstOrDefault(t => t.Id == id);

    public void Add(Tarea nueva)
    {
        var toAdd = new Tarea
        {
            Id = _nextId++,
            Titulo = nueva.Titulo.Trim(),
            Descripcion = nueva.Descripcion.Trim(),
            Prioridad = nueva.Prioridad,
            FechaVencimiento = nueva.FechaVencimiento,
            Completada = false,
            CreadaEnUtc = DateTime.UtcNow,
        };

        _tareas.Add(toAdd);
        NotifyChanged();
    }

    public bool Update(int id, Tarea updated)
    {
        var existing = GetById(id);
        if (existing is null) return false;

        existing.Titulo = updated.Titulo.Trim();
        existing.Descripcion = updated.Descripcion.Trim();
        existing.Prioridad = updated.Prioridad;
        existing.FechaVencimiento = updated.FechaVencimiento;

        NotifyChanged();
        return true;
    }

    public bool Delete(int id)
    {
        var existing = GetById(id);
        if (existing is null) return false;

        _tareas.Remove(existing);
        NotifyChanged();
        return true;
    }

    public bool ToggleCompletada(int id)
    {
        var existing = GetById(id);
        if (existing is null) return false;

        existing.Completada = !existing.Completada;
        NotifyChanged();
        return true;
    }

    public (int total, int completadas, int pendientes) GetStats()
    {
        var total = _tareas.Count;
        var completadas = _tareas.Count(t => t.Completada);
        var pendientes = total - completadas;
        return (total, completadas, pendientes);
    }

    private void NotifyChanged() => Changed?.Invoke();

    private void Seed()
    {
        Add(new Tarea
        {
            Titulo = "Armar estructura del proyecto",
            Descripcion = "Crear modelo, servicio de estado y páginas principales.",
            Prioridad = PrioridadTarea.Alta,
            FechaVencimiento = DateOnly.FromDateTime(DateTime.Today.AddDays(2)),
        });
        Add(new Tarea
        {
            Titulo = "Diseñar UI responsive",
            Descripcion = "Ajustar layout con Bootstrap y componentes reutilizables.",
            Prioridad = PrioridadTarea.Media,
            FechaVencimiento = DateOnly.FromDateTime(DateTime.Today.AddDays(5)),
        });
        Add(new Tarea
        {
            Titulo = "Escribir documentación",
            Descripcion = "Crear un .md explicando funcionamiento y archivos clave.",
            Prioridad = PrioridadTarea.Baja,
            FechaVencimiento = DateOnly.FromDateTime(DateTime.Today.AddDays(7)),
        });
    }
}

