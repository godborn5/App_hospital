using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using API_medico.Models; 

namespace API_medico.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicoController : ControllerBase
    {
        private readonly ClinicaContext _context;

        public MedicoController(ClinicaContext context)
        {
            _context = context;
        }

        // GET: api/Medico/numeroscolegialos
        [HttpGet("numeroscolegialos")]
        public async Task<ActionResult<IEnumerable<string>>> GetNumerosColegialos()
        {
            return await _context.Medicos
                                 .Select(m => m.NumeroColegialo)
                                 .ToListAsync();
        }


        [HttpGet]
        public IActionResult GetStatus()
        {
            return Ok(new { status = "API is running", timestamp = DateTime.UtcNow });
        }

        [HttpGet("prescripciones")]
        public async Task<ActionResult<IEnumerable<Prescripcion>>> GetPrescripciones()
        {
            var prescripciones = await _context.Prescripciones.ToListAsync();
            return Ok(prescripciones);
        }

        // GET: api/Medico/cipas-pacientes
        [HttpGet("cipas-pacientes")]
        public async Task<ActionResult<IEnumerable<string>>> GetCipasPacientes()
        {
            var cipas = await _context.Pacientes
                                      .Select(p => p.Cipa)
                                      .ToListAsync();

            return Ok(cipas);
        }

        //devuelve la informacion del paciente segun el CIPA
        // GET: api/Medico/paciente/{cipa}
        [HttpGet("paciente/{cipa}")]
        public async Task<ActionResult<Paciente>> GetPacientePorCipa(string cipa)
        {
            var paciente = await _context.Pacientes
                                         .FirstOrDefaultAsync(p => p.Cipa == cipa);

            if (paciente == null)
            {
                return NotFound($"Paciente con CIPA {cipa} no encontrado.");
            }

            return Ok(paciente);
        }

        // GET: api/Medico/historialmedico/{idHistorialMedico}
        [HttpGet("historialmedico/{idHistorialMedico}")]
        public async Task<ActionResult<HistorialMedico>> GetHistorialMedicoPorId(int idHistorialMedico)
        {
            var historial = await _context.HistorialMedico
                                         .FirstOrDefaultAsync(h => h.IdHistorialMedico == idHistorialMedico);

            if (historial == null)
            {
                return NotFound($"Historial Médico con ID {idHistorialMedico} no encontrado.");
            }

            return Ok(historial);
        }


        // POST: api/Medico/prescripciones
        [HttpPost("prescripciones")]
        public async Task<ActionResult<Prescripcion>> CrearPrescripcion([FromBody] Prescripcion nuevaPrescripcion)
        {
            if (nuevaPrescripcion == null)
            {
                return BadRequest("La prescripción es nula.");
            }

            // Fecha de inicio automática si no se establece desde el cliente
            if (nuevaPrescripcion.FechaInicio == default)
            {
                nuevaPrescripcion.FechaInicio = DateOnly.FromDateTime(DateTime.Now);;
            }

            _context.Prescripciones.Add(nuevaPrescripcion);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPrescripciones), new { id = nuevaPrescripcion.IdPrescripcion }, nuevaPrescripcion);
        }



        // GET: api/Medico/citas/{idMedico}
        [HttpGet("citas/{idMedico}")]
        public async Task<ActionResult<IEnumerable<CitaMedica>>> GetCitasPorIdMedico(string idMedico)
        {
            if (string.IsNullOrEmpty(idMedico))
            {
                return BadRequest("Debe proporcionar un ID de médico válido.");
            }

            var citas = await _context.CitaMedicas
                                      .Where(c => c.IdMedico == idMedico)
                                      .ToListAsync();

            if (citas == null || citas.Count == 0)
            {
                return NotFound($"No se encontraron citas para el médico con ID {idMedico}.");
            }

            return Ok(citas);
        }

        // PUT: api/Medico/citas/{idCita}/estado
        [HttpPut("citas/{idCita}/estado")]
        public async Task<IActionResult> ActualizarEstadoCita(int idCita, [FromBody] EstadoCitaDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Estado))
            {
                return BadRequest("El nuevo estado no puede estar vacío.");
            }

            var cita = await _context.CitaMedicas.FindAsync(idCita);

            if (cita == null)
            {
                return NotFound($"No se encontró la cita con ID {idCita}.");
            }

            cita.Estado = dto.Estado;
            await _context.SaveChangesAsync();

            return NoContent(); // 204 OK sin contenido
        }

        // GET: api/Medico/citas-realizadas-por-dia/{idMedico}
        [HttpGet("citas-realizadas-por-dia/{idMedico}")]
        public async Task<ActionResult<IEnumerable<object>>> GetCitasRealizadasPorDia(string idMedico)
        {
            var citas = await _context.CitaMedicas
                .Where(c => c.IdMedico == idMedico && c.Estado == "Realizada")
                .GroupBy(c => c.FechaHora.Date)
                .Select(g => new {
                    Fecha = g.Key,
                    Total = g.Count()
                })
                .ToListAsync();

            return Ok(citas);
        }

        // GET: api/Medico/citas-realizadas/{idMedico}/{fecha}
        [HttpGet("citas-realizadas/{idMedico}/{fecha}")]
        public async Task<ActionResult<IEnumerable<CitaMedica>>> GetCitasRealizadasPorFecha(string idMedico, DateTime fecha)
        {
            var citas = await _context.CitaMedicas
                .Where(c => c.IdMedico == idMedico &&
                            c.Estado == "Realizada" &&
                            c.FechaHora.Date == fecha.Date)
                .ToListAsync();

            if (citas == null || citas.Count == 0)
                return NotFound($"No se encontraron citas realizadas el {fecha:yyyy-MM-dd} para el médico con ID {idMedico}.");

            return Ok(citas);
        }

        // GET: api/Medico/citas-paciente/{cipa}/{idMedico}
        [HttpGet("citas-paciente/{cipa}/{idMedico}")]
        public async Task<ActionResult<IEnumerable<CitaMedica>>> GetCitasPorCipaYMedico(string cipa, string idMedico)
        {
            if (string.IsNullOrEmpty(cipa) || string.IsNullOrEmpty(idMedico))
            {
                return BadRequest("Debe proporcionar tanto el CIPA como el ID del médico.");
            }

            var citas = await _context.CitaMedicas
                                      .Where(c => c.Cipapaciente == cipa && c.IdMedico == idMedico)
                                      .ToListAsync();

            if (citas == null || citas.Count == 0)
            {
                return NotFound($"No se encontraron citas para el paciente con CIPA {cipa} y médico con ID {idMedico}.");
            }

            return Ok(citas);
        }



        // GET: api/Medico/prescripciones/{id}
        [HttpGet("prescripciones/{id}")]
        public async Task<ActionResult<Prescripcion>> GetPrescripcionPorId(int id)
        {
            var prescripcion = await _context.Prescripciones.FindAsync(id);
            if (prescripcion == null)
                return NotFound($"No se encontró la prescripción con ID {id}.");
            return Ok(prescripcion);
        }


        // GET: api/Medico/prescripciones/paciente/{cipa}
        [HttpGet("prescripciones/paciente/{cipa}")]
        public async Task<ActionResult<IEnumerable<Prescripcion>>> GetPrescripcionesPorCipa(string cipa)
        {
            var prescripciones = await _context.Prescripciones
                .Where(p => p.CipaPaciente == cipa)
                .ToListAsync();

            if (prescripciones == null || prescripciones.Count == 0)
                return NotFound($"No se encontraron prescripciones para el paciente con CIPA {cipa}.");

            return Ok(prescripciones);
        }

        // PUT: api/Medico/prescripciones/{id}
        [HttpPut("prescripciones/{id}")]
        public async Task<IActionResult> ModificarPrescripcion(int id, [FromBody] Prescripcion prescripcionModificada)
        {
            if (prescripcionModificada == null || id != prescripcionModificada.IdPrescripcion)
                return BadRequest("Datos de prescripción inválidos.");

            var prescripcionExistente = await _context.Prescripciones.FindAsync(id);
            if (prescripcionExistente == null)
                return NotFound($"No se encontró la prescripción con ID {id}.");

            // Actualiza los campos
            prescripcionExistente.FechaInicio = prescripcionModificada.FechaInicio;
            prescripcionExistente.Observaciones = prescripcionModificada.Observaciones;
            prescripcionExistente.CipaPaciente = prescripcionModificada.CipaPaciente;
            prescripcionExistente.IdMedico = prescripcionModificada.IdMedico;
            prescripcionExistente.IdMedicamento = prescripcionModificada.IdMedicamento;
            prescripcionExistente.Frecuencia = prescripcionModificada.Frecuencia;
            prescripcionExistente.Dosis = prescripcionModificada.Dosis;
            prescripcionExistente.FechaFinal = prescripcionModificada.FechaFinal;
            prescripcionExistente.Estado = prescripcionModificada.Estado;
            prescripcionExistente.FechaUltimaDispensacion = prescripcionModificada.FechaUltimaDispensacion;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Medico/prescripciones/{id}
        [HttpDelete("prescripciones/{id}")]
        public async Task<IActionResult> EliminarPrescripcion(int id)
        {
            var prescripcion = await _context.Prescripciones.FindAsync(id);
            if (prescripcion == null)
                return NotFound($"No se encontró la prescripción con ID {id}.");

            _context.Prescripciones.Remove(prescripcion);
            await _context.SaveChangesAsync();
            return NoContent();
        }


        // GET: api/Medico/citas-por-fecha?idMedico=MED005&fecha=2025-06-05
        [HttpGet("citas-por-fecha")]
        public async Task<IActionResult> GetCitasPorFecha(string idMedico, DateTime fecha)
        {
            if (string.IsNullOrWhiteSpace(idMedico))
                return BadRequest("Debe proporcionar un ID de médico.");

            // Filtra todas las citas del médico en la fecha indicada (independientemente del estado)
            var citas = await _context.CitaMedicas
                .Where(c => c.IdMedico == idMedico &&
                            c.FechaHora.Date == fecha.Date)
                .ToListAsync();

            if (citas == null || citas.Count == 0)
                return NotFound($"No se encontraron citas para el médico {idMedico} en la fecha {fecha:yyyy-MM-dd}.");

            return Ok(citas);
        }


        // POST: api/Medico/paciente
        [HttpPost("paciente")]
        public async Task<ActionResult<Paciente>> RegistrarPaciente([FromBody] Paciente nuevoPaciente)
        {
            if (nuevoPaciente == null || string.IsNullOrEmpty(nuevoPaciente.Cipa) || string.IsNullOrEmpty(nuevoPaciente.Nombre))
            {
                return BadRequest("Datos inválidos, asegúrate de enviar CIPA y Nombre.");
            }

            // Si IdHistorialMedico no se envía, lo establecemos en null
            nuevoPaciente.IdHistorialMedico ??= null;

            _context.Pacientes.Add(nuevoPaciente);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetPacientePorCipa), new { cipa = nuevoPaciente.Cipa }, nuevoPaciente);
        }

        // GET: api/Medico/prescripciones/paciente/{cipa}/estado/{estado}
        [HttpGet("prescripciones/paciente/{cipa}/estado/{estado}")]
        public async Task<ActionResult<IEnumerable<Prescripcion>>> GetPrescripcionesPorCipaYEstado(string cipa, string estado)
        {
            if (string.IsNullOrWhiteSpace(cipa))
                return BadRequest("El CIPA no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(estado))
                return BadRequest("El estado no puede estar vacío.");

            string estadoMinuscula = estado.ToLower();

            var estadosValidos = new List<string> { "activa", "finalizada", "suspendida" };
            if (!estadosValidos.Contains(estadoMinuscula))
            {
                return BadRequest("Estado inválido. Debe ser: Activa, Finalizada o Suspendida.");
            }

            var prescripciones = await _context.Prescripciones
                .Where(p => p.CipaPaciente == cipa && p.Estado.ToLower() == estadoMinuscula)
                .ToListAsync();

            if (prescripciones == null || prescripciones.Count == 0)
            {
                return NotFound($"No se encontraron prescripciones para el paciente con CIPA '{cipa}' y estado '{estado}'.");
            }

            return Ok(prescripciones);
        }
        // GET: api/Medico/nombre-apellidos/{numeroColegialo}
        [HttpGet("nombre-apellidos/{numeroColegialo}")]
        public async Task<ActionResult<object>> GetNombreYApellidosMedico(string numeroColegialo)
        {
            var medico = await _context.Medicos
                .FirstOrDefaultAsync(m => m.NumeroColegialo == numeroColegialo);

            if (medico == null)
            {
                return NotFound($"No se encontró un médico con número colegiado {numeroColegialo}.");
            }

            return Ok(new
            {
                medico.Nombre,
                medico.Apellidos
            });
        }


    }





}

