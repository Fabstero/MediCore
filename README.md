<p align="center">
  <img src="MediCore/Content/images/LogoMediCore.png" alt="MediCore Logo" width="220" />
</p>

# MediCore — Sistema de Gestión Médica

**MediCore** es una aplicación web desarrollada en **ASP.NET MVC 5 (.NET Framework 4.8.1)** con **SQL Server** y **Entity Framework 6** para la gestión integral de una clínica médica: administración de pacientes, doctores, especialidades, horarios médicos, citas (incluyendo atención médica y citas de seguimiento), expedientes clínicos, historial médico, archivos adjuntos, notificaciones por correo electrónico y bitácora de auditoría.

> **Nota sobre este repositorio (Fork):** Este repositorio es un fork de [`AdryHD/MediCore`](https://github.com/AdryHD/MediCore) mantenido por **[@Fabstero](https://github.com/Fabstero)** como respaldo y documentación formal de la participación realizada durante el desarrollo del proyecto colaborativo.

---

## Mi Participación en el Proyecto ([@Fabstero](https://github.com/Fabstero))

Durante el trabajo en equipo, varias tareas de diseño, configuración base e integración se trabajaron en sesiones conjuntas o se integraron mediante merges/commits consolidados en otras ramas, por lo que el historial individual de commits no refleja en su totalidad el alcance de mis aportes. A continuación se detallan las áreas y responsabilidades que asumí en **MediCore**:

### 1. Arquitectura y Estructuración del Patrón MVC
- Definición y estructuración base del proyecto siguiendo el patrón **Modelo–Vista–Controlador (MVC)** en ASP.NET MVC 5.
- Organización de carpetas y separación de responsabilidades entre `Controllers`, `Models` (ViewModels y filtros de acción), `Views`, `EF` (capa de acceso a datos con Entity Framework 6 Database-First), `Servicios` y `App_Start` (`RouteConfig`, `BundleConfig`, `FilterConfig`).
- Corrección y estabilización del modelo de Entity Framework (`Model1.edmx` y contexto `MediCoreEntities`) y estandarización del manejo de excepciones (`try/catch`) en los controladores del sistema.

### 2. Procedimientos Almacenados en SQL Server
- Desarrollo e integración de **procedimientos almacenados** en [`MediCore.sql`](MediCore.sql) para encapsular operaciones clave de negocio y auditoría:
  - `sp_RegistrarUsuario` — registro de nuevos usuarios con rol asignado.
  - `spRegistrarBitacora` — registro centralizado de eventos (`INFO`, `WARN`, `ERROR`), usuario, controlador, acción, traza e IP.
  - `spRegistrarDoctor` — creación transaccional del usuario con rol `DOCTOR` y su perfil médico vinculado.
  - `spCambiarEstadoDoctor` — sincronización del estado entre `Doctores` y `tbUsuario`.
  - `spCambiarEstadoEspecialidad` — validación de doctores activos antes de inactivar una especialidad.
  - `spValidarDisponibilidadCita` — detección de traslapes de horario por doctor.

### 3. Integración Visual, Estilos (CSS) y Scripts (JS)
- Incorporación y adaptación de la plantilla base del sistema y sus layouts compartidos (`_Layout.cshtml` para el panel interno y `_LayoutExterno.cshtml` para autenticación).
- Integración de hojas de estilo personalizadas y librerías UI: `app.css`, `panel.css`, `auth.css`, Bootstrap 5 y Bootstrap Icons.
- Integración y desarrollo de scripts en JavaScript para interactividad, navegación lateral y validaciones en cliente (`mazer-main.js`, `layout-sidebar.js`, `registro.js`, `archivos.js`, entre otros).

### 4. Roles de Usuario y Lógica Exclusiva para Doctores
- Diseño e implementación de la lógica de control de acceso basada en roles (`ADMINISTRADOR`, `DOCTOR`, `RECEPCIONISTA`) mediante filtros de acción (`AuthActionFilter`, `AdminActionFilter`, `DoctorOAdminActionFilter`) y manejo de sesión (`NombreRol`, `IdDoctor`).
- Implementación de restricciones para que **solo los doctores** (y administración según corresponda) puedan ejecutar funciones clínicas sensibles:
  - Atención de citas médicas (`Atender`) y registro en historial médico.
  - Acceso a módulos clínicos reservados (`Expedientes`, `HistorialMedico`, `Archivos`).
  - Segmentación de datos y vistas según el doctor en sesión (`EsDoctor()` / `ObtenerIdDoctor()`), limitando listados, expedientes, citas e indicadores a sus propios pacientes y agenda, y ocultando secciones administrativas en el menú lateral.

### 5. Módulo de Archivos Clínicos, Registro y Servicio Utilitario
- Desarrollo completo del **Módulo de Archivos** (`ArchivosController`, vistas `Index`/`Create`/`Edit`/`Details`, modelos `ArchivoListaModel`, `ArchivosFormModel`, `ArchivoDetalleModel` y script `archivos.js`), con carga, descarga, edición y control de estado asociados a expedientes.
- Implementación funcional del módulo de **Registro de usuarios** (`HomeController.Registro`, `Registro.cshtml`, `registro.js`).
- Creación de [`UtilitarioService`](MediCore/Servicios/UtilitarioService.cs) para centralizar la obtención de contexto de sesión (`Consecutivo`, `IdDoctor`, `EsDoctor`), el registro de eventos y el manejo uniforme de errores en bitácora en todos los controladores.

---

## Tecnologías Utilizadas

| Capa | Tecnología |
| --- | --- |
| **Backend** | C#, ASP.NET MVC 5.2.9, .NET Framework 4.8.1 |
| **Acceso a Datos** | Entity Framework 6.5.2 (Database-First / EDMX) |
| **Base de Datos** | Microsoft SQL Server (T-SQL + Stored Procedures) |
| **Frontend** | Razor Views (`.cshtml`), HTML5, CSS3, Bootstrap 5.2.3, Bootstrap Icons, JavaScript, jQuery 3.7, jQuery Validation |
| **Notificaciones** | `System.Net.Mail` (SMTP) con plantillas HTML y texto plano en `EmailTemplates/` |

---

## Módulos y Control de Acceso por Rol

El sistema cuenta con tres roles definidos en `dbo.tbRol`:

| Módulo | Administrador | Doctor | Recepcionista |
| --- | :---: | :---: | :---: |
| **Panel Principal (Indicadores)** | Global | Filtrado por sus citas | Global |
| **Citas (Agendar / Consultar / Editar)** | Sí | Solo sus citas | Sí |
| **Atender Cita** | Sí | Sí (función clínica) | No |
| **Pacientes** | Gestión completa | Consulta de sus pacientes | Gestión operativa |
| **Doctores y Especialidades** | Gestión completa | Oculto / restringido | Consulta |
| **Horarios Médicos** | Gestión completa | Consulta | Consulta |
| **Expedientes Clínicos** | Sí | Solo sus pacientes | No |
| **Historial Médico** | Sí | Solo sus consultas | No |
| **Archivos Clínicos** | Gestión completa | Alta, consulta y descarga (sus pacientes) | No |
| **Usuarios y Roles** | Sí | No | No |
| **Bitácora de Auditoría** | Sí | No | No |
| **Perfil / Configuración Personal** | Sí | Sí | Sí |

---

## Estructura del Proyecto

```text
MediCore/
├── MediCore.slnx                 # Solución de Visual Studio
├── MediCore.sql                  # Script idempotente de BD (tablas, FKs, SPs y datos semilla)
├── restore.ps1                   # Script auxiliar para restaurar paquetes NuGet
└── MediCore/
    ├── App_Start/                # BundleConfig, FilterConfig, RouteConfig
    ├── Content/                  # Hojas de estilo (app.css, panel.css, auth.css, Bootstrap, iconos e imágenes)
    ├── Controllers/              # Controladores MVC (Home, Citas, Pacientes, Doctores, Especialidades,
    │                             # HorariosMedicos, Expedientes, HistorialMedico, Archivos, Usuarios, Perfil, Bitacora)
    ├── EF/                       # Modelo Entity Framework (Model1.edmx, DbContext y entidades)
    ├── EmailTemplates/           # Plantillas HTML y TXT (Bienvenida, Credenciales, Recuperación, Citas)
    ├── Models/                   # ViewModels, ModelBinders y ActionFilters de autenticación/roles
    ├── Scripts/                  # Scripts JS por módulo y librerías frontend
    ├── Servicios/                # UtilitarioService (bitácora/sesión) y EmailService (SMTP)
    ├── Views/                    # Vistas Razor organizadas por módulo + layouts en Shared/
    └── Web.config                # Configuración de aplicación, EF y SMTP
```

---

## Base de Datos

El script [`MediCore.sql`](MediCore.sql) es idempotente y crea la base de datos **`MediCore`** con las siguientes tablas principales:

- **`tbRol`** y **`tbUsuario`**: gestión de credenciales, estado, roles y expiración de contraseñas temporales.
- **`Especialidades`**, **`Doctores`** y **`HorariosMedicos`**: catálogo médico, vinculación con usuarios y franjas de atención.
- **`Pacientes`** y **`Citas`**: agenda médica, estados de cita (`PENDIENTE`, `PROGRAMADA`, `CONFIRMADA`, `REPROGRAMADA`, `CANCELADA`, `ATENDIDA`, `SOLICITUD`), cancelaciones y seguimiento (`id_cita_anterior`).
- **`Expedientes`**, **`HistorialMedico`** y **`Archivos`**: información clínica, consultas, diagnósticos, medicamentos, próximas citas y documentos adjuntos.
- **`Notificaciones`** y **`Bitacora`**: trazabilidad de correos enviados y auditoría de eventos/errores.

---

## Instalación y Puesta en Marcha

### Requisitos Previos
- Windows con **Visual Studio 2022** (carga de trabajo *ASP.NET y desarrollo web*) y **.NET Framework 4.8.1 Developer Pack**.
- **Microsoft SQL Server** (Express, Developer o superior) y SQL Server Management Studio (SSMS).

### Pasos de Configuración

1. **Clonar el repositorio**
   ```bash
   git clone https://github.com/Fabstero/MediCore.git
   cd MediCore
   ```

2. **Crear la base de datos**
   - Abrir [`MediCore.sql`](MediCore.sql) en SQL Server Management Studio (SSMS) y ejecutarlo.
   - El script creará la base de datos `MediCore`, todas sus tablas, procedimientos almacenados y datos de prueba iniciales (incluyendo el usuario administrador por defecto y usuarios/doctores de demostración).

3. **Configurar cadena de conexión y correo SMTP**
   - Editar `MediCore/Web.config` y ajustar `data source` en `<connectionStrings>` según tu instancia local de SQL Server (por defecto `localhost`).
   - Configurar los parámetros SMTP en `<appSettings>` con tus propias credenciales (nunca subir contraseñas reales al repositorio):
     ```xml
     <add key="SmtpHost" value="smtp.gmail.com" />
     <add key="SmtpPort" value="587" />
     <add key="SmtpEnableSsl" value="true" />
     <add key="SmtpUser" value="tu-correo@ejemplo.com" />
     <add key="SmtpAppPassword" value="tu-app-password" />
     <add key="SmtpFromName" value="MediCore" />
     ```

4. **Restaurar paquetes NuGet y ejecutar**
   - Abrir `MediCore.slnx` en Visual Studio.
   - Restaurar paquetes NuGet (*Click derecho en la solución → Restaurar paquetes NuGet*).
   - Compilar y ejecutar el proyecto con **IIS Express** (`F5`).

---

## Créditos y Contexto

Proyecto académico colaborativo desarrollado originalmente en [`AdryHD/MediCore`](https://github.com/AdryHD/MediCore) junto con [@AdryHD](https://github.com/AdryHD), [@Isaac2815](https://github.com/Isaac2815), [@erickzuniga24](https://github.com/erickzuniga24) y [@Fabstero](https://github.com/Fabstero).
