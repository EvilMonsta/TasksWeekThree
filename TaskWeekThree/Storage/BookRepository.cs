using TaskLabThree.Models;

namespace TaskLabThree.Storage;

public class BookRepository : IBookRepository
{
    private readonly InMemoryStore _store;
    private readonly object _lock = new();

    public BookRepository(InMemoryStore store) => _store = store;

    public IEnumerable<Book> GetAll() => _store.Books;

    public Book? GetById(int id) => _store.Books.FirstOrDefault(b => b.Id == id);

    public IEnumerable<Book> GetByAuthorId(int authorId) => _store.Books.Where(b => b.AuthorId == authorId);

    public Book Add(Book book)
    {
        lock (_lock)
        {
            book.Id = _store.NextBookId();
            _store.Books.Add(book);
            return book;
        }
    }

    public bool Update(Book book)
    {
        lock (_lock)
        {
            var existing = GetById(book.Id);
            if (existing is null) return false;
            existing.Title = book.Title;
            existing.PublishedYear = book.PublishedYear;
            existing.AuthorId = book.AuthorId;
            return true;
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            var existing = GetById(id);
            if (existing is null) return false;
            _store.Books.Remove(existing);
            return true;
        }
    }
}