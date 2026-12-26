# 🧠 QuizApp

Aplicación web tipo Kahoot para crear, jugar, calificar y competir con quizzes. Construida con **Blazor Web App (Interactive Server)**, **ASP.NET Core Web API**, **Entity Framework Core** y **ASP.NET Core Identity**.

---

## ✨ Características

- 🔐 **Autenticación**: registro, inicio de sesión, cierre de sesión y edición de perfil (nombre, email, contraseña) con cookies de Identity.
- 📝 **CRUD de quizzes**: crear, ver, editar (título, descripción, categoría, preguntas y opciones) y eliminar.
- 🎮 **Modo juego tipo Kahoot**: una pregunta a la vez, orden aleatorio de preguntas y opciones, feedback visual inmediato, puntaje acumulado y opción de reintentar.
- ⭐ **Calificaciones**: sistema de estrellas 1–5 con promedio y contador de votos.
- ❤️ **Favoritos**: añadir/quitar quizzes favoritos y verlos en una sección dedicada.
- 🏆 **Rankings**: top quizzes por calificación y top jugadores por puntaje total.
- 👤 **Perfil**: datos de la cuenta, edición, "Mis quizzes" y "Mis favoritos".
- 🔍 **Búsqueda**: por título/descripción con paginación.
- ✅ **Tests unitarios**: 16 tests con xUnit + EF Core InMemory.

---

## 🏗️ Arquitectura

El proyecto sigue una **arquitectura en capas** con separación de responsabilidades:

```text
QuizzApp/
├── src/
│   ├── QuizApp.Domain/          # Entidades y reglas de negocio (sin dependencias externas)
│   ├── QuizApp.Infrastructure/  # DbContexts, configuraciones EF Core y servicios de negocio
│   ├── QuizApp.Api/             # API REST (controladores, Swagger, CORS)
│   └── QuizApp.Web/             # Blazor Web App (Interactive Server) + endpoints internos de auth
└── tests/
    └── QuizApp.Tests/           # Tests unitarios (xUnit + EF Core InMemory)