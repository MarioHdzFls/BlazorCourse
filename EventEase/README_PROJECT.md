# EventEase - Sistema de Gestión de Eventos

EventEase es una aplicación moderna desarrollada en **Blazor WebAssembly** (.NET 8) diseñada para la visualización, registro y gestión de eventos corporativos y sociales. Esta aplicación fue construida y optimizada utilizando **Microsoft Copilot** como asistente de desarrollo.

## 🚀 Características Principales

### 1. Visualización de Eventos (Actividad 1)
- **Tarjeta de Eventos Estilizada**: Componentes reutilizables con un diseño moderno, gradientes y efectos de hover.
- **Detalles Dinámicos**: Vista detallada de cada evento con información sobre fecha, lugar, descripción y capacidad.
- **Enrutamiento Fluido**: Navegación SPA (Single Page Application) entre la lista de eventos y los detalles.

### 2. Optimización y Rendimiento (Actividad 2)
- **Virtualización de Listas**: Uso del componente `<Virtualize>` para manejar miles de registros sin degradar el rendimiento del navegador.
- **Diseño Adaptativo con Flexbox**: Layout optimizado para funcionar correctamente con la virtualización y ser responsivo.
- **Validación Defensiva**: Manejo de datos corruptos o nulos en las tarjetas para evitar errores de enlace (Data Binding).
- **Manejo de Rutas 404**: Página de error personalizada para rutas no válidas.

### 3. Funcionalidades Avanzadas (Actividad 3)
- **Formulario de Registro Validado**: Implementación de `EditForm` con `DataAnnotations` para asegurar que el nombre, correo y teléfono cumplan con el formato correcto.
- **Gestión de Sesión de Usuario**: Servicio de sesión que mantiene el estado del usuario logueado durante la navegación.
- **Rastreador de Asistencia**: Registro en tiempo real de los asistentes a cada evento.
- **Persistencia de Datos en Formularios**: Autocompletado inteligente basado en la sesión activa del usuario.

## 🛠️ Tecnologías Utilizadas

- **Framework**: Blazor WebAssembly (.NET 8)
- **Lenguaje**: C# / HTML / CSS (Vanilla)
- **Validación**: DataAnnotations
- **Gestión de Estado**: Servicios Scoped y Eventos de Acción
- **Herramientas**: Microsoft Copilot / dotnet CLI

## 📋 Requisitos Previos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022 o Visual Studio Code

## 🏃 Cómo Ejecutar la Aplicación

1.  Clona el repositorio o abre la carpeta del proyecto.
2.  Navega a la carpeta del proyecto en la terminal:
    ```powershell
    cd EventEase
    ```
3.  Ejecuta la aplicación:
    ```powershell
    dotnet watch run
    ```
    *Nota: Si el puerto 5000 está ocupado, la aplicación intentará usar otro o puedes especificar uno con `--urls="http://localhost:5005"`.*

4.  Abre tu navegador en `http://localhost:5000` (o el puerto indicado).

## 🧪 Pruebas de Rendimiento

Para probar la virtualización con un conjunto de datos grande, puedes añadir el parámetro `count` a la URL:
`http://localhost:5000/events?count=5000`

Esto generará 5,000 eventos sintéticos y mostrará un panel de benchmark con los tiempos de renderizado.

## 📄 Licencia

Este proyecto fue desarrollado como parte de un curso de formación en Blazor y Microsoft Copilot.
