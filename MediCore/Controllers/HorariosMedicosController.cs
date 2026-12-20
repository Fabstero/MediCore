using MediCore.EF;
using MediCore.Models;
using MediCore.Servicios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web.Mvc;

namespace MediCore.Controllers
{
    [AuthActionFilter]
    public class HorariosMedicosController : Controller
    {
        private const string NombreControlador = "HorariosMedicos";
        private const int TamanoPagina = 10;
        private readonly UtilitarioService _utilitario = new UtilitarioService();

        private static readonly Dictionary<byte, string> DiasSemana = new Dictionary<byte, string>
        {
            { 1, "Lunes" },
            { 2, "Martes" },
            { 3, "Miércoles" },
            { 4, "Jueves" },
            { 5, "Viernes" },
            { 6, "Sábado" },
            { 7, "Domingo" }
        };

        public ActionResult Index(int? idDoctor, byte? diaSemana, string estado, int page = 1)
        {
            ViewBag.ActiveMenu = "Horarios";

            using (var db = new MediCoreEntities())
            {
                try
                {
                    var query = db.HorariosMedicos.AsQueryable();

                    var idDoctorSesion = Session["IdDoctor"] as int?;
                    var esDoctorRol = (Session["NombreRol"] as string ?? "").ToUpper() == "DOCTOR";
                    if (esDoctorRol && idDoctorSesion.HasValue)
                        idDoctor = idDoctorSesion.Value;
                    ViewBag.EsDoctor = esDoctorRol;

                    if (idDoctor.HasValue && idDoctor.Value > 0)
                    {
                        query = query.Where(h => h.id_doctor == idDoctor.Value);
                    }

                    if (diaSemana.HasValue && diaSemana.Value > 0)
                    {
                        query = query.Where(h => h.dia_semana == diaSemana.Value);
                    }

                    if (!string.IsNullOrWhiteSpace(estado))
                    {
                        query = query.Where(h => h.estado == estado);
                    }

                    int totalRegistros = query.Count();
                    if (page < 1) page = 1;
                    int totalPaginas = (int)Math.Ceiling(totalRegistros / (double)TamanoPagina);

                    var doctores = db.Doctores.OrderBy(d => d.nombre_completo).ToList();
                    var dictDoctores = doctores.ToDictionary(d => d.id_doctor, d => d.nombre_completo);

                    var horarios = query
                        .OrderBy(h => h.id_doctor)
                        .ThenBy(h => h.dia_semana)
                        .ThenBy(h => h.hora_inicio)
                        .Skip((page - 1) * TamanoPagina)
                        .Take(TamanoPagina)
                        .ToList()
                        .Select(h => new HorarioListaModel
                        {
                            IdHorario      = h.id_horario,
                            IdDoctor       = h.id_doctor,
                            NombreDoctor   = dictDoctores.ContainsKey(h.id_doctor) ? dictDoctores[h.id_doctor] : "—",
                            DiaSemana      = h.dia_semana,
                            NombreDia      = DiasSemana.ContainsKey(h.dia_semana) ? DiasSemana[h.dia_semana] : "—",
                            HoraInicio     = h.hora_inicio,
                            HoraFin        = h.hora_fin,
                            DuracionCitaMin = h.duracion_cita_min > 0 ? h.duracion_cita_min : 30,
                            Estado         = h.estado
                        })
                        .ToList();

                    ViewBag.DiasSemana = DiasSemana;
                    ViewBag.Doctores = new SelectList(doctores, "id_doctor", "nombre_completo", idDoctor);
                    ViewBag.FiltroDoctor = idDoctor;
                    ViewBag.FiltroDiaSemana = diaSemana;
                    ViewBag.FiltroEstado = estado;
                    ViewBag.PaginaActual = page;
                    ViewBag.TotalPaginas = totalPaginas;
                    ViewBag.TotalRegistros = totalRegistros;

                    return View(horarios);
                }
                catch (Exception ex)
                {
                    _utilitario.RegistrarErrorBitacora(ex, NombreControlador, MethodBase.GetCurrentMethod().Name);
                    TempData["Error"] = "Ocurrió un error al cargar los horarios médicos.";
                    return View(new List<HorarioListaModel>());
                }
            }
        }

