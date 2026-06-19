# BiblioSolucion — Biblioteca La Analfabeta

## Proyectos
| Proyecto        | Tipo                    | Puerto       |
|----------------|-------------------------|--------------|
| BiblioConector | Librería de clases (Modelo) | —        |
| BiblioBack     | ASP.NET Core Web API    | https://localhost:7100 |
| BiblioFront    | Blazor WebAssembly      | https://localhost:7200 |

## Tablas usadas (ya existen en BibliotecaAnalfabeta)
- **libros** ↔ **prestamos** (relación FK: libros.codigo → prestamos.codigo_libro)
- **lectores** ↔ **prestamos** (relación FK: lectores.identificacion → prestamos.identificacion_lector)

## Pasos para ejecutar

### 1. Abrir solución
Abrir `BiblioSolucion.slnx` en Visual Studio 2022.

### 2. Verificar cadena de conexión — `BiblioBack/appsettings.json`
```json
"LocalConnection": "Server=localhost\\SQLEXPRESS;Database=BibliotecaAnalfabeta;..."
```
> La BD ya existe en SSMS con datos. **NO ejecutar** `update-database` (no hay nuevas migraciones).
> Si tu instancia SQL tiene otro nombre (ej. `DESKTOP-U93G6JQ\Home`) cámbiala aquí.

### 3. Verificar el nombre del servidor SQL
El error 500 que salió decía: `Login failed for user 'DESKTOP-U93G6JQ\Home'`  
Eso significa que la cadena de conexión debería ser:
```
Server=DESKTOP-U93G6JQ\Home;Database=BibliotecaAnalfabeta;Trusted_Connection=True;TrustServerCertificate=True
```
Ajusta `Server=` con el nombre exacto de tu instancia SSMS.

### 4. Ajustar puerto del API en el Front — `BiblioFront/Program.cs`
```csharp
var urlApi = "https://localhost:7100"; // ← ajusta si tu BiblioBack corre en otro puerto
```
Ejecuta primero el BiblioBack, mira en qué puerto aparece la ventana del navegador, y coloca ese puerto aquí.

### 5. Ejecutar ambos proyectos simultáneamente
Clic derecho en la Solución → **Establecer proyectos de inicio** → **Varios proyectos** → ambos en **Iniciar**.

### 6. Verificar
- Swagger API: `https://localhost:7100/swagger`
- Front Libros: `https://localhost:7200/libros`
- Front Préstamos: `https://localhost:7200/prestamos`
- Front Consulta: `https://localhost:7200/consulta`

## NuGet requeridos en BiblioBack
- Microsoft.EntityFrameworkCore 8.0.0
- Microsoft.EntityFrameworkCore.SqlServer 8.0.0
- Microsoft.EntityFrameworkCore.Tools 8.0.0
- Microsoft.VisualStudio.Web.CodeGeneration.Design 8.0.0
- Swashbuckle.AspNetCore 6.5.0

## NuGet requeridos en BiblioConector
*(ninguno — solo librería de clases)*

## NuGet requeridos en BiblioFront
- Microsoft.AspNetCore.Components.WebAssembly 8.0.0
- Microsoft.AspNetCore.Components.WebAssembly.DevServer 8.0.0
