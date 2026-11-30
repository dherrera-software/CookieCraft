# Instrucciones del Proyecto: CookieCraft

## 🎯 Contexto del Proyecto
CookieCraft es una aplicación móvil de recetas de cocina construida con **.NET MAUI** (C# y XAML). El objetivo principal de este proyecto es aprender el ecosistema .NET, aplicando buenas prácticas de arquitectura y desarrollo multiplataforma.

## 🏗️ Stack Tecnológico
- **Framework:** .NET MAUI (.NET 10)
- **Lenguaje:** C# 14
- **UI:** XAML
- **Patrón de Arquitectura:** MVVM (Model-View-ViewModel)
- **Librería MVVM:** `CommunityToolkit.Mvvm` (Usar generadores de código como `[ObservableProperty]` y `[RelayCommand]` para evitar código repetitivo).

## 📂 Estructura de Carpetas
El proyecto sigue una estructura estricta para mantener el código limpio:
- `/Models`: Clases de datos (ej. `Recipe`, `Ingredient`).
- `/Views`: Vistas en XAML (ej. `RecipeListPage.xaml`).
- `/ViewModels`: Lógica de presentación y propiedades enlazadas (ej. `RecipeListViewModel.cs`).
- `/Services`: Lógica de acceso a datos, APIs y utilidades (ej. `RecipeService.cs`).
- `/Resources`: Estilos, fuentes, imágenes y colores globales.

## ⚙️ Reglas de Código y Arquitectura
1. **Inyección de Dependencias:** Cada vez que se cree un nuevo `View`, `ViewModel` o `Service`, **SIEMPRE** debe registrarse en `MauiProgram.cs`.
2. **Navegación:** Usar `Shell` para la navegación entre páginas. Las rutas deben registrarse en `AppShell.xaml.cs`.
3. **Data Binding:** Usar bindings compilados (`x:DataType`) en las vistas XAML para mejorar el rendimiento y evitar errores en tiempo de ejecución.
4. **Código Asíncrono:** Todas las llamadas a servicios o bases de datos deben ser asíncronas (`async/await`).
5. **No lógica en el Code-Behind:** El archivo `.xaml.cs` solo debe contener el `InitializeComponent()`. Toda la lógica va en el `ViewModel`.

## 🚨 REGLAS CRÍTICAS DE ARQUITECTURA (NO IGNORAR)
1. **LÍMITE DE LÍNEAS:** QUEDA ESTRICTAMENTE PROHIBIDO crear archivos de más de 500 líneas de código. Si un archivo (clase, servicio o vista XAML) empieza a acercarse a las 400 líneas, DETENTE, crea un archivo nuevo y divide la lógica (usando `partial class` o extrayendo lógica a otras clases). Esta regla tiene prioridad sobre cualquier otra instrucción.
2. **Inyección de Dependencias:** Cada vez que se cree un nuevo `View`, `ViewModel` o `Service`, SIEMPRE debe registrarse en `MauiProgram.cs`.
3. **No lógica en el Code-Behind:** El archivo `.xaml.cs` solo debe contener el `InitializeComponent()`. Toda la lógica va en el `ViewModel`.
4. **Data Binding:** Usar bindings compilados (`x:DataType`) en las vistas XAML.

## 🛠️ Comandos Útiles
- Compilar para Windows: `dotnet build -f net9.0-windows10.0.19041.0`
- Compilar para Android: `dotnet build -f net9.0-android`
- Agregar un paquete NuGet: `dotnet add package <NombreDelPaquete>`

## 🤖 Instrucciones para el Agente de IA
- Cuando te pida crear una nueva pantalla, **crea la Vista (XAML), el ViewModel y registra ambos en `MauiProgram.cs` y `AppShell.xaml`**.
- No inventes APIs externas. Si necesitamos consumir una API, pregunta primero cuál es el endpoint.
- Mantén el código comentado en español, explicando la lógica compleja (esto es para aprendizaje).
- Prioriza la simplicidad. Si hay una forma nativa de hacerlo en MAUI, úsala antes de agregar librerías de terceros.
