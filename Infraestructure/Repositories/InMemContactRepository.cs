using PruebaTecnicaBackend.Controllers;
using PruebaTecnicaBackend.Domain.Entities;
using PruebaTecnicaBackend.Domain.Interfaces;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;

namespace PruebaTecnicaBackend.Infraestructure.Repositories
{
    public class InMemContactRepository (ILogger<ContactosController> logger) : IContactRepository
    {
        private readonly ConcurrentDictionary<int, Contacto> _contacts = new();
        private int _currentId = 0; //  contador incremental

        public Task AddAsync(Contacto contacto)
        {
            logger.LogWarning("Validando si teléfono {Id} del contacto es único.", contacto.Telefono);

            if (_contacts.Values.Any(c => c.Telefono == contacto.Telefono))
            {
                throw new InvalidOperationException($"Ya existe un contacto con el teléfono {contacto.Telefono}.");
            }

            contacto.Id = Interlocked.Increment(ref _currentId);
            _contacts.TryAdd(contacto.Id, contacto);

            return Task.CompletedTask;
        }

        public Task<IEnumerable<Contacto>> GetAllAsync()
        {
            return Task.FromResult(_contacts.Values.AsEnumerable());
        }

        public Task<Contacto?> GetByIdAsync(int id)
        {
            _contacts.TryGetValue(id, out var contacto);
            return Task.FromResult(contacto);
        }
    }
}
