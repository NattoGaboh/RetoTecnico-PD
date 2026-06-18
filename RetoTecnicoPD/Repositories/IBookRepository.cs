using RetoTecnicoPD.Models;

namespace RetoTecnicoPD.Repositories
{
    public interface IBookRepository
    {
        Task<Book> AddAsync(Book book);

        Task<IEnumerable<Book>> GetAllAsync();

        Task<Book?> GetByIdAsync(Guid id);

        Task UpdateAsync(Book book);
    }
}
