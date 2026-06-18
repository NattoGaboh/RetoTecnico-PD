using RetoTecnicoPD.Models;

namespace RetoTecnicoPD.Services
{
    public interface IBookService
    {
        Task<Book> CreateAsync(CreateBookRequest request);

        Task<IEnumerable<Book>> GetAllAsync(
            string? author,
            BookStatus? status);

        Task<Book?> GetByIdAsync(Guid id);

        Task<bool> UpdateAsync(
            Guid id,
            UpdateBookRequest request);
    }
}
