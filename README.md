# RutasPractica - ASP.NET Razor Pages
## Capítulos 3 y 4 — .NET Aplicaciones Web Vol.1

---

## REQUISITOS
- .NET 8 SDK  →  https://dotnet.microsoft.com/download
- Visual Studio 2022 (Community gratuito)  o  VS Code con extensión C#

---

## CÓMO EJECUTAR

### Opción A — Visual Studio
1. Abre Visual Studio → "Abrir proyecto o solución" → selecciona la carpeta
2. Espera que restaure los paquetes NuGet automáticamente
3. Abre la Consola del Administrador de Paquetes:
      Herramientas → Administrador de paquetes NuGet
      → Consola del Administrador de Paquetes
4. Ejecuta los dos comandos de migración:
      PM> Add-Migration InitialCreate
      PM> Update-Database
5. Presiona ▶ IIS Express para lanzar la aplicación

### Opción B — Terminal / Línea de comandos
    cd RutasPractica
    dotnet restore
    dotnet tool install --global dotnet-ef   (solo la primera vez)
    dotnet ef migrations add InitialCreate
    dotnet ef database update
    dotnet run

Luego abre en el navegador: https://localhost:5001

---

## RUTAS DISPONIBLES

| URL                                    | Descripción                            | Capítulo |
|----------------------------------------|----------------------------------------|----------|
| /                                      | Página principal (Bienvenida)          | Cap. 3   |
| /Oficinas                              | Oficinas (sin parámetro → muestra #1)  | Cap. 3   |
| /Oficinas?id=3                         | Oficina número 3                       | Cap. 3   |
| /Empleados                             | Lista de empleados                     | Cap. 3   |
| /Empleados/Contabilidad                | Sub-ruta sector Contabilidad           | Cap. 3   |
| /Empleados/AgregarEmpleados            | Formulario manual (sin base de datos)  | Cap. 4   |
| /Empleados/CrearEmpleados              | Formulario con Entity Framework + BD  | Cap. 4   |

---

## ESTRUCTURA DEL PROYECTO

    RutasPractica/
    ├── Models/
    │   └── Empleado.cs              ← Modelo de datos (Cap. 4)
    ├── Data/
    │   └── RutasPracticaContext.cs  ← Contexto Entity Framework (Cap. 4)
    ├── Pages/
    │   ├── _ViewStart.cshtml        ← Configura _Layout para todas las páginas
    │   ├── _ViewImports.cshtml      ← Importaciones globales
    │   ├── Index.cshtml / .cs       ← Página principal (Cap. 3)
    │   ├── Oficinas.cshtml / .cs    ← Ruta con parámetro ?id= (Cap. 3)
    │   ├── Shared/
    │   │   └── _Layout.cshtml       ← Plantilla base + sidebar (Cap. 3)
    │   └── Empleados/
    │       ├── Index.cshtml / .cs         ← Lista empleados + recibe Nombre (Cap. 3/4)
    │       ├── Contabilidad.cshtml / .cs  ← Sub-ruta /Empleados/Contabilidad (Cap. 3)
    │       ├── AgregarEmpleados.cshtml/.cs← Form. manual POST (Cap. 4)
    │       └── CrearEmpleados.cshtml/.cs  ← Form. scaffolding + EF + BD (Cap. 4)
    ├── Program.cs                   ← Configuración de la app
    ├── appsettings.json             ← Cadena de conexión SQLite
    └── RutasPractica.csproj         ← Dependencias NuGet

---

## CONCEPTOS CLAVE POR CAPÍTULO

### Capítulo 3 — Razor Pages
- Rutas automáticas según nombre del archivo .cshtml
- Parámetros por URL:  [BindProperty(SupportsGet = true)]
- Sub-rutas mediante carpetas (Pages/Empleados/)
- Directivas Razor: @if, @foreach, @while, @switch, @{ }
- Plantilla base _Layout.cshtml + @RenderBody()
- Layout = null  para páginas sin plantilla

### Capítulo 4 — Modelos
- Patrón MVVM: Modelo, Vista, ViewModel (PageModel)
- Clase modelo Empleado con propiedades y campo ID
- Formularios HTML con método POST + [BindProperty]
- OnPost() con IActionResult + RedirectToPage()
- Scaffolding con Entity Framework: páginas CRUD automáticas
- Migraciones: Add-Migration + Update-Database
- Guardar en base de datos: _context.Add() + SaveChangesAsync()
