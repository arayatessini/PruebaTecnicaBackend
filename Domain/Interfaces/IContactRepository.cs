using PruebaTecnicaBackend.Domain.Entities;

namespace PruebaTecnicaBackend.Domain.Interfaces
{
    public interface IContactRepository
    {
        Task AddAsync(Contacto contacto);
        Task<IEnumerable<Contacto>> GetAllAsync();
        Task<Contacto?> GetByIdAsync(int id);
    }
}
