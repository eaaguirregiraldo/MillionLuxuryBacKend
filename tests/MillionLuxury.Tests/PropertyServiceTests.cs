using NUnit.Framework;
using Moq;
using MillionLuxury.Application.Interfaces;
using MillionLuxury.Application.DTOs;
using MillionLuxury.Infrastructure.Services;
using MillionLuxury.Infrastructure.Repositories;

namespace MillionLuxury.Tests;

[TestFixture]
public class PropertyServiceTests
{
    private Mock<IPropertyRepository> _mockPropertyRepository;
    private IPropertyService _propertyService;

    [SetUp]
    public void Setup()
    {
        _mockPropertyRepository = new Mock<IPropertyRepository>();
        _propertyService = new PropertyService(_mockPropertyRepository.Object);
    }

    [Test]
    public async Task GetPropertiesAsync_WithValidFilter_ReturnsPagedResult()
    {
        // Arrange
        var filter = new PropertyFilterDto { Page = 1, PageSize = 10 };
        var mockProperties = new List<MillionLuxury.Domain.Entities.Property>();

        _mockPropertyRepository
            .Setup(r => r.GetPropertiesAsync(It.IsAny<string>(), It.IsAny<string>(), 
                It.IsAny<decimal?>(), It.IsAny<decimal?>(), It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync(mockProperties);

        _mockPropertyRepository
            .Setup(r => r.GetPropertiesCountAsync(It.IsAny<string>(), It.IsAny<string>(), 
                It.IsAny<decimal?>(), It.IsAny<decimal?>()))
            .ReturnsAsync(0);

        // Act
        var result = await _propertyService.GetPropertiesAsync(filter);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Page, Is.EqualTo(1));
        Assert.That(result.PageSize, Is.EqualTo(10));
    }

    [Test]
    public async Task DeletePropertyAsync_WithValidId_ReturnsTrue()
    {
        // Arrange
        var propertyId = "507f1f77bcf86cd799439011";
        _mockPropertyRepository.Setup(r => r.DeletePropertyAsync(propertyId)).ReturnsAsync(true);

        // Act
        var result = await _propertyService.DeletePropertyAsync(propertyId);

        // Assert
        Assert.That(result, Is.True);
    }
}
