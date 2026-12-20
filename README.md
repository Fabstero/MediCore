<p align="center">
  <img src="MediCore/Content/images/LogoMediCore.png" alt="MediCore Logo" width="220" />
</p>

# MediCore — Medical Clinic Management System

**MediCore** is a web application built with **ASP.NET MVC 5 (.NET Framework 4.8.1)**, **SQL Server**, and **Entity Framework 6** for end-to-end medical clinic operations: management of patients, doctors, medical specialties, full-day work schedules, appointments (including consultations and follow-up scheduling), medical records, clinical history, clinical file attachments, automated email notifications, and audit logging.

> **Repository Note (Fork):** This repository is a fork of [`AdryHD/MediCore`](https://github.com/AdryHD/MediCore) maintained by **[@Fabstero](https://github.com/Fabstero)** to document contributions from the collaborative project and incorporate post-delivery security, workflow, and maintainability improvements.

---

## My Contributions ([@Fabstero](https://github.com/Fabstero))

During team development, several architectural setup, integration, and pair-programming tasks were consolidated across shared branches and merges, so the individual commit log alone does not capture the full scope of my work. Below are the areas and responsibilities I owned in **MediCore**:

### 1. MVC Architecture & Project Structure
- Defined and organized the core **Model–View–Controller (MVC)** layout in ASP.NET MVC 5.
- Structured separation of concerns across `Controllers`, `Models` (ViewModels and action filters), `Views`, `EF` (Entity Framework 6 Database-First data layer), `Servicios`, and `App_Start` (`RouteConfig`, `BundleConfig`, `FilterConfig`).
- Stabilized the Entity Framework model (`Model1.edmx` / `MediCoreEntities`) and standardized exception handling (`try/catch`) across application controllers.

### 2. SQL Server Stored Procedures
- Developed and integrated **stored procedures** in [`MediCore.sql`](MediCore.sql) to encapsulate core business operations and audit logging:
  - `sp_RegistrarUsuario` — registers new user accounts with their assigned role.
  - `spRegistrarBitacora` — centralized audit logging (`INFO`, `WARN`, `ERROR`) with user, controller, action, stack trace, and client IP.
  - `spRegistrarDoctor` — transactional creation of a `DOCTOR` user account linked to its medical profile.
  - `spCambiarEstadoDoctor` — synchronizes active/inactive status between `Doctores` and `tbUsuario`.
  - `spCambiarEstadoEspecialidad` — prevents deactivating specialties with active doctors assigned.
  - `spValidarDisponibilidadCita` — detects appointment time overlaps per doctor.

### 3. UI Integration, Styling (CSS) & Client Scripts (JS)
- Integrated and customized the base UI template and shared layouts (`_Layout.cshtml` for the authenticated dashboard and `_LayoutExterno.cshtml` for authentication screens).
- Integrated custom stylesheets and frontend libraries: `app.css`, `panel.css`, `auth.css`, Bootstrap 5, and Bootstrap Icons.
- Built and integrated client-side scripts for sidebar navigation, interactive forms, and validation (`mazer-main.js`, `layout-sidebar.js`, `registro.js`, `archivos.js`, `horariosmedicos.js`, etc.).

### 4. Role-Based Access Control & Doctor-Specific Logic
- Designed and implemented role-based authorization (`ADMINISTRADOR`, `DOCTOR`, `RECEPCIONISTA`) using custom action filters (`AuthActionFilter`, `AdminActionFilter`, `DoctorOAdminActionFilter`) and session context (`NombreRol`, `IdDoctor`).
- Enforced strict clinical access rules for the **Doctor** role:
  - Exclusive clinical workflows: attending appointments (`Atender`) and recording clinical history, plus access to `Expedientes`, `HistorialMedico`, and `Archivos`.
  - Data scoping via `EsDoctor()` / `ObtenerIdDoctor()` so doctors only view their own appointments, patients, records, files, dashboard indicators, and patient filter dropdowns.
  - Administrative separation: doctors cannot create/edit patients or create/edit/cancel appointments, while retaining permission to upload, download, and edit clinical files belonging to their own patients.

### 5. Clinical Files Module, User Registration & Core Utility Service
- Built the complete **Clinical Files (`Archivos`)** module (`ArchivosController`, `Index`/`Create`/`Edit`/`Details` views, ViewModels, and `archivos.js`) supporting upload, download, metadata editing, and status management linked to patient records.
- Implemented the **User Registration** workflow (`HomeController.Registro`, `Registro.cshtml`, `registro.js`).
- Created [`UtilitarioService`](MediCore/Servicios/UtilitarioService.cs) to centralize session/role helpers, audit logging, PBKDF2-SHA256 password hashing, and cryptographically secure temporary password generation.

### 6. Fork Hardening & Workflow Improvements
Following the initial project delivery, this fork was hardened with:
- **Security:** PBKDF2-SHA256 password hashing (with seamless legacy upgrade on login), cryptographic RNG for temporary passwords, externalized SMTP secrets via `Web.secrets.config`, and file upload extension/MIME/size (10 MB) validation.
- **Authorization & Bug Fixes:** IDOR ownership checks across `Archivos`, `Expedientes`, and `HistorialMedico`; fixed logout session termination; current-password verification on password changes; and aligned `CK_Notificaciones_Tipo` constraint.
- **Clinic Workflow Polish:** Consistent appointment status management (`PENDIENTE` ↔ `CONFIRMADA`) for Receptionist and Admin, removal of redundant `PROGRAMADA` state, multi-day 8-hour doctor workday scheduling for Admin, and a clean minimal seed database.

---

## Tech Stack

| Layer | Technology |
| --- | --- |
| **Backend** | C#, ASP.NET MVC 5.2.9, .NET Framework 4.8.1 |
| **Data Access** | Entity Framework 6.5.2 (Database-First / EDMX) |
| **Database** | Microsoft SQL Server (T-SQL + Stored Procedures) |
| **Frontend** | Razor Views (`.cshtml`), HTML5, CSS3, Bootstrap 5.2.3, Bootstrap Icons, JavaScript, jQuery 3.7, jQuery Validation |
| **Notifications** | `System.Net.Mail` (SMTP) with HTML and plain-text templates in `EmailTemplates/` |

---

## Modules & Role-Based Access Matrix

The system defines three roles in `dbo.tbRol`:

| Module | Administrator | Doctor | Receptionist |
| --- | :---: | :---: | :---: |
| **Dashboard (Indicators)** | Global | Scoped to own appointments | Global |
| **Appointments (Create / Edit / Status / Cancel)** | Yes | View only (own schedule) | Yes |
| **Attend Appointment (`Atender`)** | Yes | Yes (clinical workflow) | No |
| **Patients** | Full management | Read-only (own patients) | Create / Edit / View |
| **Doctors & Specialties** | Full management | Hidden / restricted | Read-only |
| **Doctor Work Schedules (`Horarios`)** | Full management (multi-day 8h shifts) | Read-only (own schedule) | Read-only |
| **Medical Records (`Expedientes`)** | Yes | Own patients only | No |
| **Medical History (`HistorialMedico`)** | Yes | Own consultations only | No |
| **Clinical Files (`Archivos`)** | Full management | Create / Edit / Download (own patients) | No |
| **Users & Roles** | Yes | No | No |
| **Audit Log (`Bitacora`)** | Yes | No | No |
| **Personal Profile & Password** | Yes | Yes | Yes |

---

## Project Structure

```text
MediCore/
├── MediCore.slnx                         # Visual Studio solution
├── MediCore.sql                          # Idempotent SQL Server script (schema, FKs, SPs, minimal seed)
├── restore.ps1                           # Helper script to restore NuGet packages
└── MediCore/
    ├── App_Start/                        # BundleConfig, FilterConfig, RouteConfig
    ├── Content/                          # Stylesheets (app.css, panel.css, auth.css, Bootstrap, icons, images)
    ├── Controllers/                      # MVC Controllers (Home, Citas, Pacientes, Doctores, Especialidades,
    │                                     # HorariosMedicos, Expedientes, HistorialMedico, Archivos, Usuarios, Perfil, Bitacora)
    ├── EF/                               # Entity Framework model (Model1.edmx, DbContext, entities)
    ├── EmailTemplates/                   # HTML & TXT email templates (Welcome, Admin Credentials, Recovery, Appointments)
    ├── Models/                           # ViewModels, ModelBinders, and Auth/Role ActionFilters
    ├── Scripts/                          # Per-module JS scripts and frontend libraries
    ├── Servicios/                        # UtilitarioService (security/audit/session) & EmailService (SMTP)
    ├── Views/                            # Razor views grouped by module + shared layouts
    ├── Web.config                        # Application, EF, and SMTP base configuration
    └── Web.secrets.config.example        # Template for local SMTP secrets (Web.secrets.config is gitignored)
```

---

## Database & Default Seed Accounts

[`MediCore.sql`](MediCore.sql) is idempotent and creates the **`MediCore`** database with the following tables:

- **`tbRol`** & **`tbUsuario`**: user accounts, active state, role assignment, PBKDF2 password storage, and temporary password expiration.
- **`Especialidades`**, **`Doctores`**, & **`HorariosMedicos`**: medical specialties, doctor profiles linked to user accounts, and multi-day work shifts.
- **`Pacientes`** & **`Citas`**: patient directory, appointment lifecycle (`PENDIENTE`, `CONFIRMADA`, `ATENDIDA`, `CANCELADA`, `SOLICITUD`), cancellation reasons, and follow-up links (`id_cita_anterior`).
- **`Expedientes`**, **`HistorialMedico`**, & **`Archivos`**: clinical records, consultation diagnostics/prescriptions, and attached clinical files.
- **`Notificaciones`** & **`Bitacora`**: outgoing email tracking and application audit trail.

### Standard Seed Accounts (for Local Testing)
Running [`MediCore.sql`](MediCore.sql) initializes the base medical specialties and three standard test accounts (passwords automatically upgrade to PBKDF2-SHA256 hashes on first login):

| Role | Email | Password | Notes |
| --- | --- | --- | --- |
| **Administrator** | `admin@medicore.com` | `Admin123` | Full system access |
| **Doctor** | `doctor@medicore.com` | `Doctor123` | Dr. Carlos Méndez Rojas (Medicina General · Mon–Fri 08:00–16:00) |
| **Receptionist** | `recepcion@medicore.com` | `Recepcion123` | Daily clinic & appointment operations |

---

## Setup & Installation

### Prerequisites
- Windows with **Visual Studio 2022** (*ASP.NET and web development* workload) and **.NET Framework 4.8.1 Developer Pack**.
- **Microsoft SQL Server** (Express, Developer, or higher) and **SQL Server Management Studio (SSMS)**.

### Steps

1. **Clone the repository**
   ```bash
   git clone https://github.com/Fabstero/MediCore.git
   cd MediCore
   ```

2. **Initialize the database**
   - Open [`MediCore.sql`](MediCore.sql) in SSMS and execute it (`F5`).
   - This creates the `MediCore` database, tables, stored procedures, base specialties, and the 3 standard accounts above.

3. **Configure connection string & optional SMTP credentials**
   - In `MediCore/Web.config`, adjust `data source` under `<connectionStrings>` if your SQL Server instance is not `localhost`.
   - *(Optional — only required for sending real emails)* Copy `MediCore/Web.secrets.config.example` to `MediCore/Web.secrets.config` (gitignored) and add your Gmail address and Google **App Password**:
     ```xml
     <?xml version="1.0" encoding="utf-8"?>
     <appSettings>
       <add key="SmtpUser" value="your-email@gmail.com" />
       <add key="SmtpAppPassword" value="your-16-char-app-password" />
     </appSettings>
     ```

4. **Restore NuGet packages & run**
   - Open `MediCore.slnx` in Visual Studio.
   - Restore NuGet packages (*Right-click Solution → Restore NuGet Packages*), then rebuild (`Ctrl+Shift+B`) and run with **IIS Express** (`F5`).

---

## Credits & Context

Collaborative academic project originally developed in [`AdryHD/MediCore`](https://github.com/AdryHD/MediCore) alongside [@AdryHD](https://github.com/AdryHD), [@Isaac2815](https://github.com/Isaac2815), [@erickzuniga24](https://github.com/erickzuniga24), and [@Fabstero](https://github.com/Fabstero).
