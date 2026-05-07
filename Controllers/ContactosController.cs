using Microsoft.AspNetCore.Mvc;
using PruebaTecnicaBackend.Application.Interfaces;
using PruebaTecnicaBackend.Domain.Entities;

namespace PruebaTecnicaBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContactosController (IContactService contactService, ILogger<ContactosController> logger) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var contactos = await contactService.GetContactsAsync();
            return Ok(contactos);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var contacto = await contactService.GetContactByIdAsync(id);

            if (contacto == null)
            {
                logger.LogWarning("Contacto con ID {Id} no encontrado.", id);
                return NotFound(new { Message = $"No se encontró el contacto con ID: {id}" });
            }

            return Ok(contacto);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Contacto contacto)
        {
            if (contacto == null) return BadRequest("Datos de contacto inválidos.");

            logger.LogInformation("Iniciando creación de contacto. Teléfono: {Telefono}", contacto.Telefono);

            try
            {
                await contactService.CreateContactAsync(contacto);
                logger.LogInformation("Contacto creado exitosamente con ID: {Id} y Teléfono: {Telefono}", contacto.Id, contacto.Telefono);

                return CreatedAtAction(nameof(GetById), new { id = contacto.Id }, contacto);
            }
            catch (InvalidOperationException ex)
            {
                logger.LogWarning("Intento de creación fallido: {Mensaje}", ex.Message);
                
                // Devolvemos 400 en lugar de 500 porque es un error de regla de negocio
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