        [AdminActionFilter]
        [HttpGet]
        public ActionResult Create()
        {
            ViewBag.ActiveMenu = "Horarios";

            using (var db = new MediCoreEntities())
            {
                CargarDoctoresActivos(db, null);
            }

            return View(new HorarioMedicoFormModel());
        }

        [AdminActionFilter]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(HorarioMedicoFormModel model)
        {
            ViewBag.ActiveMenu = "Horarios";

            var dias = (model.DiasSeleccionados != null && model.DiasSeleccionados.Any())
                ? model.DiasSeleccionados.Where(d => d >= 1 && d <= 7).Distinct().OrderBy(d => d).ToList()
                : (model.DiaSemana >= 1 && model.DiaSemana <= 7 ? new List<byte> { model.DiaSemana } : new List<byte>());

            model.DiasSeleccionados = dias;

            using (var db = new MediCoreEntities())
            {
                if (!dias.Any())
                {
                    ModelState.AddModelError("DiasSeleccionados", "Debe seleccionar al menos un día de la semana.");
                }

                ValidarHorarioMultiple(db, model, dias);

                if (!ModelState.IsValid)
                {
                    CargarDoctoresActivos(db, model.IdDoctor);
                    return View(model);
                }

                try
                {
                    int duracion = model.DuracionCita >= 15 ? model.DuracionCita : 30;

                    foreach (var dia in dias)
                    {
                        var horario = new HorariosMedicos
                        {
                            id_doctor = model.IdDoctor,
                            dia_semana = dia,
                            hora_inicio = model.HoraInicio,
                            hora_fin = model.HoraFin,
                            duracion_cita_min = duracion,
                            estado = "ACTIVO"
                        };

                        db.HorariosMedicos.Add(horario);
                    }

                    db.SaveChanges();

                    var nombresDias = string.Join(", ", dias.Select(d => DiasSemana.ContainsKey(d) ? DiasSemana[d] : d.ToString()));
                    _utilitario.RegistrarEvento(
                       NombreControlador,
                       MethodBase.GetCurrentMethod().Name,
                       string.Format("Se registraron {0} horario(s) ({1}) de {2:hh\\:mm} a {3:hh\\:mm} para el doctor Id: {4}.",
                           dias.Count, nombresDias, model.HoraInicio, model.HoraFin, model.IdDoctor));

                    TempData["Success"] = dias.Count == 1
                        ? "Horario médico registrado correctamente."
                        : string.Format("Se registraron {0} jornadas médicas correctamente ({1}).", dias.Count, nombresDias);
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    _utilitario.RegistrarErrorBitacora(ex, NombreControlador, MethodBase.GetCurrentMethod().Name);
                    ModelState.AddModelError("", "Ocurrió un error al registrar el horario médico. Intente nuevamente.");
                    CargarDoctoresActivos(db, model.IdDoctor);
                    return View(model);
                }
            }
        }

        [AdminActionFilter]
        [HttpGet]
        public ActionResult Edit(int id)
        {
            ViewBag.ActiveMenu = "Horarios";

            using (var db = new MediCoreEntities())
            {
                var horario = db.HorariosMedicos.FirstOrDefault(h => h.id_horario == id);

                if (horario == null)
                {
                    TempData["Error"] = "El horario solicitado no existe.";
                    return RedirectToAction("Index");
                }

                var model = new HorarioMedicoFormModel
                {
                    IdHorario = horario.id_horario,
                    IdDoctor = horario.id_doctor,
                    DiaSemana = horario.dia_semana,
                    HoraInicio = horario.hora_inicio,
                    HoraFin = horario.hora_fin,
                    DuracionCita = horario.duracion_cita_min
                };

                CargarDoctoresActivos(db, model.IdDoctor);

                return View(model);
            }
        }

