using TaskLabThree.Models;

namespace TaskLabThree.Storage;

public class InMemoryStore
{
    private readonly object _lock = new();
    private int _authorId = 0;
    private int _bookId = 0;
    public List<Author> Authors { get; } = new();
    public List<Book> Books { get; } = new();

    public int NextAuthorId()
    {
        lock (_lock) { return ++_authorId; }
    }
    public int NextBookId()
    {
        lock (_lock) { return ++_bookId; }
    }
}