using Inmobiliariam.Application.Dtos;
using Inmobiliariam.Application.Services;
using Inmobiliariam.Domain.Entities;
using Inmobiliariam.Domain.Interfaces;
using NSubstitute;
using FluentAssertions;

namespace Inmobiliariam.Tests
{
    public class PropertyServiceTests
    {
        private readonly IPropertyRepository _propertyRepo;
        private readonly IPropertyImageRepository _imageRepo;
        private readonly IPropertyTraceRepository _traceRepo;
        private readonly PropertyService _sut; 
        public PropertyServiceTests()
        {
            _propertyRepo = Substitute.For<IPropertyRepository>();
            _imageRepo = Substitute.For<IPropertyImageRepository>();
            _traceRepo = Substitute.For<IPropertyTraceRepository>();
            _sut = new PropertyService(_propertyRepo, _imageRepo, _traceRepo);
        }

        [Fact]
        public async Task GetPropertiesAsync_ShouldReturnPropertiesWithImages()
        {
            // Arrange
            var propertyId = Guid.NewGuid();
            _propertyRepo.GetPropertiesAsync(null, null, null, null).Returns(new List<Property>
            {
                new Property
                {
                    IdProperty = propertyId,
                    OwnerId = "asdfgadfasfd",
                    Name = "Casa Bonita",
                    Address = "Calle 123",
                    CodeInternal = "A1B2",
                    Price = 100000,
                    Year = 2020
                }
            });

            _imageRepo.GetPropertyImageByPropertyAsync(propertyId.ToString())
                .Returns(new PropertyImage { File = "image.png" });

            // Act
            var result = await _sut.GetPropertiesAsync(null, null, null, null);

            // Assert
            var list = new List<PropertyDto>(result);
            Assert.Single(list);
            Assert.Equal("Casa Bonita", list[0].Name);
            Assert.Equal("image.png", list[0].Image);
        }

        [Fact]
        public async Task GetPropertyByIdAsync_ShouldReturnPropertyDetailWithTraceAndImage()
        {
            // Arrange
            var propertyId = Guid.NewGuid();
            _propertyRepo.GetPropertyById(propertyId.ToString()).Returns(new Property
            {
                IdProperty = propertyId,
                OwnerId = "asdfgadfasfd",
                Name = "Apartamento",
                Address = "Av Siempre Viva",
                CodeInternal = "Z9X8",
                Price = 200000,
                Year = 2021
            });

            _traceRepo.GetPropertyTraceByPropertyAsync(propertyId.ToString())
                .Returns(new List<PropertyTrace>
                {
                    new PropertyTrace { Name = "Venta Inicial", Value = 200000, Tax = 5000, DateSale = DateTime.Now }
                });

            _imageRepo.GetPropertyImageByPropertyAsync(propertyId.ToString())
                .Returns(new PropertyImage { File = "foto.png" });

            // Act
            var result = await _sut.GetPropertyByIdAsync(propertyId.ToString());

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Apartamento", result.Name);
            Assert.Equal("foto.png", result.Image);
            Assert.Single(result.Trace);
            Assert.Equal("Venta Inicial", result.Trace[0].Name);
        }

        [Fact]
        public async Task AddPropertyAsync_ShouldAddPropertyAndImage()
        {
            // Arrange
            var dto = new PropertyCreateDto
            {
                IdOwner = "asdfgfafdsa",
                Name = "Finca",
                Address = "Zona Rural",
                Price = 500000,
                Year = 2019,
                Image = "finca.png"
            };

            _propertyRepo.AddProperty(Arg.Any<Property>()).Returns("prop-123");

            // Act
            await _sut.AddPropertyAsync(dto);

            // Assert
            await _propertyRepo.Received(1).AddProperty(Arg.Is<Property>(p =>
                p.Name == "Finca" &&
                p.Address == "Zona Rural" &&
                p.Price == 500000 &&
                p.Year == 2019
            ));

            await _imageRepo.Received(1).AddPropertyImage(Arg.Is<PropertyImage>(img =>
                img.File == "finca.png" &&
                img.propertyId == "prop-123"
            ));
        }

        [Fact]
        public async Task AddPropertyAsync_ShouldAddPropertyWithoutImage_IfImageIsNull()
        {
            // Arrange
            var dto = new PropertyCreateDto
            {
                IdOwner = "adfdsafdsaffdsa",
                Name = "Lote",
                Address = "Carretera 45",
                Price = 100000,
                Year = 2022,
                Image = null
            };

            _propertyRepo.AddProperty(Arg.Any<Property>()).Returns("prop-456");

            // Act
            await _sut.AddPropertyAsync(dto);

            // Assert
            await _propertyRepo.Received(1).AddProperty(Arg.Any<Property>());
            await _imageRepo.DidNotReceive().AddPropertyImage(Arg.Any<PropertyImage>());
        }
    }
}