        [AdminActionFilter]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(HorarioMedicoFormModel model)
        {
            ViewBag.ActiveMenu = "Horarios";

            using (var db = new MediCoreEntities())
            {
                if (model.DiaSemana < 1 || model.DiaSemana > 7)
                {
                    ModelState.AddModelError("DiaSemana", "Debe seleccionar el día de la semana.");
                }

                ValidarHorario(db, model);

                if (!ModelState.IsValid)
                {
                    CargarDoctoresActivos(db, model.IdDoctor);
                    return View(model);
                }

                try
                {
                    var horario = db.HorariosMedicos.FirstOrDefault(h => h.id_horario == model.IdHorario);

                    if (horario == null)
                    {
                        TempData["Error"] = "El horario solicitado no existe.";
                        return RedirectToAction("Index");
                    }

                    horario.id_doctor = model.IdDoctor;
                    horario.dia_semana = model.DiaSemana;
                    horario.hora_inicio = model.HoraInicio;
                    horario.hora_fin = model.HoraFin;
                    horario.duracion_cita_min = model.DuracionCita >= 15 ? model.DuracionCita : 30;

                    db.SaveChanges();

                    _utilitario.RegistrarEvento(
                       NombreControlador,
                       MethodBase.GetCurrentMethod().Name, string.Format("Horario Id: {0} actualizado.", horario.id_horario));

                    TempData["Success"] = "Horario médico actualizado correctamente.";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    _utilitario.RegistrarErrorBitacora(ex, NombreControlador, MethodBase.GetCurrentMethod().Name);
                    ModelState.AddModelError("", "Ocurrió un error al actualizar el horario médico. Intente nuevamente.");
                    CargarDoctoresActivos(db, model.IdDoctor);
                    return View(model);
                }
            }
        }

        [AdminActionFilter]
        public ActionResult Details(int id)
        {
            ViewBag.ActiveMenu = "Horarios";

            using (var db = new MediCoreEntities())
            {
                var horario = db.HorariosMedicos.FirstOrDefault(h => h.id_horario == id);

                if (horario == null)
                {
                    TempData["Error"] = "El horario solicitado no existe.";
                    return RedirectToAction("Index");
                }

                var doctor = db.Doctores.FirstOrDefault(d => d.id_doctor == horario.id_doctor);

                ViewBag.NombreDoctor = doctor != null ? doctor.nombre_completo : "—";
                ViewBag.NombreDiaSemana = DiasSemana.ContainsKey(horario.dia_semana) ? DiasSemana[horario.dia_semana] : "—";

                return View(horario);
            }
        }

        [AdminActionFilter]
        [HttpGet]
        public ActionResult Delete(int id)
        {
            ViewBag.ActiveMenu = "Horarios";

            using (var db = new MediCoreEntities())
            {
                var horario = db.HorariosMedicos.FirstOrDefault(h => h.id_horario == id);

                if (horario == null)
                {
                    TempData["Error"] = "El horario solicitado no existe.";
                    return RedirectToAction("Index");
                }

                var doctor = db.Doctores.FirstOrDefault(d => d.id_doctor == horario.id_doctor);

                ViewBag.NombreDoctor = doctor != null ? doctor.nombre_completo : "—";
                ViewBag.NombreDiaSemana = DiasSemana.ContainsKey(horario.dia_semana) ? DiasSemana[horario.dia_semana] : "—";

                return View(horario);
            }
        }

        [AdminActionFilter]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            using (var db = new MediCoreEntities())
            {
                var horario = db.HorariosMedicos.FirstOrDefault(h => h.id_horario == id);

                if (horario == null)
                {
                    TempData["Error"] = "El horario solicitado no existe.";
                    return RedirectToAction("Index");
                }

                try
                {
                    horario.estado = "INACTIVO";
                    db.SaveChanges();

                    _utilitario.RegistrarEvento(
                       NombreControlador,
                       MethodBase.GetCurrentMethod().Name, string.Format("Horario Id: {0} desactivado.", horario.id_horario));

                    TempData["Success"] = "El horario médico fue desactivado correctamente y ya no aparecerá disponible para nuevas citas.";
                }
                catch (Exception ex)
                {
                    _utilitario.RegistrarErrorBitacora(ex, NombreControlador, MethodBase.GetCurrentMethod().Name);
                    TempData["Error"] = "Ocurrió un error al desactivar el horario médico.";
                }

                return RedirectToAction("Index");
            }
        }

