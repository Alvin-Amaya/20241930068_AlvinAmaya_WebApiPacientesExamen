using _20241930068_AlvinAmaya_WebApiPacientesExamen.Entities;
using _20241930068_AlvinAmaya_WebApiPacientesExamen.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace _20241930068_AlvinAmaya_WebApiPacientesExamen.Infrastructure.Repository
{
    public class PacientesRepository
    {
        private readonly PacientesDBContex dBcontext;
        public PacientesRepository(PacientesDBContex dBContex)
        {
            this.dBcontext = dBContex;
        }

        public async Task<List<Paciente>> GetPacientes()
        {
            return await dBcontext.Pacientes.ToListAsync();
        }

        public async Task<Paciente> GetPacienteById(int id)
        {
            Paciente? paciente = await dBcontext.Pacientes.FirstOrDefaultAsync(x => x.id == id);
            return paciente ?? new Paciente();
        }

        public async Task<Paciente> AddPaciente(Paciente paciente)
        {
            dBcontext.Pacientes.Add(paciente);
            await dBcontext.SaveChangesAsync();
            return paciente;
        }

        public async Task<Paciente> UpdatePaciente(int id, Paciente paciente)
        {
            Paciente? pacienteExistente = await dBcontext.Pacientes.FirstOrDefaultAsync(x => x.id == id);
            if (pacienteExistente == null)
            {
                return new Paciente();
            }
            pacienteExistente.nombreCompleto = paciente.nombreCompleto;
            pacienteExistente.numeroIdentidad = paciente.numeroIdentidad;
            pacienteExistente.fechaNacimiento = paciente.fechaNacimiento;
            pacienteExistente.telefono = paciente.telefono;
            pacienteExistente.activo = paciente.activo;
            await dBcontext.SaveChangesAsync();
            return pacienteExistente;
        }

        public async Task<bool> DeletePaciente(int id)
        {
            Paciente? pacienteExistente = await dBcontext.Pacientes.FirstOrDefaultAsync(x => x.id == id);
            if (pacienteExistente == null)
            {
                return false;
            }
            dBcontext.Pacientes.Remove(pacienteExistente);
            await dBcontext.SaveChangesAsync();
            return true;
        }
    }
}
