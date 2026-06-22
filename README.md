# Gestor de Tareas Personal (Blazor Server) — Documentación completa

Este proyecto implementa un **gestor de tareas** con **Blazor Server**, cumpliendo el CRUD completo y usando:

- **Modelo + validación**: Data Annotations en `Models/Tarea.cs`.
- **Estado centralizado**: `Services/TareasState.cs` (scoped) como fuente de verdad.
- **UI reactiva**: páginas/componentes se suscriben al evento `Changed` del state service.
- **Componentización**: formulario, lista, filtro, stats y modal como componentes reutilizables.
- **Bootstrap**: responsive y consistente (incluido por el template).

---

## Cómo ejecutar

En la carpeta del proyecto:

```bash
dotnet run
```

Después abrís la URL que imprime la consola.

---

## Pantallas y navegación

La app se navega con rutas y `NavLink`:

- **Home**: `/` (`Components/Pages/Home.razor`)
  - Pantalla de entrada con accesos rápidos a tareas.
- **Listado**: `/tareas` (`Components/Pages/Tareas.razor`)
  - Pantalla principal: estadísticas + filtro + tabla + modal de borrado.
- **Alta**: `/tareas/nueva` (`Components/Pages/TareasNueva.razor`)
  - Formulario para crear una tarea nueva.
- **Edición**: `/tareas/editar/{Id:int}` (`Components/Pages/TareasEditar.razor`)
  - Edita una tarea específica por id (ruta con parámetro).

Menú lateral:

- `Components/Layout/NavMenu.razor` agrega el link “Tareas”.

---

## Estructura del proyecto (qué hace cada archivo/carpeta)

### `Models/` (datos + reglas de validación)

- `Models/Tarea.cs`
  - Entidad **Tarea**.
  - Campos principales:
    - `Titulo`, `Descripcion`, `Prioridad`, `FechaVencimiento`, `Completada`.
  - **Data Annotations**:
    - `[Required]` obliga el ingreso de datos.
    - `[StringLength]` limita longitudes y define mensajes de error.
  - Estas reglas se aplican automáticamente en el formulario gracias a `EditForm`.

- `Models/PrioridadTarea.cs`
  - Enum `Baja/Media/Alta` para el selector de prioridad del formulario.

- `Models/FiltroEstadoTareas.cs`
  - Enum `Todas/Pendientes/Completadas` para el filtro del listado.

### `Services/` (estado, CRUD y notificación reactiva)

- `Services/TareasState.cs`
  - Es el **State Service** (registrado como `scoped`).
  - Es la **fuente de verdad**: guarda en memoria la lista de tareas.
  - Responsabilidades:
    - Mantener `_tareas` (lista privada) y exponer `Tareas` como solo lectura.
    - Generar ids (`_nextId`).
    - Implementar el CRUD y el toggle:
      - `Add`, `Update`, `Delete`, `ToggleCompletada`.
    - Calcular estadísticas:
      - `GetStats()` retorna `(total, completadas, pendientes)`.
    - Notificar cambios:
      - Evento `Changed` + `NotifyChanged()` se ejecuta en cada operación.

### `Components/Pages/` (pantallas con rutas)

- `Components/Pages/Tareas.razor` (pantalla principal)
  - **Qué muestra**:
    - Header con título + `<TareasStats />`.
    - `<TareasFiltro />` para filtrar por estado.
    - `<TareasLista />` para renderizar la tabla.
    - `<ConfirmModal />` para eliminar.
  - **Cómo reacciona a cambios**:
    - Se suscribe a `State.Changed` en `OnInitialized()`.
    - Cuando cambia el estado, recalcula y re-renderiza.
  - **Lógica local de UI**:
    - `filtro`: estado del filtro.
    - `filtered`: lista ya filtrada/ordenada.
    - `deleteModalOpen`, `toDelete`, `isDeleting`: control del modal.
  - **Bloques importantes**:
    - `Recompute()`: filtra + ordena (pendientes primero, luego vencimiento, etc.).
    - `Toggle(id)`: llama a `State.ToggleCompletada(id)`.
    - `AskDelete(tarea)`: abre el modal y guarda la tarea a borrar.
    - `ConfirmDelete()`: llama a `State.Delete(id)` y cierra el modal.

- `Components/Pages/TareasNueva.razor` (alta)
  - Crea un `model` (tipo `Tarea`) y lo entrega a `<TareaForm />`.
  - Al enviar el form (válido):
    - `State.Add(model)`
    - Navega a `/tareas`.

- `Components/Pages/TareasEditar.razor` (edición)
  - Parámetro de ruta:
    - `[Parameter] public int Id { get; set; }`
  - Busca la tarea:
    - `State.GetById(Id)`
  - Si no existe: muestra aviso “No se encontró…”.
  - Si existe: crea una **copia editable** (`model`) para editar sin tocar la lista hasta guardar.
  - Al guardar (válido):
    - `State.Update(Id, model)`
    - Navega a `/tareas`.

