using _20241930068_AlvinAmaya_WebApiPacientesExamen.Entities;
using _20241930068_AlvinAmaya_WebApiPacientesExamen.Infrastructure.Repository;

namespace _20241930068_AlvinAmaya_WebApiPacientesExamen.Features
{
    public class PacientesAppService
    {
        private readonly PacientesRepository pacientesRepository;
        private readonly PacientesDomainService pacientesDomainService;

        public PacientesAppService(PacientesRepository pacientesRepository, PacientesDomainService pacientesDomainService)
        {
            this.pacientesRepository = pacientesRepository;
            this.pacientesDomainService = pacientesDomainService;
        }

        public async Task<List<Paciente>> GetPacientes()
        {
            return await pacientesRepository.GetPacientes();
        }

        public async Task<Paciente> GetPacienteById(int id)
        {
            return await pacientesRepository.GetPacienteById(id);
        }

        public async Task<Paciente> AddPaciente(Paciente paciente)
        {
            if (pacientesDomainService.validarDatosPaciente(paciente))
            {
                return await pacientesRepository.AddPaciente(paciente);
            }
            return new Paciente();
        }

        public async Task<Paciente> UpdatePaciente(int id, Paciente paciente)
        {
            if (pacientesDomainService.validarDatosPaciente(paciente))
            {
                return await pacientesRepository.UpdatePaciente(id, paciente);
            }
            return new Paciente();
        }

        public async Task<bool> DeletePaciente(int id)
        {
            return await pacientesRepository.DeletePaciente(id);
        }
    }
}
