using TaskLabThree.Models;

namespace TaskLabThree.Storage;

public interface IBookRepository
{
    IEnumerable<Book> GetAll();
    Book? GetById(int id);
    Book Add(Book book);
    bool Update(Book book);
    bool Delete(int id);
    IEnumerable<Book> GetByAuthorId(int authorId);
}