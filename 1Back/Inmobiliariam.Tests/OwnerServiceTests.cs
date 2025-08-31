using Inmobiliariam.Application.Services;
using Inmobiliariam.Domain.Entities;
using Inmobiliariam.Domain.Interfaces;
using NSubstitute;
using FluentAssertions;
using Inmobiliariam.Application.Dtos;

namespace Inmobiliariam.Tests
{
    public class OwnerServiceTests
    {
        [Fact]
        public async Task GetOwnersAsync_Should_Return_Mapped_Dtos()
        {
            // Arrange
            var repo = Substitute.For<IOwnerRepository>();
            var id = Guid.NewGuid();
            var owners = new List<Owner>
            {
                new Owner
                {
                    IdOwner = id,
                    Name = "John Doe",
                    Address = "Main St 123",
                    Photo = "https://img/1.png",
                    Birthday = new DateTime(1990, 1, 1)
                }
            };
            repo.GetAllOwner().Returns(owners);

            var sut = new OwnerService(repo);

            // Act
            var result = (await sut.GetOwnersAsync()).ToList();

            // Assert
            result.Should().HaveCount(1);
            var dto = result[0];
            dto.IdOwner.Should().Be(id);
            dto.Name.Should().Be("John Doe");
            dto.Address.Should().Be("Main St 123");
            dto.Photo.Should().Be("https://img/1.png");
            dto.Birthday.Should().Be(new DateTime(1990, 1, 1));
            await repo.Received(1).GetAllOwner();
        }

        [Fact]
        public async Task GetOwnersAsync_When_Repository_Returns_Empty_Should_Return_Empty_List()
        {
            // Arrange
            var repo = Substitute.For<IOwnerRepository>();
            repo.GetAllOwner().Returns(Array.Empty<Owner>());
            var sut = new OwnerService(repo);

            // Act
            var result = await sut.GetOwnersAsync();

            // Assert
            result.Should().BeEmpty();
            await repo.Received(1).GetAllOwner();
        }

        [Fact]
        public async Task AddOwnerAsync_Should_Map_Dto_And_Call_Repository()
        {
            // Arrange
            var repo = Substitute.For<IOwnerRepository>();
            var sut = new OwnerService(repo);

            var dto = new OwnerDto
            {                
                Name = "Jane Smith",
                Address = "2nd Ave 45",
                Photo = "https://img/2.png",
                Birthday = new DateTime(1985, 5, 20)
            };

            // Act
            await sut.AddOwnerAsync(dto);

            // Assert
            await repo.Received(1).AddOwner(Arg.Is<Owner>(o =>
                o.IdOwner != Guid.Empty &&
                o.Name == dto.Name &&
                o.Address == dto.Address &&
                o.Photo == dto.Photo &&
                o.Birthday == dto.Birthday
            ));
        }
    }
}
