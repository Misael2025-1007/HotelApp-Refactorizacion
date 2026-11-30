using HotelApp.BL.Abstractions.Persistence;
using HotelApp.BL.Domain;
using HotelApp.BL.Dtos;
using HotelApp.BL.Services;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace HotelApp.Tests.Services;

public class HotelServiceTests
{
    private readonly Mock<IHotelRepository> _hotelRepository = new();
    private readonly Mock<IPisoRepository> _pisoRepository = new();
    private readonly Mock<IBloqueRepository> _bloqueRepository = new();
    private readonly Mock<ILogger<HotelService>> _logger = new();

    private HotelService CreateSut() => new(
        _hotelRepository.Object,
        _pisoRepository.Object,
        _bloqueRepository.Object,
        _logger.Object);

    [Fact]
    public async Task SaveAsync_WithValidAndUniqueHotel_ReturnsSuccessWithoutDatabase()
    {
        // Arrange: el repositorio es un mock; no se configura DbContext ni conexión SQL.
        _hotelRepository
            .Setup(r => r.ExisteNombreAsync("Hotel Caribe", null))
            .ReturnsAsync(false);
        _hotelRepository
            .Setup(r => r.AddAsync(It.IsAny<Hotel>()))
            .ReturnsAsync((Hotel hotel) =>
            {
                hotel.Id = 25;
                return hotel;
            });

        var service = CreateSut();
        var dto = new SaveHotelDto
        {
            Nombre = "  Hotel Caribe  ",
            Direccion = "  Santo Domingo  ",
            Telefono = "8095550101"
        };

        // Act
        var result = await service.SaveAsync(dto);

        // Assert
        Assert.True(result.Success);
        Assert.Equal("Hotel registrado correctamente.", result.Message);
        _hotelRepository.Verify(r => r.AddAsync(It.Is<Hotel>(h =>
            h.Nombre == "Hotel Caribe" && h.Direccion == "Santo Domingo")), Times.Once);
    }

    [Fact]
    public async Task SaveAsync_WhenNameAlreadyExists_RejectsAndDoesNotPersist()
    {
        // Arrange: la regla de unicidad se verifica mediante el contrato, no con SQL Server.
        _hotelRepository
            .Setup(r => r.ExisteNombreAsync("Hotel Caribe", null))
            .ReturnsAsync(true);

        var service = CreateSut();
        var dto = new SaveHotelDto
        {
            Nombre = "Hotel Caribe",
            Direccion = "Santo Domingo"
        };

        // Act
        var result = await service.SaveAsync(dto);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("Ya existe un hotel activo con ese nombre.", result.Message);
        _hotelRepository.Verify(r => r.AddAsync(It.IsAny<Hotel>()), Times.Never);
    }

    [Fact]
    public async Task SaveAsync_WhenNameIsEmpty_RejectsBeforeCallingRepository()
    {
        // Arrange
        var service = CreateSut();
        var dto = new SaveHotelDto
        {
            Nombre = "   ",
            Direccion = "Santo Domingo"
        };

        // Act
        var result = await service.SaveAsync(dto);

        // Assert
        Assert.False(result.Success);
        Assert.Equal("El nombre es obligatorio.", result.Message);
        _hotelRepository.Verify(r => r.ExisteNombreAsync(It.IsAny<string>(), It.IsAny<int?>()), Times.Never);
        _hotelRepository.Verify(r => r.AddAsync(It.IsAny<Hotel>()), Times.Never);
    }
}
