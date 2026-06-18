using FluentAssertions;
using Moq;
using RetoTecnicoPD.Models;
using RetoTecnicoPD.Repositories;
using RetoTecnicoPD.Services;

namespace RetoTecnicoPD.Tests
{
    public class GetBookById
    {
        [Fact]
        public async Task GetBookById_ShouldReturnBook()
        {
            var repo = new Mock<IBookRepository>();

            var id = Guid.NewGuid();

            repo.Setup(x => x.GetByIdAsync(id))
                .ReturnsAsync(new Book
                {
                    Id = id,
                    Title = "El Principito"
                });

            var service =
                new BookService(repo.Object);

            var result =
                await service.GetByIdAsync(id);

            result.Should().NotBeNull();
        }

        [Fact]
        public async Task GetBookById_NotFound()
        {
            var repo = new Mock<IBookRepository>();

            repo.Setup(x => x.GetByIdAsync(
                It.IsAny<Guid>()))
                .ReturnsAsync((Book?)null);

            var service =
                new BookService(repo.Object);

            var result =
                await service.GetByIdAsync(Guid.NewGuid());

            result.Should().BeNull();
        }
    }
}