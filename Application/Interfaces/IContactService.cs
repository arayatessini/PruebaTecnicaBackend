using PruebaTecnicaBackend.Domain.Entities;

namespace PruebaTecnicaBackend.Application.Interfaces
{
    public interface IContactService
    {
        Task CreateContactAsync(Contacto contacto);
        Task<IEnumerable<Contacto>> GetContactsAsync();
        Task<Contacto?> GetContactByIdAsync(int id);

    }
}