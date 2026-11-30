# Refactorización de HotelApp: inversión de dependencias

## 1. Diagnóstico del estado inicial

El proyecto está dividido en `HotelApp.Web`, `HotelApp.API`, `HotelApp.BL` y `HotelApp.DAL`. Antes del cambio, `HotelApp.BL.csproj` referenciaba directamente a `HotelApp.DAL.csproj`. Además, los servicios de negocio importaban los modelos y las interfaces de repositorio desde DAL.

Ejemplos comprobables en el repositorio original:

- `HotelApp.BL/HotelApp.BL.csproj` contenía una referencia a `../HotelApp.DAL/HotelApp.DAL.csproj`.
- `HotelApp.BL/Services/BloqueService.cs` importaba `HotelApp.DAL.Models` y `HotelApp.DAL.Repositories`.
- `HotelApp.BL/Services/HotelService.cs`, `PisoService.cs`, `HabitacionService.cs` y `TipoHabitacionService.cs` repetían esa dependencia.
- Las interfaces `IHotelRepository`, `IBloqueRepository`, `IPisoRepository`, `IHabitacionRepository` e `ITipoHabitacionRepository` estaban declaradas dentro de DAL.

Esto hacía que la capa de negocio conociera detalles de la capa de datos. Si se reemplazaba Entity Framework o la forma de guardar los datos, el contrato que consumía BL estaba localizado en el proyecto de infraestructura y podía obligar a modificar referencias y tipos en BL.

### Dependencias antes

```mermaid
flowchart LR
    WEB[HotelApp.Web] --> BL[HotelApp.BL]
    API[HotelApp.API] --> BL
    WEB --> DAL[HotelApp.DAL]
    API --> DAL
    BL --> DAL
    DAL --> DB[(SQL Server)]
```

## 2. Alternativas consideradas

1. **Mantener las interfaces en DAL:** conserva el acoplamiento actual; descartada.
2. **Crear una capa de contratos/abstracciones dentro de BL y mantener la implementación en DAL:** la lógica de negocio define lo que necesita y la infraestructura implementa esos contratos; elegida.
3. **Introducir un proyecto Domain y otro Application independientes:** es una separación más amplia, pero aumenta el número de proyectos y cambios necesarios para este repositorio académico.

## 3. Cambios realizados

- Se trasladaron las entidades `Hotel`, `Bloque`, `Piso`, `Habitacion`, `TipoHabitacion`, `AuditEntity` y `EstadoHabitacion` al espacio de nombres `HotelApp.BL.Domain` (con subespacios `Base` y `Enums`).
- Se trasladaron `IBaseRepository` y las cinco interfaces específicas a `HotelApp.BL.Abstractions.Persistence`.
- Los servicios BL ahora dependen de `HotelApp.BL.Abstractions.Persistence` y `HotelApp.BL.Domain`, no de DAL.
- DAL conserva `HotelDbContext`, las implementaciones concretas de repositorios y el registro de infraestructura. DAL referencia BL para implementar los contratos.
- Se actualizaron las referencias del proyecto Web/API a `EstadoHabitacion` y los metadatos de las migraciones para el nuevo espacio de nombres CLR.
- No se modificaron las propiedades de las entidades, las relaciones configuradas en `HotelDbContext`, los nombres de las tablas definidos por los DbSet ni los filtros/índices existentes. El objetivo es conservar el esquema físico actual.

### Dependencias después

```mermaid
flowchart LR
    WEB[HotelApp.Web] --> BL[HotelApp.BL<br/>Domain + Ports + Services]
    API[HotelApp.API] --> BL
    WEB --> DAL[HotelApp.DAL<br/>EF Core + Repositories]
    API --> DAL
    DAL --> BL
    DAL --> DB[(SQL Server)]
```

La flecha `DAL --> BL` representa implementación de contratos y uso de entidades del dominio. La capa BL ya no conoce ni referencia DAL.

## 4. Verificación y límites

La inversión de dependencias se puede comprobar inspeccionando `HotelApp.BL.csproj` y buscando referencias `HotelApp.DAL` dentro de `HotelApp.BL`: no deben existir. Las interfaces de repositorio ahora están en BL, por lo que pueden sustituirse por mocks o implementaciones falsas.

Se añadió el proyecto `HotelApp.Tests`, con pruebas unitarias de `HotelService.SaveAsync`:

- **Caso exitoso:** permite registrar un hotel cuando el nombre no existe; verifica que el nombre y la dirección se limpian con `Trim()` y que se invoca `AddAsync`.
- **Caso rechazado:** rechaza un nombre duplicado y verifica que no se llama a `AddAsync`.
- **Caso rechazado:** rechaza un nombre vacío y verifica que ni siquiera consulta la existencia en el repositorio.

Estas pruebas usan Moq sobre `IHotelRepository`, `IPisoRepository` e `IBloqueRepository`; no crean `HotelDbContext`, no abren conexiones y no requieren SQL Server. Esto demuestra que BL consume contratos y no la implementación concreta de DAL.

### Comandos para ejecutar en un equipo con .NET 8

Desde la carpeta que contiene `HotelApp.slnx`:

```bash
dotnet restore HotelApp.slnx
dotnet build HotelApp.slnx --no-restore
dotnet test HotelApp.slnx --no-build --verbosity normal
```

Guardar capturas o la salida completa de `build` y `test` como evidencias. La prueba automatizada cubre la creación de hoteles, no una reserva.

**Importante sobre el enunciado:** este repositorio no contiene clases de reservas ni un flujo de reservas. Sus módulos existentes gestionan hoteles, bloques, pisos, habitaciones y tipos de habitación. Por tanto, no es correcto inventar una prueba de reserva exitosa/rechazada para este código. La evidencia funcional equivalente disponible es el registro de hotel exitoso y el rechazo por nombre duplicado. Conviene consultar al docente sobre la discrepancia entre el enunciado de reservas y el contenido de `HotelApp`.

**Estado de ejecución en este entorno:** no fue posible ejecutar `dotnet build` ni `dotnet test` porque el SDK de .NET no está instalado. Las pruebas quedaron incorporadas al repositorio, pero todavía deben ejecutarse localmente y sus resultados reales adjuntarse a la entrega. No presentar la compilación ni las pruebas como exitosas hasta obtener esa salida.
