using MediCore.EF;
using MediCore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Web;

namespace MediCore.Servicios
{
    public class UtilitarioService
    {
        private const string PrefijoHash = "PBKDF2$";
        private const int IteracionesPbkdf2 = 100000;
        private const int TamanoSalt = 16;
        private const int TamanoHash = 32;

        public string HashContrasenna(string contrasennaPlana)
        {
            if (string.IsNullOrEmpty(contrasennaPlana))
                throw new ArgumentException("La contraseña no puede estar vacía.", nameof(contrasennaPlana));

            byte[] salt = new byte[TamanoSalt];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            byte[] hash;
            using (var pbkdf2 = new Rfc2898DeriveBytes(contrasennaPlana, salt, IteracionesPbkdf2, HashAlgorithmName.SHA256))
            {
                hash = pbkdf2.GetBytes(TamanoHash);
            }

            return string.Format("{0}{1}${2}${3}",
                PrefijoHash,
                IteracionesPbkdf2,
                Convert.ToBase64String(salt),
                Convert.ToBase64String(hash));
        }

        public bool EsHashContrasenna(string valorAlmacenado)
        {
            return !string.IsNullOrEmpty(valorAlmacenado) && valorAlmacenado.StartsWith(PrefijoHash, StringComparison.Ordinal);
        }

        public bool VerificarContrasenna(string contrasennaIngresada, string valorAlmacenado)
        {
            if (string.IsNullOrEmpty(contrasennaIngresada) || string.IsNullOrEmpty(valorAlmacenado))
                return false;

            if (!EsHashContrasenna(valorAlmacenado))
            {
                return string.Equals(contrasennaIngresada, valorAlmacenado, StringComparison.Ordinal);
            }

            var partes = valorAlmacenado.Split('$');
            if (partes.Length != 4)
                return false;

            int iteraciones;
            if (!int.TryParse(partes[1], out iteraciones) || iteraciones <= 0)
                return false;

            try
            {
                byte[] salt = Convert.FromBase64String(partes[2]);
                byte[] hashEsperado = Convert.FromBase64String(partes[3]);

                byte[] hashCalculado;
                using (var pbkdf2 = new Rfc2898DeriveBytes(contrasennaIngresada, salt, iteraciones, HashAlgorithmName.SHA256))
                {
                    hashCalculado = pbkdf2.GetBytes(hashEsperado.Length);
                }

                return ComparacionTiempoConstante(hashCalculado, hashEsperado);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        public string GenerarContrasennaTemporal(int longitud = 10)
        {
            const string caracteres = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789";
            var resultado = new char[longitud];
            var buffer = new byte[4];

            using (var rng = RandomNumberGenerator.Create())
            {
                for (int i = 0; i < longitud; i++)
                {
                    rng.GetBytes(buffer);
                    uint numero = BitConverter.ToUInt32(buffer, 0);
                    resultado[i] = caracteres[(int)(numero % (uint)caracteres.Length)];
                }
            }

            return new string(resultado);
        }

        private static bool ComparacionTiempoConstante(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length)
                return false;

            int diff = 0;
            for (int i = 0; i < a.Length; i++)
            {
                diff |= a[i] ^ b[i];
            }

            return diff == 0;
        }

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
                return db.tbRol
                    .Where(r => r.id_rol == idRol.Value)
                    .Select(r => r.nombre_rol)
                    .FirstOrDefault();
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