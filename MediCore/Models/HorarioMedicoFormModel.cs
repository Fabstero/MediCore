using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MediCore.Models
{

    public class HorarioMedicoFormModel
    {
        public int IdHorario { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un doctor.")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un doctor.")]
        [Display(Name = "Doctor")]
        public int IdDoctor { get; set; }

        [Display(Name = "Día de la semana")]
        public byte DiaSemana { get; set; }

        [Display(Name = "Días de la semana")]
        public List<byte> DiasSeleccionados { get; set; } = new List<byte> { 1, 2, 3, 4, 5 };

        [Required(ErrorMessage = "La hora de inicio es obligatoria.")]
        [DataType(DataType.Time)]
        [Display(Name = "Hora de inicio")]
        public TimeSpan HoraInicio { get; set; } = new TimeSpan(8, 0, 0);

        [Required(ErrorMessage = "La hora de fin es obligatoria.")]
        [DataType(DataType.Time)]
        [Display(Name = "Hora de fin")]
        public TimeSpan HoraFin { get; set; } = new TimeSpan(16, 0, 0);

        [Range(15, 120, ErrorMessage = "La duración de la cita debe estar entre 15 y 120 minutos.")]
        [Display(Name = "Duración de la cita (minutos)")]
        public int DuracionCita { get; set; } = 30;
    }
}