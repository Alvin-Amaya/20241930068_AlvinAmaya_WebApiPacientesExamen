using _20241930068_AlvinAmaya_WebApiPacientesExamen.Entities;

namespace _20241930068_AlvinAmaya_WebApiPacientesExamen.Features
{
    public class PacientesDomainService
    {
        public bool validarDatosPaciente(Paciente paciente)
        {
            if (string.IsNullOrEmpty(paciente.nombreCompleto) ||
                string.IsNullOrEmpty(paciente.numeroIdentidad) ||
                paciente.numeroIdentidad.Length != 13 ||
                paciente.fechaNacimiento > DateTime.Now ||
                string.IsNullOrEmpty(paciente.telefono) ||
                paciente.telefono.Length < 8)
            {
                return false;
            }
            return true;
        }
    }
}