### `Components/Tareas/` (componentes reutilizables)

- `Components/Tareas/TareasStats.razor`
  - Renderiza badges con estadísticas (total/completadas/pendientes).
  - Se suscribe a `State.Changed` para actualizar en tiempo real.

- `Components/Tareas/TareasFiltro.razor`
  - Tres botones (Todas/Pendientes/Completadas).
  - Expone `Value` y `ValueChanged` para comunicación padre → hijo y viceversa.

- `Components/Tareas/TareasLista.razor`
  - Tabla responsive (`table-responsive`) con:
    - Título + descripción (truncada)
    - Prioridad (badge)
    - Vencimiento
    - Estado (badge)
    - Acciones (Toggle / Editar / Eliminar)
  - No modifica datos directamente:
    - Dispara callbacks `OnToggle` y `OnDeleteRequest` y la página decide qué hacer.

- `Components/Tareas/TareaForm.razor`
  - Form reutilizable para **alta y edición**.
  - Bloques principales:
    - `<EditForm>` con `OnValidSubmit` (solo se dispara si el modelo es válido).
    - `<DataAnnotationsValidator />` habilita DataAnnotations.
    - `<ValidationMessage />` por campo + `<ValidationSummary />`.
  - Recibe:
    - `Model`: la tarea a editar
    - `OnValidSubmit`: acción del padre (crear/guardar)
    - `OnCancel`: volver sin cambios

### `Components/Shared/` (componentes genéricos)

- `Components/Shared/ConfirmModal.razor`
  - Modal de confirmación **sin JS externo**:
    - Se renderiza solo si `IsOpen` es `true`.
    - Usa markup compatible con Bootstrap (`modal` y `modal-backdrop`).
  - Comunica acciones:
    - `OnCancel`, `OnConfirm`.

### `wwwroot/` (estilos)

- `wwwroot/app.css`
  - Ajuste mínimo para que el backdrop del modal se vea correcto.

---

## Flujo de datos (cómo se mueven los datos)

La idea central es: **la UI no “guarda” datos permanentes**; la fuente de verdad es `TareasState`.

### Alta

1. Usuario completa el formulario en `/tareas/nueva`.
2. `TareaForm` valida con DataAnnotations.
3. Si es válido, la página llama `State.Add(model)`.
4. `TareasState` agrega la tarea y dispara `Changed`.
5. `Tareas.razor` y `TareasStats.razor` (suscritos al evento) se actualizan.

### Edición

1. Usuario abre `/tareas/editar/{id}`.
2. Se carga una copia editable del modelo.
3. Al guardar: `State.Update(id, model)` + `Changed` + refresco automático.

### Toggle

1. Usuario toca “Toggle” en la tabla.
2. Se ejecuta `State.ToggleCompletada(id)`.
3. Se dispara `Changed` y se recalcula el listado.

### Borrado (modal)

1. Usuario toca “Eliminar”.
2. La página abre el modal y guarda la tarea seleccionada.
3. Confirmar: `State.Delete(id)`.
4. Se dispara `Changed` y la tabla/stats se refrescan.

---

## Validación (Data Annotations)

- Reglas: `Models/Tarea.cs`.
- Aplicación:
  - `TareaForm.razor` usa `DataAnnotationsValidator` y mensajes por campo.
- Resultado:
  - Se evitan submits inválidos y se muestran mensajes claros al usuario.

---

## Registro del State Service (DI)

En `Program.cs`:

- `builder.Services.AddScoped<TareasState>();`

Esto habilita inyección con `@inject TareasState State` en páginas/componentes.

---

## Persistencia (importante)

Los datos viven **solo en memoria** (lista en `TareasState`):

- Si reiniciás la app, se reinicia el estado.
- El servicio tiene un `Seed()` que crea tareas de ejemplo al iniciar.

---

## Checklist de requerimientos (mapeo rápido)

- Listado + filtro: `Components/Pages/Tareas.razor` + `Components/Tareas/TareasFiltro.razor`
- Alta: `Components/Pages/TareasNueva.razor` + `Components/Tareas/TareaForm.razor`
- Edición: `Components/Pages/TareasEditar.razor` + `Components/Tareas/TareaForm.razor`
- Eliminar con modal sin JS externo: `Components/Shared/ConfirmModal.razor`
- Toggle completada/pendiente: `Components/Tareas/TareasLista.razor` + `Services/TareasState.ToggleCompletada`
- Estadísticas: `Components/Tareas/TareasStats.razor` + `Services/TareasState.GetStats`
- Validación: `Models/Tarea.cs` + `DataAnnotationsValidator` en `TareaForm.razor`
- Estado reactivo: `Services/TareasState.Changed` + suscripciones en `Tareas.razor`/`TareasStats.razor`
- NavLink + rutas con parámetros: `Components/Layout/NavMenu.razor` + `/tareas/editar/{Id:int}`
- Responsive (Bootstrap): `Components/App.razor` + `table-responsive` y grid de Bootstrap

