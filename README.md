# Rattibly

> A bilingual (English / Arabic) academic workspace and study progress tracker built with **ASP.NET Core MVC**, **Entity Framework Core**, and **SQL Server**.

Rattibly helps university students manage their semester in one clean, stationery-inspired workspace—combining color-coded course binders, a task ledger, assignment deadlines, focus session tracking, and a weekly study planner with a drag-and-drop Kanban board.

---

## Features

- **Academic Dashboard**
  - Live telemetry bar: enrolled course load & credit hours, pending/urgent tasks, weekly study goal progress, and active study streak.
  - Priority deadlines list with instant AJAX completion toggles.
  - Active courses grid synced directly with SQL Server.
  - Built-in placeholders ready for future **Today's Schedule** and **Project Milestone** integrations.

- **Course Binders**
  - Create and manage enrolled courses with course codes, credit hours, and instructor/room details.
  - Modal composer with a **live binder spine preview**, preset color swatches, and a full-spectrum **custom hex color picker** (`<input type="color">`).
  - Dynamic course tags propagate automatically to To-Do, Assignments, and Study Plan modals.

- **To-Do Task Ledger**
  - Spacious modal composer with course binder pills, priority toggle (`Normal` / `Urgent`), and optional due dates.
  - Live search, filter tabs (`All Tasks`, `Active`, `Urgent`, `Completed`), and one-click **Clear Completed**.

- **Assignments Docket**
  - Track deliverables across **Assignment**, **Lab**, **Quiz**, and **Project** categories.
  - Grade weight badges (`%`), submission deadlines, 48-hour urgency highlights, and optional portal/submission notes.

- **Study Plan & Kanban Board**
  - **Week / Board View Toggle** with `localStorage` persistence remembering your last selected view.
  - **Weekly Grid** (`Sunday`–`Saturday`) with per-day quick-add buttons, time ranges, and total planned hours calculation.
  - **3-Column Drag-and-Drop Kanban Board** (`To Study` → `In Progress` → `Done`) with SQL Server status persistence.

- **Bilingual (EN / AR) & Responsive**
  - Full English and Arabic localization via `IStringLocalizer<SharedResource>` and `CookieRequestCultureProvider`.
  - RTL/LTR layout support across desktop and mobile viewports.
  - Progressive Web App (PWA) ready design with dark/light styling tokens.

- **Security & Data Isolation**
  - Authentication powered by **ASP.NET Core Identity** (`AppUser`).
  - Every query and mutation is scoped to the authenticated user (`[Authorize]`).
  - CSRF protection on all AJAX endpoints via `[ValidateAntiForgeryToken]` and the `RequestVerificationToken` header.

---

## Tech Stack

| Layer | Technology |
| :--- | :--- |
| **Backend** | ASP.NET Core MVC (.NET 10), C# |
| **ORM & Database** | Entity Framework Core, SQL Server / LocalDB |
| **Authentication** | ASP.NET Core Identity |
| **Localization** | `.resx` Resource Files (`SharedResource.resx`, `SharedResource.ar.resx`) |
| **Frontend** | Razor Views, HTML5, CSS3, Vanilla JavaScript |
| **Icons** | Font Awesome |

---

## Getting Started

### Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (8.0 or later)
- SQL Server or SQL Server Express LocalDB
- Visual Studio 2022 (recommended) or VS Code

### Setup & Run

1. **Clone the repository**
   ```bash
   git clone [https://github.com/Mzn75/Rattibly.git](https://github.com/Mzn75/Rattibly.git)
   cd Rattibly
   ```

2. **Configure the database connection**
   Update `ConnectionStrings:DefaultConnection` in `appsettings.json` to match your SQL Server / LocalDB instance.

3. **Apply Entity Framework Core migrations**
   In **Package Manager Console** (Visual Studio):
   ```powershell
   Update-Database
   ```
   Or using the **.NET CLI**:
   ```bash
   dotnet ef database update
   ```

4. **Run the application**
   ```bash
   dotnet run
   ```
   Open the local URL printed in the terminal (e.g., `https://localhost:<port>`).

---

## Roadmap

- [ ] **Projects Module** — Team milestones, deliverables, and pinned dashboard snapshots.
- [ ] **Dashboard Schedule Sync** — Pull today's `StudyBlock` items directly into the dashboard timeline.
- [ ] **AI Study Assistant** — Integrate an LLM via `Microsoft.Extensions.AI` to query deadlines, suggest study plans, and create tasks from natural language.

---

## Author

**Mazen Thobian** 
[GitHub (@Mzn75)](https://github.com/Mzn75)
[Portfolio](https://mazen-thobian.tech)