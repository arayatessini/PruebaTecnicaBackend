using Moq;
using Xunit;
using Microsoft.Extensions.Logging;
using PruebaTecnicaBackend.Application.Services;
using PruebaTecnicaBackend.Domain.Interfaces;
using PruebaTecnicaBackend.Domain.Entities;

namespace PruebaTecnicaBackend.Tests
{
    public class ContactServiceTests
    {
        private readonly Mock<IContactRepository> _repositoryMock;
        private readonly Mock<ILogger<ContactService>> _loggerMock;
        private readonly ContactService _service;

        public ContactServiceTests()
        {
            // Creamos "simulacros" (Mocks) de las dependencias
            _repositoryMock = new Mock<IContactRepository>();
            _loggerMock = new Mock<ILogger<ContactService>>();

            // Inyectamos los mocks en el servicio
            _service = new ContactService(_repositoryMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task CreateContactAsync_ShouldCallRepository_WhenDataIsValid()
        {
            // Arrange (Preparar)
            var nuevoContacto = new Contacto { Nombre = "Test", Telefono = "12345" };

            // Act (Actuar)
            await _service.CreateContactAsync(nuevoContacto);

            // Assert (Verificar)
            _repositoryMock.Verify(r => r.AddAsync(nuevoContacto), Times.Once);
        }

        [Fact]
        public async Task GetContactByIdAsync_ShouldReturnNull_WhenContactDoesNotExist()
        {
            int idInexistente = 99;
            _repositoryMock.Setup(r => r.GetByIdAsync(idInexistente))
                           .ReturnsAsync((Contacto)null!);

            var resultado = await _service.GetContactByIdAsync(idInexistente);

            Assert.Null(resultado);
        }

        [Fact]
        public async Task CreateContactAsync_ShouldThrowException_WhenPhoneIsDuplicate()
        {
            var contactoExistente = new Contacto { Nombre = "Juan", Telefono = "12345" };

            // Configuración de Mock -> simulación de duplicado
            _repositoryMock.Setup(r => r.AddAsync(It.IsAny<Contacto>()))
                           .ThrowsAsync(new InvalidOperationException("Teléfono duplicado"));

            // Act & Assert (Actuar y Verificar) -> excepción esperada
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.CreateContactAsync(contactoExistente)
            );

            Assert.Equal("Teléfono duplicado", exception.Message);

        }
    }
}
