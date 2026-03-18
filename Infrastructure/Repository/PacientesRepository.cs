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

        public async Task<List<Entities.Paciente>> GetPacientes()
        {
            return await dBcontext.Pacientes.ToListAsync();
        }

        public async Task<Entities.Paciente> GetPacienteById(int id)
        {
            Paciente? paciente = await dBcontext.Pacientes.FirstOrDefaultAsync(x => x.Id == id);

        }
    }
}
