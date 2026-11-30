# CookieCraft 🍪 — App de Recetas

> **Ecosistema Full-Stack para gestionar recetas de cocina**, construido con .NET 10. Una misma API y un mismo modelo de datos alimentan una aplicación **.NET MAUI** y un **dashboard web en Blazor Server**, con persistencia en **SQL Server** mediante **Entity Framework Core**.

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![MAUI](https://img.shields.io/badge/.NET_MAUI-multiplataforma-512BD4)
![Blazor](https://img.shields.io/badge/Blazor-Server-512BD4?logo=blazor&logoColor=white)
![EF Core](https://img.shields.io/badge/EF_Core-10.0-512BD4)
![SQL Server](https://img.shields.io/badge/SQL_Server-Express-CC2927?logo=microsoftsqlserver&logoColor=white)

---

## 📖 Descripción

CookieCraft es un proyecto de portafolio y aprendizaje que demuestra cómo construir una solución completa alrededor de un dominio sencillo: **recetas de cocina**.

El repositorio contiene tres piezas que comparten el mismo contrato de datos:

- **`CookieCraft.Shared`**: DTO `Receta` reutilizado por ambos clientes.
- **`CookieCraft.BlazorDashboard`**: API mínima + dashboard web en Blazor Server.
- **`CookieCraft`**: aplicación .NET MAUI para Android, Windows, iOS y macOS.

La app MAUI y el dashboard consumen exactamente la misma API (`GET /api/recetas`), evitando duplicar modelos y lógica de negocio.

---

## ✨ Características

- Catálogo de recetas con **nombre, categoría, tiempo de preparación, dificultad y porciones**.
- API REST mínima construida con ASP.NET Core Minimal APIs.
- Persistencia real en **SQL Server** con **EF Core**, migraciones y *seeding* inicial.
- Dashboard web interactivo con:
  - **HeatMap de Syncfusion**: cantidad de recetas por categoría y dificultad.
  - **BarGauge de DevExpress**: página de demostración de la integración de componentes.
- App MAUI con arquitectura **MVVM** usando `CommunityToolkit.Mvvm`.
- Bindings compilados (`x:DataType`) tanto en MAUI como en Blazor.
- Inyección de dependencias en todos los proyectos.
- Configuración local y secretos fuera del control de versiones.

---

## 🏗️ Arquitectura

```mermaid
flowchart LR
    DB[(SQL Server<br/>CookieCraftDb)]
    API["API mínima<br/>GET /api/recetas<br/>(Blazor Server)"]
    WEB["Dashboard web<br/>Blazor + Syncfusion + DevExpress"]
    MAUI[".NET MAUI<br/>Android · Windows · iOS · macOS"]
    BROWSER["Navegador"]

    DB <-->|EF Core| API
    API --- WEB
    API <-->|HTTP /api/recetas| MAUI
    BROWSER <-->|Blazor / SignalR| WEB
```

Diagrama textual:

```text
                 ┌──────────────────────────────┐
                 │  SQL Server (CookieCraftDb)  │
                 └──────────────┬───────────────┘
                                │ EF Core
                 ┌──────────────▼───────────────┐
                 │  Blazor Server (.NET 10)     │
                 │  API + Dashboard web         │
                 └───────┬──────────────┬───────┘
                         │ HTTP         │ SignalR
                 ┌───────▼───────┐  ┌───▼────────┐
                 │  App .NET MAUI│  │ Navegador  │
                 └───────────────┘  └────────────┘
```

### Flujo de datos

1. EF Core lee y escribe las recetas en SQL Server.
2. La API expone `GET /api/recetas`.
3. La app MAUI descarga las recetas con `HttpClient` y las muestra en un `CollectionView`.
4. El dashboard renderiza el HeatMap a partir de la misma respuesta JSON.

---

## 🧰 Tecnologías usadas

| Capa | Tecnología |
|---|---|
| Runtime | .NET 10 / C# 14 |
| App cliente | .NET MAUI (Android, Windows, iOS, macOS) |
| Patrón cliente | MVVM + `CommunityToolkit.Mvvm` |
| Dashboard | Blazor Server (Interactive Server) |
| API | ASP.NET Core Minimal APIs |
| Persistencia | Entity Framework Core 10 |
| Base de datos | SQL Server Express |
| Visualización | Syncfusion Blazor HeatMap |
| Visualización | DevExpress Blazor BarGauge |
| Herramientas | `dotnet-ef`, Visual Studio / VS Code |

---

## 📂 Estructura del repositorio

```text
CookieCraft/
├── CookieCraft.Shared/                 # Contrato compartido
│   └── Models/
│       └── Receta.cs
├── CookieCraft.BlazorDashboard/        # API + dashboard web
│   ├── Components/
│   │   ├── Layout/
│   │   └── Pages/
│   │       ├── DashboardRecetas.razor  # HeatMap de recetas
│   │       └── DashboardPrueba.razor   # BarGauge de DevExpress
│   ├── Data/
│   │   ├── CookieCraftDbContext.cs
│   │   └── CookieCraftDbContextFactory.cs
│   ├── Migrations/
│   ├── appsettings.Example.json        # Plantilla versionada
│   └── Program.cs
├── Services/
│   └── RecetasService.cs               # Cliente HTTP de la API
├── ViewModels/
│   └── RecetasViewModel.cs
├── Views/
│   └── RecetasPage.xaml
├── CookieCraft.csproj                  # Proyecto MAUI
├── CookieCraft.sln
└── README.md
```

---

## 🗃️ Modelo de datos

La entidad compartida `Receta` contiene:

| Propiedad | Tipo | Descripción |
|---|---|---|
| `Id` | `int` | Clave primaria autoincremental |
| `Nombre` | `string` | Nombre de la receta |
| `Categoria` | `string` | Postres, Pastas, Ensaladas, etc. |
| `TiempoPreparacion` | `int` | Minutos |
| `Dificultad` | `string` | Fácil, Media o Difícil |
| `Porciones` | `int` | Número de porciones |

Recetas de ejemplo incluidas en el *seeding*:

| Receta | Categoría | Tiempo | Dificultad | Porciones |
|---|---|---|---|---|
| Galletas de chocolate | Postres | 45 min | Fácil | 12 |
| Pasta carbonara | Pastas | 25 min | Media | 4 |
| Pancakes esponjosos | Postres | 20 min | Fácil | 6 |
| Ensalada fresca | Ensaladas | 15 min | Fácil | 2 |

---

## ✅ Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- **SQL Server Express** (o una instancia compatible)
- Herramientas de .NET MAUI:
  - Windows: Visual Studio 2022+ con la carga de trabajo **.NET MAUI**.
  - Android: SDK de Android + emulador o dispositivo.
- `dotnet-ef` (solo si vas a gestionar migraciones manualmente):

```powershell
dotnet tool install --global dotnet-ef --version 10.0.15
```

---

## ⚙️ Configuración

### 1. Clonar el repositorio

```powershell
git clone https://github.com/TU_USUARIO/CookieCraft.git
cd CookieCraft
```

### 2. Crear la configuración local

El archivo real `appsettings.json` **no se versiona** porque puede contener claves de licencia y cadenas de conexión. Copia la plantilla:

```powershell
Copy-Item CookieCraft.BlazorDashboard/appsettings.Example.json CookieCraft.BlazorDashboard/appsettings.json
```

Edita `CookieCraft.BlazorDashboard/appsettings.json` y ajusta la cadena de conexión:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost\\SQLEXPRESS01;Database=CookieCraftDb;Integrated Security=True;TrustServerCertificate=True;"
}
```

Si usas autenticación de SQL Server, cambia la cadena por:

```json
"DefaultConnection": "Server=localhost\\SQLEXPRESS01;Database=CookieCraftDb;User Id=sa;Password=TU_PASSWORD;TrustServerCertificate=True;"
```

> La cuenta debe tener permiso para crear la base de datos o la base `CookieCraftDb` debe existir previamente.

### 3. Licencias de componentes (opcional)

Las claves de **Syncfusion** y **DevExpress** son opcionales para desarrollo: sin ellas, los componentes funcionan en modo evaluación y pueden mostrar avisos.

- `Syncfusion:LicenseKey`
- `DevExpress:LicenseKey`

No subas claves reales al repositorio.

---

## 🚀 Ejecución

### Dashboard + API

```powershell
dotnet run --project CookieCraft.BlazorDashboard
```

Disponible en:

- Dashboard: `http://localhost:5149`
- HeatMap de recetas: `http://localhost:5149/dashboard-recetas`
- BarGauge de DevExpress: `http://localhost:5149/dashboard-prueba`
- API: `http://localhost:5149/api/recetas`

En entorno **Development** la aplicación ejecuta `Database.Migrate()` al arrancar y siembra las recetas si la tabla está vacía. No necesitas crear la base manualmente en el primer arranque.

Si prefieres aplicar las migraciones de forma explícita:

```powershell
dotnet ef database update --project CookieCraft.BlazorDashboard --startup-project CookieCraft.BlazorDashboard
```

### App MAUI en Windows

```powershell
dotnet build CookieCraft.csproj -t:Run -f net10.0-windows10.0.19041.0
```

### App MAUI en Android

```powershell
dotnet build CookieCraft.csproj -t:Run -f net10.0-android36.1
```

> En el emulador de Android, la IP del equipo anfitrión es `10.0.2.2`. Ajusta `ApiBaseUrl` en `Services/RecetasService.cs`:
>
> - Windows / mismo equipo: `http://localhost:5149`
> - Emulador Android: `http://10.0.2.2:5149`
> - Dispositivo físico en LAN: `http://IP_DEL_PC:5149`

### Levantar Dashboard y MAUI a la vez

```powershell
Start-Process dotnet -ArgumentList 'run --project CookieCraft.BlazorDashboard'
Start-Sleep -Seconds 8
dotnet build CookieCraft.csproj -t:Run -f net10.0-windows10.0.19041.0
```

---

## 🔌 Endpoints y rutas

| Método | Ruta | Descripción |
|---|---|---|
| `GET` | `/api/recetas` | Devuelve todas las recetas en JSON |
| `GET` | `/dashboard-recetas` | HeatMap de recetas por categoría y dificultad |
| `GET` | `/dashboard-prueba` | Demo del BarGauge de DevExpress |

Ejemplo de respuesta:

```json
[
  {
    "id": 1,
    "nombre": "Galletas de chocolate",
    "categoria": "Postres",
    "tiempoPreparacion": 45,
    "dificultad": "Fácil",
    "porciones": 12
  }
]
```

---

## 🔐 Seguridad y archivos ignorados

El repositorio está preparado para no publicar información local:

- `appsettings.json` y `appsettings.*.json` están en `.gitignore`.
- `appsettings.Example.json` sí se versiona, con marcadores de posición.
- Se ignoran `.env`, bases de datos locales, `bin/`, `obj/`, configuraciones de IDE y carpetas de herramientas de IA.
- La conexión de ejemplo usa **autenticación de Windows**, por lo que no contiene contraseñas.

---

## 📝 Notas

- Proyecto con fines educativos y de portafolio.
- Las licencias de Syncfusion y DevExpress no se distribuyen con el repositorio.
- El dashboard y la API comparten el mismo proceso de Blazor Server.
- El modelo `Receta` vive en `CookieCraft.Shared` y se reutiliza en ambos clientes.