        [AdminActionFilter]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CambiarEstado(int id, string nuevoEstado)
        {
            using (var db = new MediCoreEntities())
            {
                var horario = db.HorariosMedicos.FirstOrDefault(h => h.id_horario == id);

                if (horario == null)
                {
                    TempData["Error"] = "El horario solicitado no existe.";
                    return RedirectToAction("Index");
                }

                try
                {
                    horario.estado = nuevoEstado;
                    db.SaveChanges();

                    _utilitario.RegistrarEvento(
                       NombreControlador,
                       MethodBase.GetCurrentMethod().Name, string.Format("Horario Id: {0} cambiado a estado '{1}'.", id, nuevoEstado));
                    TempData["Success"] = nuevoEstado == "ACTIVO"
                        ? "El horario fue activado correctamente."
                        : "El horario fue desactivado correctamente.";
                }
                catch (Exception ex)
                {
                    _utilitario.RegistrarErrorBitacora(ex, NombreControlador, MethodBase.GetCurrentMethod().Name);
                    TempData["Error"] = "Ocurrió un error al cambiar el estado del horario.";
                }

                return RedirectToAction("Index");
            }
        }

        private void ValidarHorarioMultiple(MediCoreEntities db, HorarioMedicoFormModel model, List<byte> dias)
        {
            if (model.HoraFin <= model.HoraInicio)
            {
                ModelState.AddModelError("HoraFin", "La hora de fin debe ser mayor que la hora de inicio.");
                return;
            }

            if (model.DuracionCita < 15 || model.DuracionCita > 120)
            {
                ModelState.AddModelError("DuracionCita", "La duración de la cita debe estar entre 15 y 120 minutos.");
                return;
            }

            bool doctorValido = db.Doctores.Any(d => d.id_doctor == model.IdDoctor && d.estado == "ACTIVO");
            if (!doctorValido)
            {
                ModelState.AddModelError("IdDoctor", "El doctor seleccionado no existe o está inactivo.");
                return;
            }

            if (dias == null || !dias.Any())
                return;

            var diasTraslapados = new List<string>();
            foreach (var dia in dias)
            {
                bool traslapa = db.HorariosMedicos.Any(h =>
                    h.id_horario != model.IdHorario
                    && h.id_doctor == model.IdDoctor
                    && h.dia_semana == dia
                    && h.estado == "ACTIVO"
                    && model.HoraInicio < h.hora_fin
                    && model.HoraFin > h.hora_inicio);

                if (traslapa)
                {
                    diasTraslapados.Add(DiasSemana.ContainsKey(dia) ? DiasSemana[dia] : dia.ToString());
                }
            }

            if (diasTraslapados.Any())
            {
                ModelState.AddModelError("", string.Format(
                    "Ya existe un horario activo que se traslapa para este doctor en: {0}.",
                    string.Join(", ", diasTraslapados)));
            }
        }

        private void ValidarHorario(MediCoreEntities db, HorarioMedicoFormModel model)
        {
            if (model.HoraFin <= model.HoraInicio)
            {
                ModelState.AddModelError("HoraFin", "La hora de fin debe ser mayor que la hora de inicio.");
                return;
            }

            bool doctorValido = db.Doctores.Any(d => d.id_doctor == model.IdDoctor && d.estado == "ACTIVO");
            if (!doctorValido)
            {
                ModelState.AddModelError("IdDoctor", "El doctor seleccionado no existe o está inactivo.");
                return;
            }

            bool traslapa = db.HorariosMedicos.Any(h =>
                h.id_horario != model.IdHorario
                && h.id_doctor == model.IdDoctor
                && h.dia_semana == model.DiaSemana
                && h.estado == "ACTIVO"
                && model.HoraInicio < h.hora_fin
                && model.HoraFin > h.hora_inicio);

            if (traslapa)
            {
                ModelState.AddModelError("", "Ya existe un horario activo que se traslapa para este doctor en el día y rango de horas seleccionados.");
            }
        }

        private void CargarDoctoresActivos(MediCoreEntities db, int? seleccionado)
        {
            var doctores = db.Doctores
                .Where(d => d.estado == "ACTIVO")
                .OrderBy(d => d.nombre_completo)
                .ToList();

            ViewBag.Doctores = new SelectList(doctores, "id_doctor", "nombre_completo", seleccionado);
            ViewBag.DiasSemana = DiasSemana;
        }

    }
}