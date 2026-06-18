using RetoTecnicoPD.Models;

namespace RetoTecnicoPD.Repositories
{
    public class InMemoryBookRepository : IBookRepository
    {
        private readonly List<Book> _books = new();

        public Task<Book> AddAsync(Book book)
        {
            _books.Add(book);
            return Task.FromResult(book);
        }

        public Task<IEnumerable<Book>> GetAllAsync()
        {
            return Task.FromResult(_books.AsEnumerable());
        }

        public Task<Book?> GetByIdAsync(Guid id)
        {
            return Task.FromResult(
                _books.FirstOrDefault(x => x.Id == id));
        }

        public Task UpdateAsync(Book book)
        {
            return Task.CompletedTask;
        }
    }
}
