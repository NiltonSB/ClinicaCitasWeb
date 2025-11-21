namespace ClinicaCitasWeb.Models
{
    public class Paciente
    {
        public int Id { get; set; }

        public string Nombre { get; set; }

        public string Documento { get; set; }  // DNI o similar

        public string Telefono { get; set; }

        public string Correo { get; set; }
    }
}
