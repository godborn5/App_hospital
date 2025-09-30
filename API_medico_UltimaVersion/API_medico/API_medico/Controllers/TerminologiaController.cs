using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using API_medico.ModelsTerminologia;
using Microsoft.EntityFrameworkCore;

namespace API_medico.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicamentosController : ControllerBase
    {
        private readonly TerminologiaContext _context;

        public MedicamentosController(TerminologiaContext context)
        {
            _context = context;
        }


        //obtener si el medicamento es comercializable o no mediante el codigo_atc

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMedicamento(string id)
        {
            var medicamento = await _context.Medicamentos
                .FirstOrDefaultAsync(m => m.CódAtc == id);

            if (medicamento == null)
                return NotFound();

            return Ok(new
            {
                existe = true,
                comercializado = medicamento.Comercializado
            });
        }

        [HttpGet("prescribibles")]
        public async Task<IActionResult> GetMedicamentosPrescribibles(int page = 1, int pageSize = 50)
        {
            var query = _context.Medicamentos
                .Where(m =>
                    m.Comercializado.ToUpper() == "SI" &&
                    m.Observaciones != null &&
                    (
                        m.Observaciones.Contains("Prescripción Médica") ||
                        m.Observaciones.Contains("Diagnóstico Hospitalario")
                    )
                );

            var total = await query.CountAsync();

            var medicamentos = await query
                .OrderBy(m => m.Medicamento1)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(m => new
                {
                    m.Medicamento1,
                    m.PrincipiosActivos,
                    m.CódAtc,
                    m.Estado,
                    m.Comercializado,
                    m.Observaciones,
                    m.Sustituible,
                    m.TrianguloAmarillo
                })
                .ToListAsync();

            return Ok(new
            {
                total,
                page,
                pageSize,
                medicamentos
            });
        }



        [HttpGet("buscar")]
        public async Task<IActionResult> BuscarMedicamentos(
    [FromQuery] string texto = "",
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 50)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 50;

            var textoNormalizado = texto?.ToLower() ?? "";

            var query = _context.Medicamentos
                .Where(m =>
                    m.Comercializado.ToUpper() == "SI" &&
                    m.Observaciones != null &&
                    (
                        m.Observaciones.Contains("Prescripción Médica") ||
                        m.Observaciones.Contains("Diagnóstico Hospitalario")
                    ) &&
                    (
                        m.Medicamento1.ToLower().Contains(textoNormalizado) ||
                        m.PrincipiosActivos.ToLower().Contains(textoNormalizado) ||
                        m.CódAtc.ToLower().Contains(textoNormalizado)
                    )
                );

            var total = await query.CountAsync();

            var medicamentos = await query
                .OrderBy(m => m.Medicamento1)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(m => new
                {
                    m.Medicamento1,
                    m.PrincipiosActivos,
                    m.CódAtc,
                    m.Estado,
                    m.Comercializado,
                    m.Observaciones,
                    m.Sustituible,
                    m.TrianguloAmarillo
                })
                .ToListAsync();

            return Ok(new
            {
                total,
                page,
                pageSize,
                medicamentos
            });
        }

        // GET: api/Medicamentos/nombre/{id}
        [HttpGet("nombre/{id}")]
        public async Task<IActionResult> GetNombreMedicamento(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest("Debe proporcionar un código ATC válido.");

            var medicamento = await _context.Medicamentos
                .Where(m => m.CódAtc == id)
                .Select(m => m.Medicamento1)
                .FirstOrDefaultAsync();

            if (medicamento == null)
                return NotFound($"No se encontró ningún medicamento con el código ATC '{id}'.");

            return Ok(new
            {
                nombre = medicamento
            });
        }

        // GET: api/Medico/medicamentos/buscar?nombre
        [HttpGet("medicamentos/buscar")]
        public async Task<ActionResult<IEnumerable<string>>> BuscarMedicamentos([FromQuery] string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return BadRequest("Debe proporcionar parte del nombre del medicamento.");

            var resultados = await _context.Medicamentos
                .Where(m =>
                    m.Estado == "Autorizado" &&
                    m.Comercializado == "SI" &&
                    m.Medicamento1.Contains(nombre))
                .Select(m => m.Medicamento1)
                .Distinct()
                .Take(10)
                .ToListAsync();

            return Ok(resultados);
        }

        // GET: api/Medicamentos/id-por-nombre?nombre
        [HttpGet("id-por-nombre")]
        public async Task<IActionResult> GetIdPorNombre([FromQuery] string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return BadRequest("Debe proporcionar el nombre comercial completo del medicamento.");

            var medicamento = await _context.Medicamentos
                .Where(m =>
                    m.Estado == "Autorizado" &&
                    m.Comercializado == "SI" &&
                    m.Medicamento1.ToLower() == nombre.ToLower())
                .Select(m => new
                {
                    id = m.CódAtc,
                    nombre = m.Medicamento1
                })
                .FirstOrDefaultAsync();

            if (medicamento == null)
                return NotFound("No se encontró un medicamento autorizado y comercializado con ese nombre.");

            return Ok(medicamento);
        }

        // GET: api/Medicamentos/principio-activo/{codigoAtc}
        [HttpGet("principio-activo/{codigoAtc}")]
        public async Task<IActionResult> GetPrincipioActivoPorCodigoAtc(string codigoAtc)
        {
            if (string.IsNullOrWhiteSpace(codigoAtc))
                return BadRequest("Debe proporcionar un código ATC válido.");

            var principioActivo = await _context.Medicamentos
                .Where(m => m.CódAtc == codigoAtc)
                .Select(m => m.PrincipiosActivos)
                .FirstOrDefaultAsync();

            if (principioActivo == null)
                return NotFound($"No se encontró principio activo para el código ATC '{codigoAtc}'.");

            return Ok(new
            {               
                principioActivo
            });
        }


    }
}
