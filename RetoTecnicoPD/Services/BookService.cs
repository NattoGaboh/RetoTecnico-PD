using RetoTecnicoPD.Models;
using RetoTecnicoPD.Repositories;

namespace RetoTecnicoPD.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _repository;

        public BookService(IBookRepository repository)
        {
            _repository = repository;
        }

        public async Task<Book> CreateAsync(CreateBookRequest request)
        {
            var book = new Book
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Author = request.Author,
                Description = request.Description,
                Status = request.Status
            };

            return await _repository.AddAsync(book);
        }

        public async Task<IEnumerable<Book>> GetAllAsync(string? author, BookStatus? status)
        {
            var books = await _repository.GetAllAsync();

            if (!string.IsNullOrWhiteSpace(author))
            {
                books = books.Where(x =>
                    x.Author.Contains(author,
                    StringComparison.OrdinalIgnoreCase));
            }

            if (status.HasValue)
            {
                books = books.Where(x =>
                    x.Status == status.Value);
            }

            return books;
        }

        public Task<Book?> GetByIdAsync(Guid id)
        {
            return _repository.GetByIdAsync(id);
        }

        public async Task<bool> UpdateAsync(Guid id,  UpdateBookRequest request)
        {
            var book = await _repository.GetByIdAsync(id);

            if (book == null)
                return false;

            if (request.Title != null)
                book.Title = request.Title;

            if (request.Author != null)
                book.Author = request.Author;

            if (request.Description != null)
                book.Description = request.Description;

            if (request.Status.HasValue)
                book.Status = request.Status.Value;

            await _repository.UpdateAsync(book);

            return true;
        }
    }
}
