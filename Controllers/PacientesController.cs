using _20241930068_AlvinAmaya_WebApiPacientesExamen.Entities;
using _20241930068_AlvinAmaya_WebApiPacientesExamen.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace _20241930068_AlvinAmaya_WebApiPacientesExamen.Controllers
{
    [Route("api/pacientes")]
    [ApiController]
    public class PacientesController : ControllerBase
    {
        private readonly PacientesAppService pacientesAppService;
        public PacientesController(PacientesAppService pacientesAppService)
        {
            this.pacientesAppService = pacientesAppService;
        }

        [HttpGet]
        public async Task<IActionResult> GetPacientes()
        {
            return Ok(await pacientesAppService.GetPacientes());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPacienteById(int id)
        {
            return Ok(await pacientesAppService.GetPacienteById(id));
        }

        [HttpPost]
        public async Task<IActionResult> AddPaciente([FromBody] Paciente paciente)
        {
            return Ok(await pacientesAppService.AddPaciente(paciente));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePaciente(int id, [FromBody] Paciente paciente)
        {
            return Ok(await pacientesAppService.UpdatePaciente(id, paciente));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePaciente(int id)
        {
            return Ok(await pacientesAppService.DeletePaciente(id));
        }
    }
}
