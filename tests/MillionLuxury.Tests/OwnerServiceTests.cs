using NUnit.Framework;
using Moq;
using MillionLuxury.Application.Interfaces;
using MillionLuxury.Infrastructure.Services;
using MillionLuxury.Infrastructure.Repositories;

namespace MillionLuxury.Tests;

[TestFixture]
public class OwnerServiceTests
{
    private Mock<IOwnerRepository> _mockOwnerRepository;
    private IOwnerService _ownerService;

    [SetUp]
    public void Setup()
    {
        _mockOwnerRepository = new Mock<IOwnerRepository>();
        _ownerService = new OwnerService(_mockOwnerRepository.Object);
    }

    [Test]
    public async Task GetOwnersAsync_ReturnsListOfOwners()
    {
        // Arrange
        var mockOwners = new List<MillionLuxury.Domain.Entities.Owner>();
        _mockOwnerRepository.Setup(r => r.GetOwnersAsync()).ReturnsAsync(mockOwners);

        // Act
        var result = await _ownerService.GetOwnersAsync();

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result, Is.InstanceOf<List<MillionLuxury.Application.DTOs.OwnerDto>>());
    }
}
