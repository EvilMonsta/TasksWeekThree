using TaskLabThree.Models;

namespace TaskLabThree.Storage;

public class AuthorRepository : IAuthorRepository
{
    private readonly InMemoryStore _store;
    private readonly object _lock = new();

    public AuthorRepository(InMemoryStore store) => _store = store;

    public IEnumerable<Author> GetAll() => _store.Authors;

    public Author? GetById(int id) => _store.Authors.FirstOrDefault(a => a.Id == id);

    public Author Add(Author author)
    {
        lock (_lock)
        {
            author.Id = _store.NextAuthorId();
            _store.Authors.Add(author);
            return author;
        }
    }

    public bool Update(Author author)
    {
        lock (_lock)
        {
            var existing = GetById(author.Id);
            if (existing is null) return false;
            existing.Name = author.Name;
            existing.DateOfBirth = author.DateOfBirth;
            return true;
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            var existing = GetById(id);
            if (existing is null) return false;
            _store.Authors.Remove(existing);
            _store.Books.RemoveAll(b => b.AuthorId == id);
            return true;
        }
    }
}