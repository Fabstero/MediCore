using MediCore.EF;
using MediCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MediCore.Servicios
{
    public class UtilitarioService
    {
        private int? ObtenerIdUsuarioActual()
        {
            if (HttpContext.Current?.Session != null)
            {
                return HttpContext.Current.Session["Consecutivo"] as int?;
            }
            return null;
        }

        public int? ObtenerIdDoctor()
        {
            return HttpContext.Current?.Session?["IdDoctor"] as int?;
        }

        public bool EsDoctor()
        {
            var rol = (HttpContext.Current?.Session?["NombreRol"] as string ?? "").ToUpper();
            return rol == "DOCTOR";
        }

        public string ObtenerNombreRol(MediCoreEntities db, int? idRol)
        {
            if (db == null || !idRol.HasValue)
            {
                return null;
            }

            try
            {
                return db.Database.SqlQuery<string>(
                    "SELECT nombre_rol FROM dbo.tbRol WHERE id_rol = @p0", idRol.Value).FirstOrDefault();
            }
            catch
            {
                return null;
            }
        }

        private string ObtenerIp()
        {
            return HttpContext.Current?.Request?.UserHostAddress;
        }

        public void RegistrarEvento(string controlador, string accion, string mensaje, int? idUsuario = null)
        {
            try
            {
                using (var dbContext = new MediCoreEntities())
                {
                    dbContext.spRegistrarBitacora(
                        "INFO",
                        idUsuario ?? ObtenerIdUsuarioActual(),
                        controlador,
                        accion,
                        mensaje,
                        null,
                        ObtenerIp()
                    );
                }
            }
            catch
            {
            }
        }

        public void RegistrarErrorBitacora(Exception ex, string controlador, string accion, int? idUsuario = null)
        {
            try
            {
                using (var dbContext = new MediCoreEntities())
                {
                    dbContext.spRegistrarBitacora(
                        "ERROR",
                        idUsuario ?? ObtenerIdUsuarioActual(),
                        controlador,
                        accion,
                        ex.Message,
                        ex.StackTrace,
                        ObtenerIp()
                    );
                }
            }
            catch
            {
            }
        }
    }
}