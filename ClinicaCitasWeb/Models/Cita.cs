using System.ComponentModel.DataAnnotations;

namespace ClinicaCitasWeb.Models
{
    public class Cita
    {
        public int Id { get; set; }

        [Required]
        public int PacienteId { get; set; }
        public Paciente? Paciente { get; set; }

        [Required]
        public int MedicoId { get; set; }
        public Medico? Medico { get; set; }

        [Required]
        public DateTime FechaHora { get; set; }

        public string? Canal { get; set; }
        public string? Estado { get; set; }
    }
}
