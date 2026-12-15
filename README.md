# NUTRIGAS

Plataforma web institucional, gestión de biodigestión y administración de colaboradores para el biodigestor de la **Quinta Agronómica de la Universidad Nacional de Tucumán (UNT)**.

Basado en el **Documento de Organización Técnica v0.4** y organizado en conjunto con el tablero oficial de [Trello - NutriGas](https://trello.com/b/NcSbTPFj/nutrigas).

---

## Equipo de Desarrollo

- **Benjamin Pererira Herrera**
- **Arancibia Joel Roman**
- **Lautaro Añazgo**
- **Joel Esteban Nieva Ovejero**

---

## Alcance del Sistema

1. **Parte 1 — Portal web público**
   - Presentación institucional (*Quiénes somos* e *Idea innovadora*) y enlace directo a Instagram.
   - Carrusel de imágenes administrable.
   - Estadísticas semanales y mensuales de producción del biodigestor (carga manual).
   - Formulario de inscripción para nuevos colaboradores (DNI, nombre completo con apellido y carrera).
2. **Parte 2 — Plataforma administrativa y operativa (3 roles)**
   - `admin-informatico`: acceso total al sistema.
   - `admin-general`: calendario completo de turnos, alta/baja/edición de colaboradores, aprobación/habilitación de DNIs, marcado de días de paro (con cancelación automática y aviso de motivo), gestión del carrusel, edición de datos y exportación CSV/Excel.
   - `colaborador`: acceso exclusivo con DNI habilitado, reserva/baja de turnos (lunes a viernes, cupo de 2 a 3, máx. 1 turno/semana), carga *mobile-first* de planillas de campo (kilos de residuos, litros de biol, pH, temperatura, asistencia; sin fotos) y controlador de actividad/horas.
3. **Apartado de Simulador de biodigestión**
   - Interfaz visual en frontend lista para conectar las fórmulas oficiales cuando NUTRIGAS las entregue y valide.

---

## Stack Tecnológico

| Capa | Tecnología |
| :--- | :--- |
| Frontend | React + Vite + Tailwind CSS |
| Backend | ASP.NET Core Web API (C# · .NET 8) |
| ORM / BD | Entity Framework Core + Npgsql + PostgreSQL |
| Versionado | Git y GitHub |
| Gestión de tareas | [Trello (NutriGas)](https://trello.com/b/NcSbTPFj/nutrigas) |

---

## Estructura del Repositorio

```text
nutrigas/
├── frontend/                   # Cliente web (React + Vite + Tailwind CSS)
│   ├── src/
│   │   ├── assets/             # Logo y recursos visuales oficiales
│   │   ├── components/         # Componentes reutilizables UI
│   │   ├── context/            # Contexto de sesión y autenticación por rol
│   │   ├── pages/              # Vistas públicas y privadas por rol
│   │   └── services/           # Cliente HTTP hacia la API
│   └── .env.example
└── backend/                    # API REST (ASP.NET Core .NET 8)
    ├── Nutrigas.sln
    └── Nutrigas.Api/
        ├── Controllers/        # Auth, Colaboradores, Turnos, DiasBloqueados, Planillas, Carrusel, Estadisticas
        ├── Services/           # Lógica de negocio (cupos, paros, horas)
        ├── Interfaces/         # Contratos de servicios
        ├── DTOs/               # Objetos de entrada/salida
        ├── Models/             # Entidades EF Core (9 tablas iniciales)
        ├── Data/               # NutrigasDbContext.cs
        ├── Migrations/         # Migraciones de Entity Framework Core
        ├── Middleware/         # Manejo centralizado de errores
        ├── Program.cs
        ├── appsettings.json
        └── appsettings.Example.json
```

---

## Instalación y Configuración Local

### 1. Clonar el repositorio

```bash
git clone https://github.com/nutrigas-unt/nutrigas.git
cd nutrigas
git checkout develop
```

### 2. Frontend (React + Vite + Tailwind CSS)

```bash
cd frontend
cp .env.example .env
npm install
npm run dev
```

### 3. Base de datos PostgreSQL

Crear la base de datos local en PostgreSQL (por ejemplo con DBeaver o pgAdmin):

```sql
CREATE DATABASE nutrigas_db;
```

Copiar la configuración de ejemplo en `backend/Nutrigas.Api/`:

```bash
cp backend/Nutrigas.Api/appsettings.Example.json backend/Nutrigas.Api/appsettings.Development.json
```

Luego editar `appsettings.Development.json` con tus credenciales locales (este archivo está ignorado por Git y nunca debe subirse).

### 4. Backend (ASP.NET Core Web API)

```bash
cd backend
dotnet restore
dotnet build
dotnet run --project Nutrigas.Api
```

Para generar y aplicar migraciones cuando se definan las entidades en `NutrigasDbContext`:

```bash
cd backend/Nutrigas.Api
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

## Metodología GitHub y Trello

### Estrategia de ramas

- `main`: versión estable del proyecto (**prohibido subir cambios directos sin Pull Request revisado**).
- `develop`: rama de integración de funcionalidades en desarrollo.
- `feature/<nombre>`: desarrollo de una funcionalidad específica (ej. `feature/calendario-turnos`).
- `fix/<nombre>`: corrección de errores (ej. `fix/validacion-cupo-3`).

### Flujo de trabajo

1. Tomar una tarjeta en Trello (`Por hacer`) y moverla a `En proceso`.
2. Crear una rama desde `develop`: `git checkout -b feature/mi-tarea`.
3. Desarrollar, probar localmente y hacer commits siguiendo la convención:
   - `feat:` nueva funcionalidad
   - `fix:` corrección de error
   - `docs:` documentación
   - `refactor:` reorganización de código
   - `style:` ajustes visuales / Tailwind
4. Subir la rama (`git push -u origin feature/mi-tarea`) y abrir un **Pull Request** hacia `develop`.
5. Mover la tarjeta de Trello a `En revisión (Pull Request)` y adjuntar el enlace del PR.
6. Tras la revisión y aprobación de otro integrante, fusionar el PR y mover la tarjeta a `Hecho (Done)`.
