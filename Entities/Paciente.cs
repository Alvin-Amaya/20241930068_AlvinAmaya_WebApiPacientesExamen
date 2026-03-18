namespace _20241930068_AlvinAmaya_WebApiPacientesExamen.Entities
{
    public class Paciente
    {
        public int id { get; set; }
        public string nombreCompleto { get; set; }
        public string numeroIdentidad { get; set; }
        public DateTime fechaNacimiento { get; set; }
        public string telefono { get; set; }
        public bool activo { get; set; }
    }
}
