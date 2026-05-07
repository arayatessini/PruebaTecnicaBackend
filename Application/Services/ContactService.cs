using PruebaTecnicaBackend.Application.Interfaces;
using PruebaTecnicaBackend.Domain.Entities;
using PruebaTecnicaBackend.Domain.Interfaces;

namespace PruebaTecnicaBackend.Application.Services
{
    public class ContactService(IContactRepository repository, ILogger<ContactService> logger) : IContactService
    {
        public async Task CreateContactAsync(Contacto contacto)
        {
            logger.LogInformation("Agregando contacto con teléfono: {Telefono}", contacto.Telefono);

            try
            {
                await repository.AddAsync(contacto);
                logger.LogInformation("Contacto {Telefono} registrado exitosamente con ID: {Id}", contacto.Telefono, contacto.Id);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al intentar agregar el contacto con teléfono: {Telefono}", contacto.Telefono);
                throw;
            }

        }
        public async Task<IEnumerable<Contacto>> GetContactsAsync()
        {
            logger.LogDebug("Consultando lista completa de contactos.");
            return await repository.GetAllAsync();
        }

        public async Task<Contacto?> GetContactByIdAsync(int id)
        {
            logger.LogInformation("Buscando contacto con ID: {Id}", id);
            return await repository.GetByIdAsync(id);
        }
    }
}
